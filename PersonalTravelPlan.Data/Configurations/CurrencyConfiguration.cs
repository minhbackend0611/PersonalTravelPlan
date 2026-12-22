using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonalTravelPlan.Data.Entities;

namespace PersonalTravelPlan.Data.Configurations {
    public sealed class CurrencyConfiguration
        : IEntityTypeConfiguration<Currency> {
        private const int CODE_LENGTH = 3;
        private const int NAME_MAX_LENGTH = 100;

        public void Configure(EntityTypeBuilder<Currency> builder) {
            builder.ToTable("Currencies");

            builder.HasKey(currency => currency.Id);

            builder.Property(currency => currency.Id)
                .UseIdentityColumn();

            builder.Property(currency => currency.Code)
                .HasMaxLength(CODE_LENGTH)
                .IsUnicode(false)
                .IsFixedLength()
                .IsRequired();

            builder.Property(currency => currency.Name)
                .HasMaxLength(NAME_MAX_LENGTH)
                .IsRequired();

            builder.HasIndex(currency => currency.Code)
                .IsUnique();
        }
    }
}