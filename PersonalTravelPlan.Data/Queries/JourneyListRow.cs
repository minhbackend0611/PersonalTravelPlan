using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Data.Queries;

public sealed class JourneyListRow {
    public int Id {
        get;
        init;
    }

    public string Name {
        get;
        init;
    } = string.Empty;

    public string Description {
        get;
        init;
    } = string.Empty;

    public int CountryId {
        get;
        init;
    }

    public string CountryName {
        get;
        init;
    } = string.Empty;

    public string CountryCode {
        get;
        init;
    } = string.Empty;

    public DateOnly StartDate {
        get;
        init;
    }

    public DateOnly? EndDate {
        get;
        init;
    }

    public int? CurrencyId {
        get;
        init;
    }

    public string? CurrencyCode {
        get;
        init;
    }

    public decimal? Amount {
        get;
        init;
    }

    public JourneyStatus Status {
        get;
        init;
    }
}
