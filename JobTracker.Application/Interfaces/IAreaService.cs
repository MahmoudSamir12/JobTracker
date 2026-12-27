using JobTracker.Application.DTOs;

namespace JobTracker.Application.Interfaces
{
    public interface IAreaService
    {
        Task<IReadOnlyList<AreaDto>> GetByCityAsync(int cityId, CancellationToken ct = default);
        Task<AreaDto> CreateAsync(CreateAreaDto dto, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}