using System.ComponentModel.DataAnnotations;

namespace PersonalTravelPlan.Business.DTOs;

public sealed class UpdateJourneyRequest : JourneyWriteRequest {
    private const int ROW_VERSION_LENGTH = 8;

    [Display(Name = nameof(Version))]
    [Required(ErrorMessage = "RequiredField")]
    [Length(ROW_VERSION_LENGTH, ROW_VERSION_LENGTH, ErrorMessage = "InvalidJourneyVersion")]
    public byte[] Version {
        get;
        set;
    } = null!;
}
