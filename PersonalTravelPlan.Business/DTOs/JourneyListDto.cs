namespace PersonalTravelPlan.Business.DTOs;

public sealed class JourneyListDto {
    public IReadOnlyList<JourneyListItemDto> Items {
        get;
        init;
    } = Array.Empty<JourneyListItemDto>();

    public int Page {
        get;
        init;
    }

    public int PageSize {
        get;
        init;
    }

    public int TotalCount {
        get;
        init;
    }

    public int TotalPages {
        get;
        init;
    }
}
