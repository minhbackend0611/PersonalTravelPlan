using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonalTravelPlan.Data.Entities;

namespace PersonalTravelPlan.Data.Configurations {
    public sealed class JourneyPlaceConfiguration
        : IEntityTypeConfiguration<JourneyPlace> {
        public void Configure(EntityTypeBuilder<JourneyPlace> builder) {
            builder.ToTable("JourneyPlaces");

            builder.HasKey(journeyPlace => new {
                journeyPlace.JourneyId,
                journeyPlace.PlaceId
            });

            builder.HasOne(journeyPlace => journeyPlace.Journey)
                .WithMany(journey => journey.JourneyPlaces)
                .HasForeignKey(journeyPlace => journeyPlace.JourneyId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(journeyPlace => journeyPlace.Place)
                .WithMany(place => place.JourneyPlaces)
                .HasForeignKey(journeyPlace => journeyPlace.PlaceId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}