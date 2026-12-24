using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using PersonalTravelPlan.Api;
using PersonalTravelPlan.Data;
using PersonalTravelPlan.Data.Abstractions;

namespace PersonalTravelPlan.Tests;

internal sealed class JourneyApiFactory : WebApplicationFactory<Program> {
    public IJourneyRepository Journeys {
        get;
    } = Substitute.For<IJourneyRepository>();

    public IReferenceDataRepository ReferenceData {
        get;
    } = Substitute.For<IReferenceDataRepository>();

    public IUnitOfWork UnitOfWork {
        get;
    } = Substitute.For<IUnitOfWork>();

    protected override void ConfigureWebHost(IWebHostBuilder builder) {
        builder.UseSetting(
            "ConnectionStrings:PersonalTravelPlan",
            "Server=unused;Database=JourneyApiTests;Integrated Security=True");
        builder.ConfigureTestServices(services => {
            services.RemoveAll<AppDbContext>();
            services.RemoveAll<IJourneyRepository>();
            services.RemoveAll<IReferenceDataRepository>();
            services.RemoveAll<IUnitOfWork>();
            services.AddSingleton(Journeys);
            services.AddSingleton(ReferenceData);
            services.AddSingleton(UnitOfWork);
        });
    }
}
