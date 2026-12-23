using System.ComponentModel.DataAnnotations;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Business.DTOs;

public sealed class UpdateJourneyRequest : JourneyWriteRequest {
    private const int ROW_VERSION_LENGTH = 8;

    [Display(Name = nameof(ApiMessages.Version))]
    [Required(ErrorMessage = nameof(ApiMessages.RequiredField))]
    [Length(ROW_VERSION_LENGTH, ROW_VERSION_LENGTH, ErrorMessage = nameof(ApiMessages.InvalidJourneyVersion))]
    public byte[] Version {
        get;
        set;
    } = null!;
}
