using Microsoft.EntityFrameworkCore;
using NSubstitute;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Validation;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;
using NUnit.Framework;

namespace PersonalTravelPlan.Tests;

public sealed class JourneyDeletionTests {
    private readonly JourneyServiceFixture m_fixture = new();

    [Test]
    public async Task DeletePlanningJourneyRemovesItAndSavesOnce() {
        var journey = new Journey { Id = 1, Status = JourneyStatus.Planning };
        m_fixture.Journeys.GetByIdForDeleteAsync(1, Arg.Any<CancellationToken>()).Returns(journey);

        await m_fixture.Service.DeleteJourneyAsync(1, CancellationToken.None);

        m_fixture.Journeys.Received(1).Remove(journey);
        await m_fixture.UnitOfWork.Received(1).SaveChangesAsync(CancellationToken.None);
    }

    [TestCase(new int[0])]
    [TestCase(new[] { 1, 0 })]
    public async Task BulkDeleteRejectsInvalidIdsBeforeQuerying(int[] ids) {
        var request = new BulkDeleteJourneysRequest { JourneyIds = ids };

        var error = Assert.ThrowsAsync<InvalidBulkDeleteJourneyIdsException>(() =>
            m_fixture.Service.BulkDeleteJourneysAsync(request, CancellationToken.None));

        var fieldError = error!.Errors[nameof(request.JourneyIds)];
        Assert.That(fieldError.Code, Is.EqualTo(FieldErrorCodes.INVALID_BULK_DELETE_IDS));
        Assert.That(fieldError.Params["minItems"], Is.EqualTo(1));
        Assert.That(fieldError.Params["minId"], Is.EqualTo(1));
        await m_fixture.Journeys.DidNotReceive().GetByIdsForDeleteAsync(
            Arg.Any<int[]>(), Arg.Any<CancellationToken>());
        await VerifyNoBulkWriteAsync();
    }

    [TestCase(JourneyStatus.InProgress)]
    [TestCase(JourneyStatus.Finished)]
    public async Task BulkDeleteRejectsEntireBatchWhenOneJourneyIsNotPlanning(JourneyStatus status) {
        m_fixture.Journeys.GetByIdsForDeleteAsync(Arg.Any<int[]>(), Arg.Any<CancellationToken>())
            .Returns(new List<Journey> {
                new() { Id = 1, Status = JourneyStatus.Planning },
                new() { Id = 2, Status = status }
            });

        var error = Assert.ThrowsAsync<JourneyDeletionNotAllowedException>(() =>
            m_fixture.Service.BulkDeleteJourneysAsync(
                new BulkDeleteJourneysRequest { JourneyIds = [1, 2] }, CancellationToken.None));

        Assert.That(error!.ProblemType, Is.EqualTo(ProblemTypes.JOURNEY_DELETION_NOT_ALLOWED));
        await VerifyNoBulkWriteAsync();
    }

    [Test]
    public async Task BulkDeleteRejectsEntireBatchWhenOneJourneyIsMissing() {
        m_fixture.Journeys.GetByIdsForDeleteAsync(Arg.Any<int[]>(), Arg.Any<CancellationToken>())
            .Returns(new List<Journey> { new() { Id = 1, Status = JourneyStatus.Planning } });

        var error = Assert.ThrowsAsync<JourneyNotFoundException>(() =>
            m_fixture.Service.BulkDeleteJourneysAsync(
                new BulkDeleteJourneysRequest { JourneyIds = [1, 2] }, CancellationToken.None));

        Assert.That(error!.JourneyId, Is.EqualTo(2));
        await VerifyNoBulkWriteAsync();
    }

    [Test]
    public async Task BulkDeleteRemovesDistinctPlanningJourneysAndSavesOnce() {
        int[] requestedIds = [];
        int[] removedIds = [];
        var journeys = new List<Journey> {
            new() { Id = 2, Status = JourneyStatus.Planning },
            new() { Id = 1, Status = JourneyStatus.Planning }
        };
        m_fixture.Journeys.GetByIdsForDeleteAsync(
            Arg.Do<int[]>(ids => requestedIds = ids), Arg.Any<CancellationToken>()).Returns(journeys);
        m_fixture.Journeys.RemoveRange(
            Arg.Do<IEnumerable<Journey>>(selection => removedIds = selection.Select(journey => journey.Id).ToArray()));

        await m_fixture.Service.BulkDeleteJourneysAsync(
            new BulkDeleteJourneysRequest { JourneyIds = [2, 1, 2] }, CancellationToken.None);

        Assert.That(requestedIds, Is.EquivalentTo(new[] { 1, 2 }));
        Assert.That(removedIds, Is.EquivalentTo(new[] { 1, 2 }));
        await m_fixture.Journeys.Received(1).GetByIdsForDeleteAsync(
            Arg.Any<int[]>(), CancellationToken.None);
        m_fixture.Journeys.Received(1).RemoveRange(Arg.Any<IEnumerable<Journey>>());
        await m_fixture.UnitOfWork.Received(1).SaveChangesAsync(CancellationToken.None);
    }

    [Test]
    public async Task BulkDeleteConvertsConcurrencyFailureAndDoesNotRetry() {
        m_fixture.Journeys.GetByIdsForDeleteAsync(Arg.Any<int[]>(), Arg.Any<CancellationToken>())
            .Returns(new List<Journey> {
                new() { Id = 1, Status = JourneyStatus.Planning },
                new() { Id = 2, Status = JourneyStatus.Planning }
            });
        var conflict = new DbUpdateConcurrencyException();
        m_fixture.UnitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<int>(conflict));

        var error = Assert.ThrowsAsync<JourneyVersionMismatchException>(() =>
            m_fixture.Service.BulkDeleteJourneysAsync(
                new BulkDeleteJourneysRequest { JourneyIds = [1, 2] }, CancellationToken.None));

        Assert.That(error!.InnerException, Is.SameAs(conflict));
        await m_fixture.UnitOfWork.Received(1).SaveChangesAsync(CancellationToken.None);
    }

    private async Task VerifyNoBulkWriteAsync() {
        m_fixture.Journeys.DidNotReceive().RemoveRange(Arg.Any<IEnumerable<Journey>>());
        await m_fixture.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
