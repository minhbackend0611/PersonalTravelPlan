using Microsoft.EntityFrameworkCore;
using PersonalTravelPlan.Data.Abstractions;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Seeding;

namespace PersonalTravelPlan.Data {
    public sealed class AppDbContext : DbContext, IUnitOfWork {
        public AppDbContext(
            DbContextOptions<AppDbContext> options) : base(options) {
        }

        public DbSet<Country> Countries => Set<Country>();

        public DbSet<Place> Places => Set<Place>();

        public DbSet<Currency> Currencies => Set<Currency>();

        public DbSet<Journey> Journeys => Set<Journey>();

        public DbSet<JourneyPlace> JourneyPlaces => Set<JourneyPlace>();

        public DbSet<JourneyImage> JourneyImages => Set<JourneyImage>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly);

            ReferenceDataSeeder.Apply(modelBuilder);
        }
    }
}