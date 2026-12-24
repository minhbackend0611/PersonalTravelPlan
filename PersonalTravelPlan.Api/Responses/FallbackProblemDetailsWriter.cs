using System.Diagnostics;
using Microsoft.Extensions.Options;

namespace PersonalTravelPlan.Api.Responses;

internal sealed class FallbackProblemDetailsWriter : IProblemDetailsWriter {
    private readonly ProblemDetailsOptions m_options;

    public FallbackProblemDetailsWriter(IOptions<ProblemDetailsOptions> options) {
        m_options = options.Value;
    }

    public bool CanWrite(ProblemDetailsContext context) {
        return true;
    }

    public ValueTask WriteAsync(ProblemDetailsContext context) {
        var httpContext = context.HttpContext;
        var problem = context.ProblemDetails;
        problem.Extensions.TryAdd("traceId", Activity.Current?.Id ?? httpContext.TraceIdentifier);
        m_options.CustomizeProblemDetails?.Invoke(context);

        return new ValueTask(httpContext.Response.WriteAsJsonAsync(
            problem,
            problem.GetType(),
            options: null,
            contentType: "application/problem+json",
            cancellationToken: httpContext.RequestAborted));
    }
}
