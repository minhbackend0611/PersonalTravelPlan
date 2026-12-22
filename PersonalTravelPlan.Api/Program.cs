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
            app.MapControllers();

            app.Run();
        }
    }
}
