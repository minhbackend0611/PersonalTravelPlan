using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NSubstitute;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;
using Xunit;

namespace PersonalTravelPlan.Tests;

public sealed class JourneyWriteTests {
    [Fact]
    public async Task CreateWithDatesDefaultsToPlanningAndComputesDuration() {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();
        factory.ReferenceData.CountryExistsAsync(1, Arg.Any<CancellationToken>()).Returns(true);

        using var response = await client.PostAsJsonAsync("/api/journeys", new {
            name = "  Weekend  ",
            description = "  First trip  ",
            countryId = 1,
            startDate = new DateOnly(2027, 6, 5),
            endDate = new DateOnly(2027, 6, 7)
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(nameof(JourneyStatus.Planning), body.GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("metadata").ValueKind);
        factory.Journeys.Received(1).Add(Arg.Is<Journey>(journey =>
            journey.Name == "Weekend"
            && journey.Description == "First trip"
            && journey.Status == JourneyStatus.Planning
            && journey.DurationDays == 3
            && journey.DurationNights == 2));
        await factory.UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateWithMissingFieldsReturnsMvcFieldErrors() {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/journeys", new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var errors = body.GetProperty("errors");
        foreach (string field in new[] { "Name", "Description", "CountryId", "StartDate" }) {
            Assert.NotEmpty(errors.GetProperty(field).EnumerateArray());
        }
        Assert.False(body.TryGetProperty("detail", out _));
        factory.Journeys.DidNotReceive().Add(Arg.Any<Journey>());
        await factory.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("en", "Day does not match with Start date and End date.")]
    [InlineData("fr", "Jour n'est pas compatible avec Date de debút et Date de fin.")]
    public async Task CreateWithDurationBeyondTheDateRangeReturnsLocalizedFieldError(
        string language, string expectedMessage) {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.AcceptLanguage.ParseAdd(language);

        using var response = await client.PostAsJsonAsync("/api/journeys", new {
            name = "Weekend",
            description = "First trip",
            countryId = 1,
            startDate = new DateOnly(2027, 6, 5),
            endDate = new DateOnly(2027, 6, 7),
            durationDays = 4,
            durationNights = 3
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var error = Assert.Single(body.GetProperty("errors").GetProperty("DurationDays").EnumerateArray());
        Assert.Equal(expectedMessage, error.GetString());
        await factory.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateWithCurrentVersionAppliesChangesAndSavesOnce() {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();
        var journey = new Journey { Id = 1, Name = "Original", RowVersion = new byte[8] };
        factory.Journeys.GetByIdForUpdateAsync(1, Arg.Any<CancellationToken>()).Returns(journey);
        factory.ReferenceData.CountryExistsAsync(1, Arg.Any<CancellationToken>()).Returns(true);

        using var response = await client.PutAsJsonAsync("/api/journeys/1", new {
            name = "Changed",
            description = "First trip",
            countryId = 1,
            startDate = new DateOnly(2027, 6, 5),
            endDate = new DateOnly(2027, 6, 7),
            durationDays = 2,
            durationNights = 1,
            status = nameof(JourneyStatus.InProgress),
            version = journey.RowVersion
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Changed", body.GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(JourneyStatus.InProgress, journey.Status);
        Assert.Equal(2, journey.DurationDays);
        Assert.Equal(1, journey.DurationNights);
        await factory.UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateWithStaleVersionReturnsConflictWithoutSaving() {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();
        var journey = new Journey { Id = 1, Name = "Original", RowVersion = new byte[8] };
        factory.Journeys.GetByIdForUpdateAsync(1, Arg.Any<CancellationToken>()).Returns(journey);

        using var response = await client.PutAsJsonAsync("/api/journeys/1", new {
            name = "Changed",
            description = "First trip",
            countryId = 1,
            startDate = new DateOnly(2027, 6, 5),
            status = nameof(JourneyStatus.Planning),
            version = new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 }
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Journey version conflict", body.GetProperty("title").GetString());
        Assert.Equal("Refresh the journey data and try again.", body.GetProperty("detail").GetString());
        Assert.False(body.TryGetProperty("errors", out _));
        Assert.Equal("Original", journey.Name);
        await factory.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
