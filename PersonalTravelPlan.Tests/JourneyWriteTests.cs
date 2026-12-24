using NSubstitute;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;
using NUnit.Framework;

namespace PersonalTravelPlan.Tests;

public sealed class JourneyWriteTests {
    private readonly JourneyServiceFixture m_fixture = new();

    [Test]
    public async Task CreateDefaultsStatusAndDurationFromDates() {
        m_fixture.ReferenceData.CountryExistsAsync(1, Arg.Any<CancellationToken>()).Returns(true);

        await m_fixture.Service.CreateJourneyAsync(new CreateJourneyRequest {
            Name = "  Weekend  ",
            Description = "  First trip  ",
            CountryId = 1,
            StartDate = new DateOnly(2027, 6, 5),
            EndDate = new DateOnly(2027, 6, 7)
        }, CancellationToken.None);

        m_fixture.Journeys.Received(1).Add(Arg.Is<Journey>(journey =>
            journey.Name == "Weekend"
            && journey.Description == "First trip"
            && journey.Status == JourneyStatus.Planning
            && journey.DurationDays == 3
            && journey.DurationNights == 2));
        await m_fixture.UnitOfWork.Received(1).SaveChangesAsync(CancellationToken.None);
    }

    [TestCase(0, 1, nameof(JourneyWriteRequest.DurationDays), nameof(ApiMessages.DurationMustBePositive))]
    [TestCase(1, 0, nameof(JourneyWriteRequest.DurationNights), nameof(ApiMessages.DurationMustBePositive))]
    [TestCase(3, 1, nameof(JourneyWriteRequest.DurationDays), nameof(ApiMessages.InvalidDayNightDifference))]
    [TestCase(4, 3, nameof(JourneyWriteRequest.DurationDays), nameof(ApiMessages.DurationDayOutsideDateRange))]
    [TestCase(3, 4, nameof(JourneyWriteRequest.DurationNights), nameof(ApiMessages.DurationNightOutsideDateRange))]
    public async Task CreateRejectsInvalidDuration(int days, int nights, string field, string expectedKey) {
        var request = new CreateJourneyRequest {
            Name = "Weekend",
            Description = "First trip",
            CountryId = 1,
            StartDate = new DateOnly(2027, 6, 5),
            EndDate = new DateOnly(2027, 6, 7),
            DurationDays = days,
            DurationNights = nights
        };

        var error = Assert.ThrowsAsync<JourneyValidationException>(() =>
            m_fixture.Service.CreateJourneyAsync(request, CancellationToken.None));

        Assert.That(error!.Errors[field], Is.EqualTo(expectedKey));
        m_fixture.Journeys.DidNotReceive().Add(Arg.Any<Journey>());
        await m_fixture.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task UpdateWithCurrentVersionKeepsValidExplicitDuration() {
        var journey = new Journey { Id = 1, Name = "Original", RowVersion = new byte[8] };
        m_fixture.Journeys.GetByIdForUpdateAsync(1, Arg.Any<CancellationToken>()).Returns(journey);
        m_fixture.ReferenceData.CountryExistsAsync(1, Arg.Any<CancellationToken>()).Returns(true);

        await m_fixture.Service.UpdateJourneyAsync(1, new UpdateJourneyRequest {
            Name = "Changed",
            Description = "First trip",
            CountryId = 1,
            StartDate = new DateOnly(2027, 6, 5),
            EndDate = new DateOnly(2027, 6, 7),
            DurationDays = 2,
            DurationNights = 1,
            Status = nameof(JourneyStatus.InProgress),
            Version = journey.RowVersion
        }, CancellationToken.None);

        Assert.That(journey.Name, Is.EqualTo("Changed"));
        Assert.That(journey.Status, Is.EqualTo(JourneyStatus.InProgress));
        Assert.That(journey.DurationDays, Is.EqualTo(2));
        Assert.That(journey.DurationNights, Is.EqualTo(1));
        await m_fixture.UnitOfWork.Received(1).SaveChangesAsync(CancellationToken.None);
    }

    [Test]
    public async Task UpdateWithStaleVersionLeavesJourneyUnchanged() {
        var journey = new Journey { Id = 1, Name = "Original", RowVersion = new byte[8] };
        m_fixture.Journeys.GetByIdForUpdateAsync(1, Arg.Any<CancellationToken>()).Returns(journey);
        var request = new UpdateJourneyRequest {
            Name = "Changed",
            Version = [1, 0, 0, 0, 0, 0, 0, 0]
        };

        Assert.ThrowsAsync<JourneyVersionMismatchException>(() =>
            m_fixture.Service.UpdateJourneyAsync(1, request, CancellationToken.None));

        Assert.That(journey.Name, Is.EqualTo("Original"));
        await m_fixture.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
