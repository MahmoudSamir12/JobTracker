using JobTracker.Application.DTOs.Country;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Interfaces
{
    public interface ICountryService
    {
        Task<IReadOnlyList<CountryDto>> GetAllAsync(CancellationToken ct = default);
        Task<(IReadOnlyList<CountryDto> Items, int TotalCount)> GetPagedAsync(
            int page, int pageSize, CancellationToken ct = default);
        Task<CountryDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<CountryDto> CreateAsync(CreateCountryDto dto, CancellationToken ct = default);
        Task UpdateAsync(UpdateCountryDto dto, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
