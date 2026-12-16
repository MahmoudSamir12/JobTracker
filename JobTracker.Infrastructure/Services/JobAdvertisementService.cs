using AutoMapper;
using JobTracker.Application.DTOs.JobAdvertisement;
using JobTracker.Application.Exceptions;
using JobTracker.Application.Interfaces;
using JobTracker.Domain.Entities;
using JobTracker.Domain.Enums;
using JobTracker.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Infrastructure.Services
{
    public class JobAdvertisementService : IJobAdvertisementService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILogger<JobAdvertisementService> _logger;

        public JobAdvertisementService(
            IUnitOfWork uow,
            IMapper mapper,
            ILogger<JobAdvertisementService> logger)
        {
            _uow = uow;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IReadOnlyList<JobAdvertisementDto>> GetAllAsync(CancellationToken ct = default)
        {
            var jobs = await _uow.JobAdvertisements.GetAllWithIncludesAsync(
                q => q.Include(j => j.Company)
                       .Include(j => j.City).ThenInclude(c => c.Country)
                       .Include(j => j.Sources).ThenInclude(s => s.JobSource)
                       .Include(j => j.Notes), ct);
            return _mapper.Map<IReadOnlyList<JobAdvertisementDto>>(jobs);
        }

        public async Task<(IReadOnlyList<JobAdvertisementDto> Items, int TotalCount)> GetPagedAsync(
            int page, int pageSize, ApplicationStatus? status = null, CancellationToken ct = default)
        {
            // Declare query as IQueryable<T> so .Where() can be assigned back without type mismatch
            Func<IQueryable<JobAdvertisement>, IQueryable<JobAdvertisement>> include = q =>
            {
                IQueryable<JobAdvertisement> query = q
                    .Include(j => j.Company)
                    .Include(j => j.City).ThenInclude(c => c.Country)
                    .Include(j => j.Sources).ThenInclude(s => s.JobSource)
                    .Include(j => j.Notes);

                if (status.HasValue)
                    query = query.Where(j => j.Status == status.Value);

                return query;
            };

            // Store the tuple result first, then deconstruct — fixes CS8130
            var result = await _uow.JobAdvertisements.GetPagedAsync(page, pageSize, include, ct);

            return (_mapper.Map<IReadOnlyList<JobAdvertisementDto>>(result.Items), result.TotalCount);
        }

        public async Task<IReadOnlyList<JobAdvertisementDto>> GetByStatusAsync(
            ApplicationStatus status, CancellationToken ct = default)
        {
            var jobs = await _uow.JobAdvertisements.GetAllWithIncludesAsync(
                q => q.Include(j => j.Company)
                       .Include(j => j.City).ThenInclude(c => c.Country)
                       .Include(j => j.Sources).ThenInclude(s => s.JobSource)
                       .Include(j => j.Notes)
                       .Where(j => j.Status == status), ct);
            return _mapper.Map<IReadOnlyList<JobAdvertisementDto>>(jobs);
        }

        public async Task<IReadOnlyList<JobAdvertisementDto>> GetByCompanyAsync(
            int companyId, CancellationToken ct = default)
        {
            var jobs = await _uow.JobAdvertisements.GetAllWithIncludesAsync(
                q => q.Include(j => j.Company)
                       .Include(j => j.City).ThenInclude(c => c.Country)
                       .Include(j => j.Sources).ThenInclude(s => s.JobSource)
                       .Include(j => j.Notes)
                       .Where(j => j.CompanyId == companyId), ct);
            return _mapper.Map<IReadOnlyList<JobAdvertisementDto>>(jobs);
        }

        public async Task<JobAdvertisementDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow.JobAdvertisements.GetByIdWithIncludesAsync(
                id,
                q => q.Include(j => j.Company)
                       .Include(j => j.City).ThenInclude(c => c.Country)
                       .Include(j => j.Sources).ThenInclude(s => s.JobSource)
                       .Include(j => j.Notes),
                ct)
                ?? throw new NotFoundException(nameof(JobAdvertisement), id);

            return _mapper.Map<JobAdvertisementDto>(entity);
        }

        public async Task<JobAdvertisementDto> CreateAsync(
            CreateJobAdvertisementDto dto, CancellationToken ct = default)
        {
            var entity = _mapper.Map<JobAdvertisement>(dto);
            await _uow.JobAdvertisements.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Job advertisement created: {Title}", entity.Title);
            return _mapper.Map<JobAdvertisementDto>(entity);
        }

        public async Task UpdateAsync(UpdateJobAdvertisementDto dto, CancellationToken ct = default)
        {
            // Load with tracking so EF Core can manage the Sources collection
            var entity = await _uow.JobAdvertisements.GetByIdWithIncludesAsync(
                dto.Id,
                q => q.Include(j => j.Sources),
                ct)
                ?? throw new NotFoundException(nameof(JobAdvertisement), dto.Id);

            // Update scalar fields
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.SalaryRange = dto.SalaryRange;
            entity.Status = dto.Status;
            entity.IsRemote = dto.IsRemote;
            entity.PostedDate = dto.PostedDate;
            entity.AppliedDate = dto.AppliedDate;
            entity.CompanyId = dto.CompanyId;
            entity.CityId = dto.CityId;

            // Remove sources that were deleted by the user
            var incomingSourceIds = dto.Sources
                .Select(s => s.JobSourceId)
                .ToHashSet();

            var sourcesToRemove = entity.Sources
                .Where(s => !incomingSourceIds.Contains(s.JobSourceId))
                .ToList();

            foreach (var s in sourcesToRemove)
                entity.Sources.Remove(s);

            // Add or update sources
            foreach (var incoming in dto.Sources)
            {
                var existing = entity.Sources
                    .FirstOrDefault(s => s.JobSourceId == incoming.JobSourceId);

                if (existing is not null)
                {
                    // Update URL if changed
                    existing.Url = incoming.Url;
                }
                else
                {
                    // Add new source
                    entity.Sources.Add(new JobAdvertisementSource
                    {
                        JobAdvertisementId = entity.Id,
                        JobSourceId = incoming.JobSourceId,
                        Url = incoming.Url
                    });
                }
            }

            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Job advertisement updated: {Title}", entity.Title);
        }

        public async Task UpdateStatusAsync(
            int id, ApplicationStatus status, CancellationToken ct = default)
        {
            var entity = await _uow.JobAdvertisements.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(JobAdvertisement), id);

            entity.Status = status;

            // Automatically stamp the applied date when status moves to Applied
            if (status == ApplicationStatus.Applied && entity.AppliedDate is null)
                entity.AppliedDate = DateTime.UtcNow;

            await _uow.JobAdvertisements.UpdateAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Job {Id} status changed to {Status}", id, status);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow.JobAdvertisements.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(JobAdvertisement), id);

            await _uow.JobAdvertisements.DeleteAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Job advertisement deleted: {Title}", entity.Title);
        }
    }
}
