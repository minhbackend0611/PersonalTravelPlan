using System.ComponentModel.DataAnnotations;

namespace PersonalTravelPlan.Business.DTOs;

public abstract class JourneyWriteRequest {
    private const string REQUIRED_FIELD = "RequiredField";
    private const string MAXIMUM_LENGTH = "MaximumLength";
    private const string VALUE_OUT_OF_RANGE = "ValueOutOfRange";

    [Display(Name = nameof(Name))]
    [Required(ErrorMessage = REQUIRED_FIELD)]
    [StringLength(200, ErrorMessage = MAXIMUM_LENGTH)]
    public string Name {
        get;
        set;
    } = string.Empty;

    [Display(Name = nameof(Description))]
    [Required(ErrorMessage = REQUIRED_FIELD)]
    [StringLength(2000, ErrorMessage = MAXIMUM_LENGTH)]
    public string Description {
        get;
        set;
    } = string.Empty;

    [Display(Name = nameof(CountryId))]
    [Required(ErrorMessage = REQUIRED_FIELD)]
    [Range(1, int.MaxValue, ErrorMessage = VALUE_OUT_OF_RANGE)]
    public int? CountryId {
        get;
        set;
    }

    [Display(Name = nameof(StartDate))]
    [Required(ErrorMessage = REQUIRED_FIELD)]
    public DateOnly? StartDate {
        get;
        set;
    }

    public DateOnly? EndDate {
        get;
        set;
    }

    [Display(Name = nameof(CurrencyId))]
    [Range(1, int.MaxValue, ErrorMessage = VALUE_OUT_OF_RANGE)]
    public int? CurrencyId {
        get;
        set;
    }

    public decimal? Amount {
        get;
        set;
    }

    public int? DurationDays {
        get;
        set;
    }

    public int? DurationNights {
        get;
        set;
    }

    [Display(Name = nameof(Status))]
    [Required(ErrorMessage = REQUIRED_FIELD)]
    [StringLength(20, ErrorMessage = MAXIMUM_LENGTH)]
    public string Status {
        get;
        set;
    } = string.Empty;

    [Display(Name = nameof(PlaceIds))]
    [Required(ErrorMessage = REQUIRED_FIELD)]
    public List<int> PlaceIds {
        get;
        set;
    } = new List<int>();
}
