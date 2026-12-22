using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Data.Configurations {
    public sealed class JourneyConfiguration
        : IEntityTypeConfiguration<Journey> {
        private const int NAME_MAX_LENGTH = 200;
        private const int DESCRIPTION_MAX_LENGTH = 2000;
        private const int STATUS_MAX_LENGTH = 20;
        private const int AMOUNT_PRECISION = 18;
        private const int AMOUNT_SCALE = 2;

        public void Configure(EntityTypeBuilder<Journey> builder) {
            ConfigureTable(builder);
            ConfigureProperties(builder);
            ConfigureRelationships(builder);
        }

        private static void ConfigureTable(
            EntityTypeBuilder<Journey> builder) {
            builder.ToTable("Journeys", table => {
                table.HasCheckConstraint(
                    "CK_Journeys_Status",
                    "[Status] IN ('Planning', 'InProgress', 'Finished')");

                table.HasCheckConstraint(
                    "CK_Journeys_DateRange",
                    "[EndDate] IS NULL OR [EndDate] > [StartDate]");

                table.HasCheckConstraint(
                    "CK_Journeys_Duration",
                    "([DurationDays] IS NULL " +
                    "AND [DurationNights] IS NULL " +
                    "AND [EndDate] IS NULL) " +
                    "OR " +
                    "([DurationDays] IS NOT NULL " +
                    "AND [DurationNights] IS NOT NULL " +
                    "AND [DurationDays] > 0 " +
                    "AND [DurationNights] > 0 " +
                    "AND ABS([DurationDays] - [DurationNights]) <= 1)");

                table.HasCheckConstraint(
                    "CK_Journeys_DurationDateRange",
                    "[EndDate] IS NULL OR " +
                    "([DurationDays] <= " +
                    "DATEDIFF(day, [StartDate], [EndDate]) + 1 " +
                    "AND [DurationNights] <= " +
                    "DATEDIFF(day, [StartDate], [EndDate]) + 1)");
            });

            builder.HasKey(journey => journey.Id);

            builder.Property(journey => journey.Id)
                .UseIdentityColumn();
        }

        private static void ConfigureProperties(
            EntityTypeBuilder<Journey> builder) {
            builder.Property(journey => journey.Name)
                .HasMaxLength(NAME_MAX_LENGTH)
                .IsRequired();

            builder.Property(journey => journey.Description)
                .HasMaxLength(DESCRIPTION_MAX_LENGTH)
                .IsRequired();

            builder.Property(journey => journey.StartDate)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(journey => journey.EndDate)
                .HasColumnType("date")
                .IsRequired(false);

            builder.Property(journey => journey.Amount)
                .HasPrecision(AMOUNT_PRECISION, AMOUNT_SCALE)
                .IsRequired(false);

            builder.Property(journey => journey.DurationDays)
                .IsRequired(false);

            builder.Property(journey => journey.DurationNights)
                .IsRequired(false);

            builder.Property(journey => journey.Status)
                .HasConversion<string>()
                .HasMaxLength(STATUS_MAX_LENGTH)
                .IsUnicode(false)
                .HasDefaultValue(JourneyStatus.Planning)
                .IsRequired();

            builder.Property(journey => journey.CreatedAtUtc)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(journey => journey.UpdatedAtUtc)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(journey => journey.RowVersion)
                .IsRowVersion()
                .IsRequired();
        }

        private static void ConfigureRelationships(
            EntityTypeBuilder<Journey> builder) {
            builder.HasOne(journey => journey.Country)
                .WithMany(country => country.Journeys)
                .HasForeignKey(journey => journey.CountryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(journey => journey.Currency)
                .WithMany(currency => currency.Journeys)
                .HasForeignKey(journey => journey.CurrencyId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}