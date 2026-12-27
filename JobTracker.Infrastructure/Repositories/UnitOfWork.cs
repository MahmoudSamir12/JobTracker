using JobTracker.Domain.Entities;
using JobTracker.Domain.Interfaces;
using JobTracker.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Countries = new Repository<Country>(context);
            Cities = new Repository<City>(context);
            Areas = new Repository<Area>(context);
            Companies = new Repository<Company>(context);
            JobSources = new Repository<JobSource>(context);
            JobAdvertisements = new Repository<JobAdvertisement>(context);
            JobNotes = new Repository<JobNote>(context);
            InterviewQuestions = new Repository<InterviewQuestion>(context);
            UserProfiles = new Repository<UserProfile>(context);
        }


        public IRepository<Country> Countries { get; }
        public IRepository<City> Cities { get; }
        public IRepository<Area> Areas { get; }
        public IRepository<Company> Companies { get; }
        public IRepository<JobSource> JobSources { get; }
        public IRepository<JobAdvertisement> JobAdvertisements { get; }
        public IRepository<JobNote> JobNotes { get; }
        public IRepository<InterviewQuestion> InterviewQuestions { get; }
        public IRepository<UserProfile> UserProfiles { get; }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => _context.SaveChangesAsync(ct);

        public void Dispose() => _context.Dispose();
    }
}