using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonalTravelPlan.Data.Entities;

namespace PersonalTravelPlan.Data.Configurations {
    public sealed class CountryConfiguration
        : IEntityTypeConfiguration<Country> {
        private const int CODE_LENGTH = 2;
        private const int NAME_MAX_LENGTH = 100;

        public void Configure(EntityTypeBuilder<Country> builder) {
            builder.ToTable("Countries");

            builder.HasKey(country => country.Id);

            builder.Property(country => country.Id)
                .UseIdentityColumn();

            builder.Property(country => country.Code)
                .HasMaxLength(CODE_LENGTH)
                .IsUnicode(false)
                .IsFixedLength()
                .IsRequired();

            builder.Property(country => country.Name)
                .HasMaxLength(NAME_MAX_LENGTH)
                .IsRequired();

            builder.HasIndex(country => country.Code)
                .IsUnique();
        }
    }
}