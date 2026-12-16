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
    public class JobSourceConfiguration : IEntityTypeConfiguration<JobSource>
    {
        public void Configure(EntityTypeBuilder<JobSource> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.BaseUrl)
                .HasMaxLength(300);

            builder.HasIndex(x => x.Name)
                .IsUnique();
        }
    }
}
