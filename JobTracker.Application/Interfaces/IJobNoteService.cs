using JobTracker.Application.DTOs.JobNote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Interfaces
{
    public interface IJobNoteService
    {
        Task<IReadOnlyList<JobNoteDto>> GetByJobAsync(int jobAdvertisementId, CancellationToken ct = default);
        Task<JobNoteDto> CreateAsync(CreateJobNoteDto dto, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
