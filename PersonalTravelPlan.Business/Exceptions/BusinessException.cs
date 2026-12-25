using System.Collections.ObjectModel;
using System.Net;
using PersonalTravelPlan.Business.Validation;

namespace PersonalTravelPlan.Business.Exceptions;

public abstract class BusinessException : Exception {
    protected BusinessException(
        HttpStatusCode statusCode,
        string problemType,
        string titleKey,
        string message,
        string? detailKey = null,
        IReadOnlyDictionary<string, FieldValidationError>? errors = null,
        Exception? innerException = null)
        : base(message, innerException) {
        StatusCode = statusCode;
        ProblemType = problemType;
        TitleKey = titleKey;
        DetailKey = detailKey;
        Errors = errors is null
            ? ReadOnlyDictionary<string, FieldValidationError>.Empty
            : new ReadOnlyDictionary<string, FieldValidationError>(
                new Dictionary<string, FieldValidationError>(errors));
    }

    public HttpStatusCode StatusCode {
        get;
    }

    public string ProblemType {
        get;
    }

    public string TitleKey {
        get;
    }

    public string? DetailKey {
        get;
    }

    public IReadOnlyDictionary<string, FieldValidationError> Errors {
        get;
    }
}
