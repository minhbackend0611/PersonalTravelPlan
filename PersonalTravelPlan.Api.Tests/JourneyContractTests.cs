using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace PersonalTravelPlan.Api.Tests;

public sealed class JourneyContractTests : IClassFixture<JourneyApiFixture>, IDisposable {
    private const string JOURNEYS_ROUTE = "/api/journeys";
    private const string PROBLEM_TYPE_PREFIX = "urn:personaltravelplan:problem:";

    private readonly HttpClient m_client;

    public JourneyContractTests(JourneyApiFixture fixture) {
        m_client = fixture.CreateClient();
    }

    [SqlServerFact]
    public async Task ListReturnsFilteredPagesInStartDateAndIdOrderAsync() {
        string search = Guid.NewGuid().ToString("N");
        using var later = await CreateJourneyAsync($"{search} later", "2027-06-06");
        using var first = await CreateJourneyAsync($"{search} first");
        using var second = await CreateJourneyAsync($"{search} second");
        using var unrelated = await CreateJourneyAsync("Unrelated journey");

        int laterId = await ReadIdAsync(later);
        int firstId = await ReadIdAsync(first);
        int secondId = await ReadIdAsync(second);

        using var firstPage = await m_client.GetAsync($"{JOURNEYS_ROUTE}?search={search}&page=1&pageSize=2");
        using var secondPage = await m_client.GetAsync($"{JOURNEYS_ROUTE}?search={search}&page=2&pageSize=2");

        Assert.Equal(HttpStatusCode.OK, firstPage.StatusCode);
        Assert.Equal(HttpStatusCode.OK, secondPage.StatusCode);
        await AssertPageAsync(firstPage, pageNumber: 1, [firstId, secondId]);
        await AssertPageAsync(secondPage, pageNumber: 2, [laterId]);
    }

    [SqlServerFact]
    public async Task CreateReturnsDirectPayloadLocationAndStrongETagAsync() {
        using var created = await CreateJourneyAsync("Contract journey");
        var createdBody = await created.Content.ReadFromJsonAsync<JsonElement>();
        int id = createdBody.GetProperty("id").GetInt32();
        var location = Assert.IsType<Uri>(created.Headers.Location);

        Assert.EndsWith($"{JOURNEYS_ROUTE}/{id}", location.AbsolutePath, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("Contract journey", createdBody.GetProperty("name").GetString());
        Assert.Equal("Planning", createdBody.GetProperty("status").GetString());
        Assert.Equal(new[] { 1, 2 }, ReadPlaceIds(createdBody));
        AssertStrongETag(created, createdBody);

        using var detail = await m_client.GetAsync(location);

        Assert.Equal(HttpStatusCode.OK, detail.StatusCode);
        Assert.Equal(id, await ReadIdAsync(detail));
        Assert.Equal(created.Headers.ETag, detail.Headers.ETag);
    }

    [SqlServerFact]
    public async Task UpdateReturnsNewETagWhenOnlyPlacesChangeAndRejectsStaleETagAsync() {
        const string NAME = "Journey with changed places";
        using var created = await CreateJourneyAsync(NAME);
        int id = await ReadIdAsync(created);
        var initialETag = Assert.IsType<EntityTagHeaderValue>(created.Headers.ETag);
        string route = $"{JOURNEYS_ROUTE}/{id}";

        using var currentUpdate = BuildUpdate(route, NAME, [2]);
        currentUpdate.Headers.IfMatch.Add(initialETag);
        using var updated = await m_client.SendAsync(currentUpdate);

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var updatedBody = await updated.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(id, updatedBody.GetProperty("id").GetInt32());
        Assert.Equal(new[] { 2 }, ReadPlaceIds(updatedBody));
        AssertStrongETag(updated, updatedBody);
        Assert.NotEqual(initialETag, updated.Headers.ETag);

        using var staleUpdate = BuildUpdate(route, NAME, [1]);
        staleUpdate.Headers.IfMatch.Add(initialETag);
        using var rejected = await m_client.SendAsync(staleUpdate);

        var conflict = await ReadProblemAsync(rejected, HttpStatusCode.PreconditionFailed);
        Assert.Equal(PROBLEM_TYPE_PREFIX + "journey-version-mismatch", conflict.GetProperty("type").GetString());
        using var detail = await m_client.GetAsync(route);
        Assert.Equal(HttpStatusCode.OK, detail.StatusCode);
        Assert.Equal(updated.Headers.ETag, detail.Headers.ETag);
        Assert.Equal(new[] { 2 }, ReadPlaceIds(await detail.Content.ReadFromJsonAsync<JsonElement>()));
    }

    [SqlServerFact]
    public async Task UpdateWithoutIfMatchReturnsPreconditionRequiredAsync() {
        using var created = await CreateJourneyAsync("Journey requiring a precondition");
        int id = await ReadIdAsync(created);
        using var request = BuildUpdate($"{JOURNEYS_ROUTE}/{id}", "Changed journey", [2]);

        using var response = await m_client.SendAsync(request);

        var problem = await ReadProblemAsync(response, HttpStatusCode.PreconditionRequired);
        Assert.Equal(PROBLEM_TYPE_PREFIX + "if-match-required", problem.GetProperty("type").GetString());

        using var detail = await m_client.GetAsync($"{JOURNEYS_ROUTE}/{id}");
        Assert.Equal(HttpStatusCode.OK, detail.StatusCode);
        Assert.Equal(created.Headers.ETag, detail.Headers.ETag);
    }

    [SqlServerFact]
    public async Task ModelBindingAndBusinessValidationReturnDifferentStatusesAsync() {
        using var invalidQuery = await m_client.GetAsync($"{JOURNEYS_ROUTE}?startDateFrom=not-a-date");
        using var criteriaRequest = new HttpRequestMessage(HttpMethod.Get, $"{JOURNEYS_ROUTE}?page=0");
        criteriaRequest.Headers.Accept.ParseAdd("text/html");
        using var invalidCriteria = await m_client.SendAsync(criteriaRequest);
        using var invalidJourney = await m_client.PostAsJsonAsync(JOURNEYS_ROUTE, new {
            name = "Invalid date range",
            description = "The end date precedes the start date.",
            countryId = 1,
            startDate = "2027-06-05",
            endDate = "2027-06-04"
        });

        var bindingProblem = await ReadProblemAsync(invalidQuery, HttpStatusCode.BadRequest);
        var queryProblem = await ReadProblemAsync(invalidCriteria, HttpStatusCode.BadRequest);
        var journeyProblem = await ReadProblemAsync(invalidJourney, HttpStatusCode.UnprocessableEntity);

        Assert.NotEmpty(bindingProblem.GetProperty("errors").EnumerateObject());
        Assert.Equal(PROBLEM_TYPE_PREFIX + "invalid-request", queryProblem.GetProperty("type").GetString());
        Assert.NotEmpty(queryProblem.GetProperty("errors").EnumerateObject());
        Assert.Equal(PROBLEM_TYPE_PREFIX + "journey-validation-failed", journeyProblem.GetProperty("type").GetString());
        Assert.NotEmpty(journeyProblem.GetProperty("errors").EnumerateObject());
    }

    [SqlServerFact]
    public async Task MissingJourneyAndCountryHaveDistinctProblemTypesAsync() {
        using var missingJourney = await m_client.GetAsync($"{JOURNEYS_ROUTE}/{int.MaxValue}");
        using var countryRequest = new HttpRequestMessage(HttpMethod.Get, $"/api/countries/{int.MaxValue}/places");
        countryRequest.Headers.AcceptLanguage.ParseAdd("fr");
        using var missingCountry = await m_client.SendAsync(countryRequest);

        var journey = await ReadProblemAsync(missingJourney, HttpStatusCode.NotFound);
        var country = await ReadProblemAsync(missingCountry, HttpStatusCode.NotFound);

        Assert.Equal(PROBLEM_TYPE_PREFIX + "journey-not-found", journey.GetProperty("type").GetString());
        Assert.Equal(PROBLEM_TYPE_PREFIX + "country-not-found", country.GetProperty("type").GetString());
        Assert.Contains("fr", missingCountry.Content.Headers.ContentLanguage);
        Assert.Contains("Accept-Language", missingCountry.Headers.Vary);
        Assert.NotEmpty(country.GetProperty("detail").GetString()!);
        Assert.False(journey.TryGetProperty("errors", out _));
    }

    [SqlServerFact]
    public async Task InvalidIfMatchReturnsItsOwnTypeForMalformedValuesAndWildcardAsync() {
        using var created = await CreateJourneyAsync("Journey with an invalid precondition");
        int id = await ReadIdAsync(created);

        foreach (string value in new[] { "unquoted", "*" }) {
            using var request = BuildUpdate($"{JOURNEYS_ROUTE}/{id}", "Changed journey", [2]);
            request.Headers.TryAddWithoutValidation("If-Match", value);
            using var response = await m_client.SendAsync(request);

            var problem = await ReadProblemAsync(response, HttpStatusCode.BadRequest);
            Assert.Equal(PROBLEM_TYPE_PREFIX + "invalid-if-match", problem.GetProperty("type").GetString());
        }
    }

    [SqlServerFact]
    public async Task RoutingRejectsUnknownPathAndProvidesAllowForUnsupportedMethodAsync() {
        using var unknown = await m_client.GetAsync($"{JOURNEYS_ROUTE}/not-an-id");
        using var unsupported = await m_client.PostAsync($"{JOURNEYS_ROUTE}/1", content: null);

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, unsupported.StatusCode);
        Assert.Contains("GET", unsupported.Content.Headers.Allow);
        Assert.Contains("PUT", unsupported.Content.Headers.Allow);
    }

    public void Dispose() {
        m_client.Dispose();
    }

    private async Task<HttpResponseMessage> CreateJourneyAsync(string name, string startDate = "2027-06-05") {
        var response = await m_client.PostAsJsonAsync(JOURNEYS_ROUTE, new {
            name,
            description = "API contract fixture.",
            countryId = 1,
            startDate,
            currencyId = 1,
            amount = 100,
            placeIds = new[] { 1, 2 }
        });
        if (response.StatusCode != HttpStatusCode.Created) {
            using (response) {
                Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            }
        }

        return response;
    }

    private static HttpRequestMessage BuildUpdate(string route, string name, int[] placeIds) {
        return new HttpRequestMessage(HttpMethod.Put, route) {
            Content = JsonContent.Create(new {
                name,
                description = "API contract fixture.",
                countryId = 1,
                startDate = "2027-06-05",
                currencyId = 1,
                amount = 100,
                status = "Planning",
                placeIds
            })
        };
    }

    private static async Task<int> ReadIdAsync(HttpResponseMessage response) {
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("id").GetInt32();
    }

    private static int[] ReadPlaceIds(JsonElement journey) {
        return journey.GetProperty("placeIds").EnumerateArray().Select(id => id.GetInt32()).ToArray();
    }

    private static async Task AssertPageAsync(HttpResponseMessage response, int pageNumber, int[] expectedIds) {
        var page = await response.Content.ReadFromJsonAsync<JsonElement>();
        var itemIds = page.GetProperty("items").EnumerateArray()
            .Select(item => item.GetProperty("id").GetInt32());

        Assert.Equal(expectedIds, itemIds);
        Assert.Equal(pageNumber, page.GetProperty("page").GetInt32());
        Assert.Equal(2, page.GetProperty("pageSize").GetInt32());
        Assert.Equal(3, page.GetProperty("totalCount").GetInt32());
        Assert.Equal(2, page.GetProperty("totalPages").GetInt32());
    }

    private static void AssertStrongETag(HttpResponseMessage response, JsonElement body) {
        var eTag = Assert.IsType<EntityTagHeaderValue>(response.Headers.ETag);

        Assert.False(eTag.IsWeak);
        Assert.Equal($"\"{body.GetProperty("rowVersion").GetString()}\"", eTag.Tag);
    }

    private static async Task<JsonElement> ReadProblemAsync(HttpResponseMessage response, HttpStatusCode status) {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal((int)status, problem.GetProperty("status").GetInt32());
        Assert.NotEmpty(problem.GetProperty("traceId").GetString()!);
        return problem;
    }
}
