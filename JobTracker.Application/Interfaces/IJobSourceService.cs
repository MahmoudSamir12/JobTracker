using JobTracker.Application.DTOs.JobSource;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Interfaces
{
    public interface IJobSourceService
    {
        Task<IReadOnlyList<JobSourceDto>> GetAllAsync(CancellationToken ct = default);
        Task<(IReadOnlyList<JobSourceDto> Items, int TotalCount)> GetPagedAsync(
            int page, int pageSize, CancellationToken ct = default);
        Task<JobSourceDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<JobSourceDto> CreateAsync(CreateJobSourceDto dto, CancellationToken ct = default);
        Task UpdateAsync(UpdateJobSourceDto dto, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
