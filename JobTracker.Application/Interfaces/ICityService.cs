using JobTracker.Application.DTOs.City;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Interfaces
{
    public interface ICityService
    {
        Task<IReadOnlyList<CityDto>> GetAllAsync(CancellationToken ct = default);
        Task<(IReadOnlyList<CityDto> Items, int TotalCount)> GetPagedAsync(
            int page, int pageSize, CancellationToken ct = default);
        Task<IReadOnlyList<CityDto>> GetByCountryAsync(int countryId, CancellationToken ct = default);
        Task<CityDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<CityDto> CreateAsync(CreateCityDto dto, CancellationToken ct = default);
        Task UpdateAsync(UpdateCityDto dto, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
