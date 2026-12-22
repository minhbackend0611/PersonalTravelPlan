namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyNotFoundException : Exception {
    public JourneyNotFoundException(int journeyId)
        : base($"Journey {journeyId} was not found.") {
        JourneyId = journeyId;
    }

    public int JourneyId {
        get;
    }
}
