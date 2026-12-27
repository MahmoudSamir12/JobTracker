using JobTracker.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Country> Countries { get; }
        IRepository<City> Cities { get; }
        IRepository<Area> Areas { get; }
        IRepository<Company> Companies { get; }
        IRepository<JobSource> JobSources { get; }
        IRepository<JobAdvertisement> JobAdvertisements { get; }
        IRepository<JobNote> JobNotes { get; }
        IRepository<InterviewQuestion> InterviewQuestions { get; }

        IRepository<UserProfile> UserProfiles { get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
