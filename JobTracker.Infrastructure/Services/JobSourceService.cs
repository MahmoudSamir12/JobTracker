using AutoMapper;
using JobTracker.Application.DTOs.JobSource;
using JobTracker.Application.Exceptions;
using JobTracker.Application.Interfaces;
using JobTracker.Domain.Entities;
using JobTracker.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Infrastructure.Services
{
    public class JobSourceService : IJobSourceService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILogger<JobSourceService> _logger;

        public JobSourceService(IUnitOfWork uow, IMapper mapper, ILogger<JobSourceService> logger)
        {
            _uow = uow;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IReadOnlyList<JobSourceDto>> GetAllAsync(CancellationToken ct = default)
        {
            var sources = await _uow.JobSources.GetAllAsync(ct);
            return _mapper.Map<IReadOnlyList<JobSourceDto>>(sources);
        }

        public async Task<(IReadOnlyList<JobSourceDto> Items, int TotalCount)> GetPagedAsync(
                                                            int page, int pageSize, CancellationToken ct = default)
        {
            var result = await _uow.JobSources.GetPagedAsync(
                page, pageSize,
                null,
                ct);

            return (_mapper.Map<IReadOnlyList<JobSourceDto>>(result.Items), result.TotalCount);
        }

        public async Task<JobSourceDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow.JobSources.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(JobSource), id);

            return _mapper.Map<JobSourceDto>(entity);
        }

        public async Task<JobSourceDto> CreateAsync(CreateJobSourceDto dto, CancellationToken ct = default)
        {
            var entity = _mapper.Map<JobSource>(dto);
            await _uow.JobSources.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("JobSource created: {Name}", entity.Name);
            return _mapper.Map<JobSourceDto>(entity);
        }

        public async Task UpdateAsync(UpdateJobSourceDto dto, CancellationToken ct = default)
        {
            var entity = await _uow.JobSources.GetByIdAsync(dto.Id, ct)
                ?? throw new NotFoundException(nameof(JobSource), dto.Id);

            _mapper.Map(dto, entity);
            await _uow.JobSources.UpdateAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("JobSource updated: {Name}", entity.Name);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow.JobSources.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(JobSource), id);

            await _uow.JobSources.DeleteAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("JobSource deleted: {Name}", entity.Name);
        }
    }
}
