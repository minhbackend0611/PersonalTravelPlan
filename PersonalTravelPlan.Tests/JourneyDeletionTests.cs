using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;
using Xunit;

namespace PersonalTravelPlan.Tests;

public sealed class JourneyDeletionTests {
    private const string BULK_DELETE_URL = "/api/journeys/bulk-delete";

    [Fact]
    public async Task DeletePlanningJourneySavesOnceAndReturnsNoContent() {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();
        var journey = new Journey { Id = 1, Status = JourneyStatus.Planning };
        factory.Journeys.GetByIdForDeleteAsync(1, Arg.Any<CancellationToken>()).Returns(journey);

        using var response = await client.DeleteAsync("/api/journeys/1");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsByteArrayAsync());
        factory.Journeys.Received(1).Remove(journey);
        await factory.UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(new int[0])]
    [InlineData(new[] { 1, 0 })]
    public async Task BulkDeleteWithInvalidIdsReturnsFieldErrorBeforeQuerying(int[] ids) {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(BULK_DELETE_URL, new { journeyIds = ids });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEmpty(body.GetProperty("errors").GetProperty("JourneyIds").EnumerateArray());
        await factory.Journeys.DidNotReceive().GetByIdsForDeleteAsync(
            Arg.Any<int[]>(), Arg.Any<CancellationToken>());
        factory.Journeys.DidNotReceive().RemoveRange(Arg.Any<IEnumerable<Journey>>());
        await factory.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(JourneyStatus.InProgress)]
    [InlineData(JourneyStatus.Finished)]
    public async Task BulkDeleteWithNonPlanningJourneyRejectsEntireBatch(JourneyStatus blockedStatus) {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();
        factory.Journeys.GetByIdsForDeleteAsync(Arg.Any<int[]>(), Arg.Any<CancellationToken>())
            .Returns(new List<Journey> {
                new() { Id = 1, Status = JourneyStatus.Planning },
                new() { Id = 2, Status = blockedStatus }
            });

        using var response = await client.PostAsJsonAsync(BULK_DELETE_URL, new { journeyIds = new[] { 1, 2 } });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Journey deletion not allowed", body.GetProperty("title").GetString());
        Assert.Equal("Only journeys in Planning status can be deleted.", body.GetProperty("detail").GetString());
        Assert.False(body.TryGetProperty("errors", out _));
        factory.Journeys.DidNotReceive().RemoveRange(Arg.Any<IEnumerable<Journey>>());
        await factory.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task BulkDeleteWithMissingJourneyRejectsEntireBatch() {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();
        factory.Journeys.GetByIdsForDeleteAsync(Arg.Any<int[]>(), Arg.Any<CancellationToken>())
            .Returns(new List<Journey> { new() { Id = 1, Status = JourneyStatus.Planning } });

        using var response = await client.PostAsJsonAsync(BULK_DELETE_URL, new { journeyIds = new[] { 1, 2 } });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        factory.Journeys.DidNotReceive().RemoveRange(Arg.Any<IEnumerable<Journey>>());
        await factory.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(false, HttpStatusCode.NoContent)]
    [InlineData(true, HttpStatusCode.Conflict)]
    public async Task BulkDeleteAttemptsOneSaveForDistinctPlanningJourneys(
        bool hasConcurrencyConflict, HttpStatusCode expectedStatus) {
        using var factory = new JourneyApiFactory();
        using var client = factory.CreateClient();
        var journeys = new List<Journey> {
            new() { Id = 1, Status = JourneyStatus.Planning },
            new() { Id = 2, Status = JourneyStatus.Planning }
        };
        factory.Journeys.GetByIdsForDeleteAsync(Arg.Any<int[]>(), Arg.Any<CancellationToken>()).Returns(journeys);
        if (hasConcurrencyConflict) {
            factory.UnitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
                .Returns(Task.FromException<int>(new DbUpdateConcurrencyException()));
        }

        using var response = await client.PostAsJsonAsync(BULK_DELETE_URL, new { journeyIds = new[] { 1, 2, 1 } });

        Assert.Equal(expectedStatus, response.StatusCode);
        await factory.Journeys.Received(1).GetByIdsForDeleteAsync(
            Arg.Is<int[]>(ids => ids.SequenceEqual(new[] { 1, 2 })), Arg.Any<CancellationToken>());
        factory.Journeys.Received(1).RemoveRange(
            Arg.Is<IEnumerable<Journey>>(selection => selection.SequenceEqual(journeys)));
        await factory.UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
