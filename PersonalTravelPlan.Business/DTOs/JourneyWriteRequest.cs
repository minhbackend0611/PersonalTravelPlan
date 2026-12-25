using System.ComponentModel.DataAnnotations;
using PersonalTravelPlan.Business.Errors;
using PersonalTravelPlan.Data.Entities;

namespace PersonalTravelPlan.Business.DTOs;

public abstract class JourneyWriteRequest {
    [Display(Name = "Name")]
    [Required(ErrorMessage = ErrorMessages.REQUIRED_FIELD)]
    [StringLength(JourneyLimits.NAME_MAX_LENGTH, ErrorMessage = ErrorMessages.MAXIMUM_LENGTH)]
    public string Name {
        get;
        set;
    } = string.Empty;

    [Display(Name = "Description")]
    [Required(ErrorMessage = ErrorMessages.REQUIRED_FIELD)]
    [StringLength(JourneyLimits.DESCRIPTION_MAX_LENGTH, ErrorMessage = ErrorMessages.MAXIMUM_LENGTH)]
    public string Description {
        get;
        set;
    } = string.Empty;

    [Display(Name = "Country")]
    [Required(ErrorMessage = ErrorMessages.REQUIRED_FIELD)]
    [Range(1, int.MaxValue, ErrorMessage = ErrorMessages.VALUE_OUT_OF_RANGE)]
    public int? CountryId {
        get;
        set;
    }

    [Display(Name = "Start date")]
    [Required(ErrorMessage = ErrorMessages.REQUIRED_FIELD)]
    public DateOnly? StartDate {
        get;
        set;
    }

    public DateOnly? EndDate {
        get;
        set;
    }

    [Display(Name = "Currency")]
    [Range(1, int.MaxValue, ErrorMessage = ErrorMessages.VALUE_OUT_OF_RANGE)]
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

    [Display(Name = "Status")]
    [Required(ErrorMessage = ErrorMessages.REQUIRED_FIELD)]
    [StringLength(JourneyLimits.STATUS_MAX_LENGTH, ErrorMessage = ErrorMessages.MAXIMUM_LENGTH)]
    public string Status {
        get;
        set;
    } = string.Empty;

    [Display(Name = "Places")]
    [Required(ErrorMessage = ErrorMessages.REQUIRED_FIELD)]
    public List<int> PlaceIds {
        get;
        set;
    } = new List<int>();
}
