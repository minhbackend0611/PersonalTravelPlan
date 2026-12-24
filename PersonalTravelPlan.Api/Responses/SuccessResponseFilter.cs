using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PersonalTravelPlan.Business.DTOs;

namespace PersonalTravelPlan.Api.Responses;

internal sealed class SuccessResponseFilter : IAsyncResultFilter {
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next) {
        if (context.Result is ObjectResult { Value: not null and not ProblemDetails } result) {
            int status = result.StatusCode ?? context.HttpContext.Response.StatusCode;
            if (status is >= StatusCodes.Status200OK and < StatusCodes.Status300MultipleChoices
                and not StatusCodes.Status204NoContent and not StatusCodes.Status205ResetContent) {
                result.Value = Wrap(result.Value);
                result.DeclaredType = result.Value.GetType();
            }
        }

        await next();
    }

    private static object Wrap(object value) {
        if (value is JourneyListDto journeys) {
            var pagination = new PaginationMetadata(journeys.Page, journeys.PageSize, journeys.TotalCount, journeys.TotalPages);
            return new ApiResponse<IReadOnlyList<JourneyListItemDto>>(journeys.Items, new ApiResponseMetadata(pagination));
        }

        return new ApiResponse<object>(value);
    }
}
