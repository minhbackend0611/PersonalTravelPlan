using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Data.Queries;

public sealed class JourneyListCriteria {
    public string? Search {
        get;
        init;
    }

    public int? CountryId {
        get;
        init;
    }

    public int? CurrencyId {
        get;
        init;
    }

    public decimal? AmountFrom {
        get;
        init;
    }

    public decimal? AmountTo {
        get;
        init;
    }

    public DateOnly? StartDateFrom {
        get;
        init;
    }

    public DateOnly? StartDateTo {
        get;
        init;
    }

    public DateOnly? EndDateFrom {
        get;
        init;
    }

    public DateOnly? EndDateTo {
        get;
        init;
    }

    public JourneyStatus? Status {
        get;
        init;
    }

    public JourneySortField SortBy {
        get;
        init;
    }

    public bool SortDescending {
        get;
        init;
    }

    public int Page {
        get;
        init;
    }

    public int PageSize {
        get;
        init;
    }
}
