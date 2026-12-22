using System.Collections.ObjectModel;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class JourneyListQueryException : Exception {
    public JourneyListQueryException(IReadOnlyDictionary<string, string> errors)
        : base("Journey list query is invalid.") {
        Errors = new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(errors));
    }

    public IReadOnlyDictionary<string, string> Errors {
        get;
    }
}
