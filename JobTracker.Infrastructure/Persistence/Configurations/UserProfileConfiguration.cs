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
    public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.UserId).IsRequired().HasMaxLength(450);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(256);
            builder.Property(x => x.FullName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Phone).HasMaxLength(50);
            builder.Property(x => x.JobTitle).HasMaxLength(200);
            builder.Property(x => x.LinkedInUrl).HasMaxLength(300);
            builder.Property(x => x.GitHubUrl).HasMaxLength(300);
            builder.Property(x => x.Bio).HasMaxLength(1000);
            builder.Property(x => x.YearsOfExp).HasMaxLength(20);
            builder.Property(x => x.Skills).HasMaxLength(2000);
        }
    }
}
