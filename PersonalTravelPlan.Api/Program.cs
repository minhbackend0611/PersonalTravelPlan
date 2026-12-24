using PersonalTravelPlan.Api.Extensions;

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
                    return Results.Problem(statusCode: statusCode).ExecuteAsync(httpContext);
                }

                return Task.CompletedTask;
            });
            app.MapControllers();

            app.Run();
        }
    }
}
