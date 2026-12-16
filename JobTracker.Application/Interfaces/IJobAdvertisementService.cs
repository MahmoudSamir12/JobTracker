using JobTracker.Application.DTOs.JobAdvertisement;
using JobTracker.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Interfaces
{
    public interface IJobAdvertisementService
    {
        Task<IReadOnlyList<JobAdvertisementDto>> GetAllAsync(CancellationToken ct = default);
        Task<(IReadOnlyList<JobAdvertisementDto> Items, int TotalCount)> GetPagedAsync(
            int page, int pageSize, ApplicationStatus? status = null,
            CancellationToken ct = default);
        Task<IReadOnlyList<JobAdvertisementDto>> GetByStatusAsync(
            ApplicationStatus status, CancellationToken ct = default);
        Task<IReadOnlyList<JobAdvertisementDto>> GetByCompanyAsync(
            int companyId, CancellationToken ct = default);
        Task<JobAdvertisementDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<JobAdvertisementDto> CreateAsync(
            CreateJobAdvertisementDto dto, CancellationToken ct = default);
        Task UpdateAsync(UpdateJobAdvertisementDto dto, CancellationToken ct = default);
        Task UpdateStatusAsync(int id, ApplicationStatus status, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
