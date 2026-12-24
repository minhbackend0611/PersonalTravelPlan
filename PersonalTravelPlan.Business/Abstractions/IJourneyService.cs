using PersonalTravelPlan.Business.DTOs;

namespace PersonalTravelPlan.Business.Abstractions;

public interface IJourneyService {
    Task<int> GetJourneyCountAsync(
        CancellationToken cancellationToken);

    Task<PagedResult<JourneyListItemDto>> GetJourneysAsync(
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
        CancellationToken cancellationToken);

    Task DeleteJourneyAsync(
        int id,
        CancellationToken cancellationToken);

    Task BulkDeleteJourneysAsync(
        BulkDeleteJourneysRequest request,
        CancellationToken cancellationToken);
}
