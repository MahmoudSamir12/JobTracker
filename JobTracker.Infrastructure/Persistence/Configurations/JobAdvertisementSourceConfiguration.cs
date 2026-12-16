using JobTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Infrastructure.Persistence.Configurations
{
    public class JobAdvertisementSourceConfiguration : IEntityTypeConfiguration<JobAdvertisementSource>
    {
        public void Configure(EntityTypeBuilder<JobAdvertisementSource> builder)
        {
            // Composite primary key — no Id column needed
            builder.HasKey(x => new { x.JobAdvertisementId, x.JobSourceId });

            builder.Property(x => x.Url)
                .IsRequired()
                .HasMaxLength(1000);

            builder.HasOne(x => x.JobSource)
                .WithMany(x => x.JobAdvertisementSources)
                .HasForeignKey(x => x.JobSourceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
