using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PersonalTravelPlan.Data;
using Xunit;

namespace PersonalTravelPlan.Api.Tests;

public sealed class JourneyApiFixture : WebApplicationFactory<Program>, IAsyncLifetime {
    internal const string TEST_CONNECTION_VARIABLE = "PTP_TEST_SQL_SERVER";

    private readonly string? m_connectionString;

    public JourneyApiFixture() {
        string? server = Environment.GetEnvironmentVariable(TEST_CONNECTION_VARIABLE);
        if (!string.IsNullOrWhiteSpace(server)) {
            var builder = new SqlConnectionStringBuilder(server) {
                InitialCatalog = $"PersonalTravelPlan_ContractTests_{Guid.NewGuid():N}"
            };
            builder.Remove("AttachDbFilename");
            m_connectionString = builder.ConnectionString;
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder) {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:PersonalTravelPlan", m_connectionString
            ?? throw new InvalidOperationException($"Set {TEST_CONNECTION_VARIABLE} before starting the test API."));
    }

    async Task IAsyncLifetime.InitializeAsync() {
        if (m_connectionString is not null) {
            await using var context = CreateContext(m_connectionString);
            await context.Database.MigrateAsync();

            using var scope = Services.CreateScope();
            var apiContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var expected = new SqlConnectionStringBuilder(m_connectionString);
            var actual = new SqlConnectionStringBuilder(apiContext.Database.GetConnectionString());
            Assert.Equal(expected.InitialCatalog, actual.InitialCatalog);
            Assert.Equal(expected.DataSource, actual.DataSource);
        }
    }

    async Task IAsyncLifetime.DisposeAsync() {
        try {
            await DisposeAsync();
        } finally {
            if (m_connectionString is not null) {
                await using var context = CreateContext(m_connectionString);
                await context.Database.EnsureDeletedAsync();
            }
        }
    }

    private static AppDbContext CreateContext(string connectionString) {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new AppDbContext(options);
    }
}
