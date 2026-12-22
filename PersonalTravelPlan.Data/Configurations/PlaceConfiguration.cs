using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonalTravelPlan.Data.Entities;

namespace PersonalTravelPlan.Data.Configurations {
    public sealed class PlaceConfiguration
        : IEntityTypeConfiguration<Place> {
        private const int NAME_MAX_LENGTH = 150;

        public void Configure(EntityTypeBuilder<Place> builder) {
            builder.ToTable("Places");

            builder.HasKey(place => place.Id);

            builder.Property(place => place.Id)
                .UseIdentityColumn();

            builder.Property(place => place.Name)
                .HasMaxLength(NAME_MAX_LENGTH)
                .IsRequired();

            builder.HasOne(place => place.Country)
                .WithMany(country => country.Places)
                .HasForeignKey(place => place.CountryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}

