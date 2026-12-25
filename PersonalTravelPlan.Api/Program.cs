using PersonalTravelPlan.Api.Extensions;
using PersonalTravelPlan.Business.Exceptions;

namespace PersonalTravelPlan.Api {
    public class Program {
        public static void Main(string[] args) {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddPersonalTravelPlanServices(builder.Configuration);
            builder.Services.AddPersonalTravelPlanLocalization();
            builder.Services.AddPersonalTravelPlanControllers();
            builder.Services.AddPersonalTravelPlanErrorHandling();

            var app = builder.Build();

            app.UseRequestLocalization();
            app.UseExceptionHandler();
            app.UseStatusCodePages(context => {
                var httpContext = context.HttpContext;
                int statusCode = httpContext.Response.StatusCode;
                if (statusCode is StatusCodes.Status404NotFound or StatusCodes.Status405MethodNotAllowed) {
                    string type = statusCode == StatusCodes.Status404NotFound
                        ? ProblemTypes.ROUTE_NOT_FOUND
                        : ProblemTypes.METHOD_NOT_ALLOWED;
                    return Results.Problem(statusCode: statusCode, type: type).ExecuteAsync(httpContext);
                }

                return Task.CompletedTask;
            });
            app.MapControllers();

            app.Run();
        }
    }
}
