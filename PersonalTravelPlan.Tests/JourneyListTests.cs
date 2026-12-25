using NSubstitute;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Business.Validation;
using PersonalTravelPlan.Data.Enums;
using PersonalTravelPlan.Data.Queries;
using NUnit.Framework;

namespace PersonalTravelPlan.Tests;

public sealed class JourneyListTests {
    private readonly JourneyServiceFixture m_fixture = new();

    [TestCase(null, null)]
    [TestCase(10, null)]
    [TestCase(null, 20)]
    public async Task ListAllowsMissingAndOneSidedFilters(int? lower, int? upper) {
        var request = new JourneyListRequest { AmountFrom = lower, AmountTo = upper };
        m_fixture.Journeys.GetPageAsync(Arg.Any<JourneyListCriteria>(), Arg.Any<CancellationToken>())
            .Returns(((IReadOnlyList<JourneyListRow>)Array.Empty<JourneyListRow>(), 0));
        m_fixture.Mapper.Map<JourneyListItemDto[]>(Arg.Any<object>()).Returns(Array.Empty<JourneyListItemDto>());

        var page = await m_fixture.Service.GetJourneysAsync(request, CancellationToken.None);

        Assert.That(page.Items, Is.Empty);
        Assert.That(page.Page, Is.EqualTo(1));
        Assert.That(page.PageSize, Is.EqualTo(5));
        Assert.That(page.TotalPages, Is.Zero);
        await m_fixture.Journeys.Received(1).GetPageAsync(
            Arg.Is<JourneyListCriteria>(criteria => criteria.AmountFrom == lower
                && criteria.AmountTo == upper
                && criteria.SortBy == JourneySortField.StartDate
                && !criteria.SortDescending),
            CancellationToken.None);
    }

    [Test]
    public async Task ListPassesCriteriaAndRoundsUpTheTotalPages() {
        var request = new JourneyListRequest {
            Search = " Weekend ",
            Status = nameof(JourneyStatus.Planning),
            SortBy = nameof(JourneySortField.Name),
            SortDirection = "desc",
            Page = 2,
            PageSize = 2
        };
        IReadOnlyList<JourneyListRow> rows = [new JourneyListRow { Id = 3, Name = "Weekend" }];
        m_fixture.Journeys.GetPageAsync(Arg.Any<JourneyListCriteria>(), Arg.Any<CancellationToken>())
            .Returns((rows, 3));
        m_fixture.Mapper.Map<JourneyListItemDto[]>(rows).Returns([new JourneyListItemDto { Id = 3 }]);

        var page = await m_fixture.Service.GetJourneysAsync(request, CancellationToken.None);

        Assert.That(page.Items.Select(item => item.Id), Is.EqualTo(new[] { 3 }));
        Assert.That(page.Page, Is.EqualTo(2));
        Assert.That(page.PageSize, Is.EqualTo(2));
        Assert.That(page.TotalCount, Is.EqualTo(3));
        Assert.That(page.TotalPages, Is.EqualTo(2));
        await m_fixture.Journeys.Received(1).GetPageAsync(
            Arg.Is<JourneyListCriteria>(criteria => criteria.Search == "Weekend"
                && criteria.Status == JourneyStatus.Planning
                && criteria.SortBy == JourneySortField.Name
                && criteria.SortDescending
                && criteria.Page == 2
                && criteria.PageSize == 2),
            CancellationToken.None);
    }

    [Test]
    public async Task ListRejectsReversedRangeBeforeQuerying() {
        var request = new JourneyListRequest { AmountFrom = 20, AmountTo = 10 };

        var error = Assert.ThrowsAsync<JourneyListQueryException>(() =>
            m_fixture.Service.GetJourneysAsync(request, CancellationToken.None));

        var fieldError = error!.Errors[nameof(request.AmountTo)];
        Assert.That(fieldError.Code, Is.EqualTo(FieldErrorCodes.INVALID_FILTER_RANGE));
        Assert.That(fieldError.MessageKey, Is.EqualTo(nameof(ApiMessages.InvalidFilterRange)));
        Assert.That(fieldError.Params["lowerBoundField"], Is.EqualTo("amountFrom"));
        await m_fixture.Journeys.DidNotReceive().GetPageAsync(
            Arg.Any<JourneyListCriteria>(), Arg.Any<CancellationToken>());
    }
}
