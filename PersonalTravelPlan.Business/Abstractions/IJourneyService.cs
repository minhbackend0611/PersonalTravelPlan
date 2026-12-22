using PersonalTravelPlan.Business.DTOs;

namespace PersonalTravelPlan.Business.Abstractions;

public interface IJourneyService {
    Task<int> GetJourneyCountAsync(
        CancellationToken cancellationToken);

    Task<JourneyListDto> GetJourneysAsync(
        JourneyListRequest request,
        CancellationToken cancellationToken);

    Task<JourneyDetailsDto> GetJourneyByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<JourneyDetailsDto> CreateJourneyAsync(
        CreateJourneyRequest request,
        CancellationToken cancellationToken);

    Task<JourneyDetailsDto> UpdateJourneyAsync(
        int id,
        UpdateJourneyRequest request,
        IReadOnlyCollection<string> expectedVersions,
        CancellationToken cancellationToken);
}
