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
    public class JobAdvertisementConfiguration : IEntityTypeConfiguration<JobAdvertisement>
    {
        public void Configure(EntityTypeBuilder<JobAdvertisement> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.SalaryRange)
                .HasMaxLength(100);

            // Store enum as string in the database — readable in SQL Server
            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            // Sources are deleted when the job ad is deleted (cascade)
            builder.HasMany(x => x.Sources)
                .WithOne(x => x.JobAdvertisement)
                .HasForeignKey(x => x.JobAdvertisementId)
                .OnDelete(DeleteBehavior.Cascade);

            // Notes are deleted when the job ad is deleted (cascade)
            builder.HasMany(x => x.Notes)
                .WithOne(x => x.JobAdvertisement)
                .HasForeignKey(x => x.JobAdvertisementId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
