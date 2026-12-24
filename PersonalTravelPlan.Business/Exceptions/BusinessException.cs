using System.Collections.ObjectModel;
using System.Net;

namespace PersonalTravelPlan.Business.Exceptions;

public abstract class BusinessException : Exception {
    protected BusinessException(
        HttpStatusCode statusCode,
        string titleKey,
        string message,
        string? detailKey = null,
        IReadOnlyDictionary<string, string>? errors = null,
        Exception? innerException = null)
        : base(message, innerException) {
        StatusCode = statusCode;
        TitleKey = titleKey;
        DetailKey = detailKey;
        Errors = errors is null
            ? ReadOnlyDictionary<string, string>.Empty
            : new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(errors));
    }

    public HttpStatusCode StatusCode {
        get;
    }

    public string TitleKey {
        get;
    }

    public string? DetailKey {
        get;
    }

    public IReadOnlyDictionary<string, string> Errors {
        get;
    }
}
