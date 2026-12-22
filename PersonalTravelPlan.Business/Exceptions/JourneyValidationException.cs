using System.Collections.ObjectModel;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyValidationException : Exception {
    public JourneyValidationException(IReadOnlyDictionary<string, string> errors)
        : base("Journey validation failed.") {
        Errors = new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(errors));
    }

    public IReadOnlyDictionary<string, string> Errors {
        get;
    }
}
