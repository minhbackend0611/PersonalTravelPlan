using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NSubstitute;
using PersonalTravelPlan.Data.Enums;
using PersonalTravelPlan.Data.Queries;
using Xunit;

namespace PersonalTravelPlan.Tests;

public sealed class JourneyListTests {
    [Theory]
    [InlineData("/api/journeys", null, null)]
    [InlineData("/api/journeys?amountFrom=10", 10, null)]
    [InlineData("/api/journeys?amountTo=20", null, 20)]
    public async Task ListAllowsMissingAndOneSidedFilters(string url, int? lower, int? upper) {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();
        factory.Journeys.GetPageAsync(Arg.Any<JourneyListCriteria>(), Arg.Any<CancellationToken>())
            .Returns(((IReadOnlyList<JourneyListRow>)Array.Empty<JourneyListRow>(), 0));

        using var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Empty(body.GetProperty("data").EnumerateArray());
        var pagination = body.GetProperty("metadata").GetProperty("pagination");
        Assert.Equal(1, pagination.GetProperty("page").GetInt32());
        Assert.Equal(5, pagination.GetProperty("pageSize").GetInt32());
        Assert.Equal(0, pagination.GetProperty("totalCount").GetInt32());
        await factory.Journeys.Received(1).GetPageAsync(
            Arg.Is<JourneyListCriteria>(criteria => criteria.AmountFrom == lower
                && criteria.AmountTo == upper
                && criteria.SortBy == JourneySortField.StartDate
                && !criteria.SortDescending),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ListPassesSearchSortingAndPaginationToTheRepository() {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();
        IReadOnlyList<JourneyListRow> rows = [new JourneyListRow { Id = 2, Name = "Weekend" }];
        factory.Journeys.GetPageAsync(Arg.Any<JourneyListCriteria>(), Arg.Any<CancellationToken>())
            .Returns((rows, 3));

        using var response = await client.GetAsync(
            "/api/journeys?search=%20Weekend%20&status=Planning&sortBy=Name&sortDirection=desc&page=2&pageSize=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var item = Assert.Single(body.GetProperty("data").EnumerateArray());
        Assert.Equal("Weekend", item.GetProperty("name").GetString());
        var pagination = body.GetProperty("metadata").GetProperty("pagination");
        Assert.Equal(2, pagination.GetProperty("page").GetInt32());
        Assert.Equal(1, pagination.GetProperty("pageSize").GetInt32());
        Assert.Equal(3, pagination.GetProperty("totalCount").GetInt32());
        Assert.Equal(3, pagination.GetProperty("totalPages").GetInt32());
        await factory.Journeys.Received(1).GetPageAsync(
            Arg.Is<JourneyListCriteria>(criteria => criteria.Search == "Weekend"
                && criteria.Status == JourneyStatus.Planning
                && criteria.SortBy == JourneySortField.Name
                && criteria.SortDescending
                && criteria.Page == 2
                && criteria.PageSize == 1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ListWithReversedRangeReturnsFieldErrorBeforeQuerying() {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/journeys?amountFrom=20&amountTo=10");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEmpty(body.GetProperty("errors").GetProperty("AmountTo").EnumerateArray());
        await factory.Journeys.DidNotReceive().GetPageAsync(
            Arg.Any<JourneyListCriteria>(), Arg.Any<CancellationToken>());
    }
}
