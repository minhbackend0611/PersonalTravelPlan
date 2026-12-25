using System.Collections.ObjectModel;

namespace PersonalTravelPlan.Business.Validation;

public sealed class FieldValidationError {
    public FieldValidationError(
        string code,
        string messageKey,
        IReadOnlyDictionary<string, object>? parameters = null) {
        Code = code;
        MessageKey = messageKey;
        Params = parameters ?? ReadOnlyDictionary<string, object>.Empty;
    }

    public string Code {
        get;
    }

    public string MessageKey {
        get;
    }

    public IReadOnlyDictionary<string, object> Params {
        get;
    }
}
