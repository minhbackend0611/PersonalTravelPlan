using Microsoft.EntityFrameworkCore;
using NSubstitute;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;
using Xunit;

namespace PersonalTravelPlan.Tests;

public sealed class JourneyDeletionTests {
    private readonly JourneyServiceFixture m_fixture = new();

    [Fact]
    public async Task DeletePlanningJourneyRemovesItAndSavesOnce() {
        var journey = new Journey { Id = 1, Status = JourneyStatus.Planning };
        m_fixture.Journeys.GetByIdForDeleteAsync(1, Arg.Any<CancellationToken>()).Returns(journey);

        await m_fixture.Service.DeleteJourneyAsync(1, CancellationToken.None);

        m_fixture.Journeys.Received(1).Remove(journey);
        await m_fixture.UnitOfWork.Received(1).SaveChangesAsync(CancellationToken.None);
    }

    [Theory]
    [InlineData(new int[0])]
    [InlineData(new[] { 1, 0 })]
    public async Task BulkDeleteRejectsInvalidIdsBeforeQuerying(int[] ids) {
        var request = new BulkDeleteJourneysRequest { JourneyIds = ids };

        var error = await Assert.ThrowsAsync<InvalidBulkDeleteJourneyIdsException>(() =>
            m_fixture.Service.BulkDeleteJourneysAsync(request, CancellationToken.None));

        Assert.Contains(nameof(request.JourneyIds), error.Errors.Keys);
        await m_fixture.Journeys.DidNotReceive().GetByIdsForDeleteAsync(
            Arg.Any<int[]>(), Arg.Any<CancellationToken>());
        await VerifyNoBulkWriteAsync();
    }

    [Theory]
    [InlineData(JourneyStatus.InProgress)]
    [InlineData(JourneyStatus.Finished)]
    public async Task BulkDeleteRejectsEntireBatchWhenOneJourneyIsNotPlanning(JourneyStatus status) {
        m_fixture.Journeys.GetByIdsForDeleteAsync(Arg.Any<int[]>(), Arg.Any<CancellationToken>())
            .Returns(new List<Journey> {
                new() { Id = 1, Status = JourneyStatus.Planning },
                new() { Id = 2, Status = status }
            });

        await Assert.ThrowsAsync<JourneyDeletionNotAllowedException>(() =>
            m_fixture.Service.BulkDeleteJourneysAsync(
                new BulkDeleteJourneysRequest { JourneyIds = [1, 2] }, CancellationToken.None));

        await VerifyNoBulkWriteAsync();
    }

    [Fact]
    public async Task BulkDeleteRejectsEntireBatchWhenOneJourneyIsMissing() {
        m_fixture.Journeys.GetByIdsForDeleteAsync(Arg.Any<int[]>(), Arg.Any<CancellationToken>())
            .Returns(new List<Journey> { new() { Id = 1, Status = JourneyStatus.Planning } });

        var error = await Assert.ThrowsAsync<JourneyNotFoundException>(() =>
            m_fixture.Service.BulkDeleteJourneysAsync(
                new BulkDeleteJourneysRequest { JourneyIds = [1, 2] }, CancellationToken.None));

        Assert.Equal(2, error.JourneyId);
        await VerifyNoBulkWriteAsync();
    }

    [Fact]
    public async Task BulkDeleteRemovesDistinctPlanningJourneysAndSavesOnce() {
        var journeys = new List<Journey> {
            new() { Id = 1, Status = JourneyStatus.Planning },
            new() { Id = 2, Status = JourneyStatus.Planning }
        };
        m_fixture.Journeys.GetByIdsForDeleteAsync(Arg.Any<int[]>(), Arg.Any<CancellationToken>()).Returns(journeys);

        await m_fixture.Service.BulkDeleteJourneysAsync(
            new BulkDeleteJourneysRequest { JourneyIds = [1, 2, 1] }, CancellationToken.None);

        await m_fixture.Journeys.Received(1).GetByIdsForDeleteAsync(
            Arg.Is<int[]>(ids => ids.SequenceEqual(new[] { 1, 2 })), CancellationToken.None);
        m_fixture.Journeys.Received(1).RemoveRange(
            Arg.Is<IEnumerable<Journey>>(selection => selection.SequenceEqual(journeys)));
        await m_fixture.UnitOfWork.Received(1).SaveChangesAsync(CancellationToken.None);
    }

    [Fact]
    public async Task BulkDeleteConvertsConcurrencyFailureAndDoesNotRetry() {
        m_fixture.Journeys.GetByIdsForDeleteAsync(Arg.Any<int[]>(), Arg.Any<CancellationToken>())
            .Returns(new List<Journey> {
                new() { Id = 1, Status = JourneyStatus.Planning },
                new() { Id = 2, Status = JourneyStatus.Planning }
            });
        var conflict = new DbUpdateConcurrencyException();
        m_fixture.UnitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<int>(conflict));

        var error = await Assert.ThrowsAsync<JourneyVersionMismatchException>(() =>
            m_fixture.Service.BulkDeleteJourneysAsync(
                new BulkDeleteJourneysRequest { JourneyIds = [1, 2] }, CancellationToken.None));

        Assert.Same(conflict, error.InnerException);
        await m_fixture.UnitOfWork.Received(1).SaveChangesAsync(CancellationToken.None);
    }

    private async Task VerifyNoBulkWriteAsync() {
        m_fixture.Journeys.DidNotReceive().RemoveRange(Arg.Any<IEnumerable<Journey>>());
        await m_fixture.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
