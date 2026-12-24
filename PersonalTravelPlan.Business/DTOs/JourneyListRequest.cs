using System.ComponentModel.DataAnnotations;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Business.DTOs;

public sealed class JourneyListRequest {
    public const int MIN_PAGE_SIZE = 1;
    public const int MAX_PAGE_SIZE = 100;

    private const int DEFAULT_PAGE_SIZE = 5;
    private const int MAX_SEARCH_LENGTH = 2000;
    private const string MAXIMUM_LENGTH = nameof(ApiMessages.MaximumLength);

    [Display(Name = nameof(ApiMessages.Search))]
    [StringLength(MAX_SEARCH_LENGTH, ErrorMessage = MAXIMUM_LENGTH)]
    public string? Search {
        get;
        set;
    }

    public int? CountryId {
        get;
        set;
    }

    public int? CurrencyId {
        get;
        set;
    }

    public decimal? AmountFrom {
        get;
        set;
    }

    public decimal? AmountTo {
        get;
        set;
    }

    public DateOnly? StartDateFrom {
        get;
        set;
    }

    public DateOnly? StartDateTo {
        get;
        set;
    }

    public DateOnly? EndDateFrom {
        get;
        set;
    }

    public DateOnly? EndDateTo {
        get;
        set;
    }

    public string? Status {
        get;
        set;
    }

    [Required(AllowEmptyStrings = true, ErrorMessage = nameof(ApiMessages.MvcRequiredField))]
    public string SortBy {
        get;
        set;
    } = "startDate";

    [Required(AllowEmptyStrings = true, ErrorMessage = nameof(ApiMessages.MvcRequiredField))]
    public string SortDirection {
        get;
        set;
    } = "asc";

    public int Page {
        get;
        set;
    } = 1;

    public int PageSize {
        get;
        set;
    } = DEFAULT_PAGE_SIZE;
}
