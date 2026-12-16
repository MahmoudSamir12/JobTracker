using JobTracker.Application.DTOs.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Interfaces
{
    public interface ICompanyService
    {
        Task<IReadOnlyList<CompanyDto>> GetAllAsync(CancellationToken ct = default);
        Task<(IReadOnlyList<CompanyDto> Items, int TotalCount)> GetPagedAsync(
                int page, int pageSize, string search = "",
                CancellationToken ct = default);
        Task<CompanyDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<CompanyDto> CreateAsync(CreateCompanyDto dto, CancellationToken ct = default);
        Task UpdateAsync(UpdateCompanyDto dto, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
