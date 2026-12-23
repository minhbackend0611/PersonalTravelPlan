using Xunit;

namespace PersonalTravelPlan.Api.Tests;

[AttributeUsage(AttributeTargets.Method)]
public sealed class SqlServerFactAttribute : FactAttribute {
    public SqlServerFactAttribute() {
        if (string.IsNullOrWhiteSpace(
            Environment.GetEnvironmentVariable(JourneyApiFixture.TEST_CONNECTION_VARIABLE))) {
            Skip = $"Set {JourneyApiFixture.TEST_CONNECTION_VARIABLE} to run SQL Server contract tests.";
        }
    }
}
