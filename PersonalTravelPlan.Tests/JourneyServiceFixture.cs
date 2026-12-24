using AutoMapper;
using NSubstitute;
using NUnit.Framework;
using PersonalTravelPlan.Business.Services;
using PersonalTravelPlan.Business.Validation;
using PersonalTravelPlan.Data.Abstractions;

[assembly: FixtureLifeCycle(LifeCycle.InstancePerTestCase)]

namespace PersonalTravelPlan.Tests;

internal sealed class JourneyServiceFixture {
    public IJourneyRepository Journeys {
        get;
    } = Substitute.For<IJourneyRepository>();

    public IReferenceDataRepository ReferenceData {
        get;
    } = Substitute.For<IReferenceDataRepository>();

    public IUnitOfWork UnitOfWork {
        get;
    } = Substitute.For<IUnitOfWork>();

    public IMapper Mapper {
        get;
    } = Substitute.For<IMapper>();

    public JourneyService Service {
        get;
    }

    public JourneyServiceFixture() {
        Service = new JourneyService(
            Journeys,
            new JourneyWriteValidator(ReferenceData),
            UnitOfWork,
            Mapper);
    }
}
