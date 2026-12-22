using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Business.DTOs;

public sealed class CreateJourneyRequest : JourneyWriteRequest {
    public CreateJourneyRequest() {
        Status = nameof(JourneyStatus.Planning);
    }
}
