using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonalTravelPlan.Data.Entities;

namespace PersonalTravelPlan.Data.Configurations {
    public sealed class JourneyImageConfiguration
        : IEntityTypeConfiguration<JourneyImage> {
        private const int STORAGE_KEY_MAX_LENGTH = 300;
        private const int FILE_NAME_MAX_LENGTH = 255;
        private const int CONTENT_TYPE_MAX_LENGTH = 100;

        public void Configure(EntityTypeBuilder<JourneyImage> builder) {
            builder.ToTable("JourneyImages", table => {
                table.HasCheckConstraint(
                    "CK_JourneyImages_FileSize",
                    "[FileSize] > 0");

                table.HasCheckConstraint(
                    "CK_JourneyImages_DisplayOrder",
                    "[DisplayOrder] >= 0");
            });

            builder.HasKey(image => image.Id);

            builder.Property(image => image.Id)
                .UseIdentityColumn();

            builder.Property(image => image.StorageKey)
                .HasMaxLength(STORAGE_KEY_MAX_LENGTH)
                .IsRequired();

            builder.Property(image => image.OriginalFileName)
                .HasMaxLength(FILE_NAME_MAX_LENGTH)
                .IsRequired();

            builder.Property(image => image.ContentType)
                .HasMaxLength(CONTENT_TYPE_MAX_LENGTH)
                .IsRequired();

            builder.Property(image => image.FileSize)
                .IsRequired();

            builder.Property(image => image.DisplayOrder)
                .IsRequired();

            builder.Property(image => image.CreatedAtUtc)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.HasOne(image => image.Journey)
                .WithMany(journey => journey.Images)
                .HasForeignKey(image => image.JourneyId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}