using System.ComponentModel.DataAnnotations;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Data.Entities;

namespace PersonalTravelPlan.Business.DTOs;

public abstract class JourneyWriteRequest {
    private const string REQUIRED_FIELD = nameof(ApiMessages.RequiredField);
    private const string MAXIMUM_LENGTH = nameof(ApiMessages.MaximumLength);
    private const string VALUE_OUT_OF_RANGE = nameof(ApiMessages.ValueOutOfRange);

    [Display(Name = nameof(ApiMessages.Name))]
    [Required(ErrorMessage = REQUIRED_FIELD)]
    [StringLength(JourneyLimits.NAME_MAX_LENGTH, ErrorMessage = MAXIMUM_LENGTH)]
    public string Name {
        get;
        set;
    } = string.Empty;

    [Display(Name = nameof(ApiMessages.Description))]
    [Required(ErrorMessage = REQUIRED_FIELD)]
    [StringLength(JourneyLimits.DESCRIPTION_MAX_LENGTH, ErrorMessage = MAXIMUM_LENGTH)]
    public string Description {
        get;
        set;
    } = string.Empty;

    [Display(Name = nameof(ApiMessages.CountryId))]
    [Required(ErrorMessage = REQUIRED_FIELD)]
    [Range(1, int.MaxValue, ErrorMessage = VALUE_OUT_OF_RANGE)]
    public int? CountryId {
        get;
        set;
    }

    [Display(Name = nameof(ApiMessages.StartDate))]
    [Required(ErrorMessage = REQUIRED_FIELD)]
    public DateOnly? StartDate {
        get;
        set;
    }

    public DateOnly? EndDate {
        get;
        set;
    }

    [Display(Name = nameof(ApiMessages.CurrencyId))]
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

    [Display(Name = nameof(ApiMessages.Status))]
    [Required(ErrorMessage = REQUIRED_FIELD)]
    [StringLength(JourneyLimits.STATUS_MAX_LENGTH, ErrorMessage = MAXIMUM_LENGTH)]
    public string Status {
        get;
        set;
    } = string.Empty;

    [Display(Name = nameof(ApiMessages.PlaceIds))]
    [Required(ErrorMessage = REQUIRED_FIELD)]
    public List<int> PlaceIds {
        get;
        set;
    } = new List<int>();
}
