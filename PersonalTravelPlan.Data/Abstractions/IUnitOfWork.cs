namespace PersonalTravelPlan.Data.Abstractions {
    public interface IUnitOfWork {
        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}