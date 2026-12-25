using System.ComponentModel.DataAnnotations;
using PersonalTravelPlan.Business.Errors;

namespace PersonalTravelPlan.Business.DTOs;

public sealed class UpdateJourneyRequest : JourneyWriteRequest {
    private const int ROW_VERSION_LENGTH = 8;

    [Display(Name = "Version")]
    [Required(ErrorMessage = ErrorMessages.REQUIRED_FIELD)]
    [Length(ROW_VERSION_LENGTH, ROW_VERSION_LENGTH, ErrorMessage = ErrorMessages.INVALID_JOURNEY_VERSION)]
    public byte[] Version {
        get;
        set;
    } = null!;
}
