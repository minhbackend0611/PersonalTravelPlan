namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyVersionMismatchException : Exception {
    public JourneyVersionMismatchException(int journeyId, Exception? innerException = null)
        : base($"The version of journey {journeyId} no longer matches.", innerException) {
    }
}
