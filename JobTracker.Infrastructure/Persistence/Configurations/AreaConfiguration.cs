using JobTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobTracker.Infrastructure.Persistence.Configurations
{
    public class AreaConfiguration : IEntityTypeConfiguration<Area>
    {
        public void Configure(EntityTypeBuilder<Area> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            // The same area name can exist in different cities, but not twice in one city
            builder.HasIndex(x => new { x.CityId, x.Name })
                .IsUnique();

            // A city with areas cannot be deleted until its areas are deleted
            builder.HasOne(x => x.City)
                .WithMany(x => x.Areas)
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            // Deleting an area keeps its companies and clears their area
            builder.HasMany(x => x.Companies)
                .WithOne(x => x.Area)
                .HasForeignKey(x => x.AreaId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}