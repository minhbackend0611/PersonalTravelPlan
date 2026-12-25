using System.Collections.ObjectModel;
using System.Net;

namespace PersonalTravelPlan.Business.Exceptions;

public abstract class BusinessException : Exception {
    protected BusinessException(
        HttpStatusCode statusCode,
        string title,
        string message,
        string? detail = null,
        IReadOnlyDictionary<string, string>? errors = null,
        Exception? innerException = null)
        : base(message, innerException) {
        StatusCode = statusCode;
        Title = title;
        Detail = detail;
        Errors = errors is null
            ? ReadOnlyDictionary<string, string>.Empty
            : new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(errors));
    }

    public HttpStatusCode StatusCode {
        get;
    }

    public string Title {
        get;
    }

    public string? Detail {
        get;
    }

    public IReadOnlyDictionary<string, string> Errors {
        get;
    }
}
