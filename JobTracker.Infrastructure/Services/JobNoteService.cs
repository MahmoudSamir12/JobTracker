using AutoMapper;
using JobTracker.Application.DTOs.JobNote;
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
    public class JobNoteService : IJobNoteService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILogger<JobNoteService> _logger;

        public JobNoteService(IUnitOfWork uow, IMapper mapper, ILogger<JobNoteService> logger)
        {
            _uow = uow;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IReadOnlyList<JobNoteDto>> GetByJobAsync(
            int jobAdvertisementId, CancellationToken ct = default)
        {
            var notes = await _uow.JobNotes
                .FindAsync(n => n.JobAdvertisementId == jobAdvertisementId, ct);

            return _mapper.Map<IReadOnlyList<JobNoteDto>>(notes);
        }

        public async Task<JobNoteDto> CreateAsync(CreateJobNoteDto dto, CancellationToken ct = default)
        {
            var entity = _mapper.Map<JobNote>(dto);
            await _uow.JobNotes.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Note added to job {JobId}", dto.JobAdvertisementId);
            return _mapper.Map<JobNoteDto>(entity);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow.JobNotes.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(JobNote), id);

            await _uow.JobNotes.DeleteAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Note {Id} deleted", id);
        }
    }
}
