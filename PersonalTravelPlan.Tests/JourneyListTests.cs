using NSubstitute;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Exceptions;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Data.Enums;
using PersonalTravelPlan.Data.Queries;
using Xunit;

namespace PersonalTravelPlan.Tests;

public sealed class JourneyListTests {
    private readonly JourneyServiceFixture m_fixture = new();

    [Theory]
    [InlineData(null, null)]
    [InlineData(10, null)]
    [InlineData(null, 20)]
    public async Task ListAllowsMissingAndOneSidedFilters(int? lower, int? upper) {
        var request = new JourneyListRequest { AmountFrom = lower, AmountTo = upper };
        m_fixture.Journeys.GetPageAsync(Arg.Any<JourneyListCriteria>(), Arg.Any<CancellationToken>())
            .Returns(((IReadOnlyList<JourneyListRow>)Array.Empty<JourneyListRow>(), 0));
        m_fixture.Mapper.Map<JourneyListItemDto[]>(Arg.Any<object>()).Returns(Array.Empty<JourneyListItemDto>());

        var page = await m_fixture.Service.GetJourneysAsync(request, CancellationToken.None);

        Assert.Empty(page.Items);
        Assert.Equal(1, page.Page);
        Assert.Equal(5, page.PageSize);
        Assert.Equal(0, page.TotalPages);
        await m_fixture.Journeys.Received(1).GetPageAsync(
            Arg.Is<JourneyListCriteria>(criteria => criteria.AmountFrom == lower
                && criteria.AmountTo == upper
                && criteria.SortBy == JourneySortField.StartDate
                && !criteria.SortDescending),
            CancellationToken.None);
    }

    [Fact]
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

        Assert.Equal(3, Assert.Single(page.Items).Id);
        Assert.Equal(2, page.Page);
        Assert.Equal(2, page.PageSize);
        Assert.Equal(3, page.TotalCount);
        Assert.Equal(2, page.TotalPages);
        await m_fixture.Journeys.Received(1).GetPageAsync(
            Arg.Is<JourneyListCriteria>(criteria => criteria.Search == "Weekend"
                && criteria.Status == JourneyStatus.Planning
                && criteria.SortBy == JourneySortField.Name
                && criteria.SortDescending
                && criteria.Page == 2
                && criteria.PageSize == 2),
            CancellationToken.None);
    }

    [Fact]
    public async Task ListRejectsReversedRangeBeforeQuerying() {
        var request = new JourneyListRequest { AmountFrom = 20, AmountTo = 10 };

        var error = await Assert.ThrowsAsync<JourneyListQueryException>(() =>
            m_fixture.Service.GetJourneysAsync(request, CancellationToken.None));

        Assert.Equal(nameof(ApiMessages.InvalidFilterRange), error.Errors[nameof(request.AmountTo)]);
        await m_fixture.Journeys.DidNotReceive().GetPageAsync(
            Arg.Any<JourneyListCriteria>(), Arg.Any<CancellationToken>());
    }
}
