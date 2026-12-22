using PersonalTravelPlan.Data.Entities;

using PersonalTravelPlan.Data.Queries;

namespace PersonalTravelPlan.Data.Abstractions {
    public interface IJourneyRepository {
        Task<int> CountAsync(CancellationToken cancellationToken);

        Task<(IReadOnlyList<JourneyListRow> Items, int TotalCount)> GetPageAsync(
            JourneyListCriteria criteria,
            CancellationToken cancellationToken);

        Task<Journey?> GetByIdForReadAsync(
            int id,
            CancellationToken cancellationToken);

        Task<Journey?> GetByIdForUpdateAsync(
            int id,
            CancellationToken cancellationToken);

        void Add(Journey journey);

        void MarkUpdatedAtModified(Journey journey);
    }
}
