using AutoMapper;
using JobTracker.Application.DTOs;
using JobTracker.Application.Interfaces;
using JobTracker.Domain.Entities;
using JobTracker.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Infrastructure.Services
{
    public class AreaService : IAreaService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public AreaService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<AreaDto>> GetByCityAsync(int cityId, CancellationToken ct = default)
        {
            var areas = await _uow.Areas.GetAllWithIncludesAsync(
                q => q.Include(a => a.City)
                      .Where(a => a.CityId == cityId)
                      .OrderBy(a => a.Name), ct);
            return _mapper.Map<IReadOnlyList<AreaDto>>(areas);
        }

        public async Task<AreaDto> CreateAsync(CreateAreaDto dto, CancellationToken ct = default)
        {
            var name = (dto.Name ?? string.Empty).Trim();
            if (name.Length == 0)
                throw new InvalidOperationException("Area name is required.");

            var lower = name.ToLower();
            var exists = await _uow.Areas.ExistsAsync(
                a => a.CityId == dto.CityId && a.Name.ToLower() == lower, ct);
            if (exists)
                throw new InvalidOperationException($"\"{name}\" already exists in this city.");

            var entity = new Area { Name = name, CityId = dto.CityId };
            await _uow.Areas.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);
            return _mapper.Map<AreaDto>(entity);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow.Areas.GetByIdAsync(id, ct);
            if (entity is null) return;
            await _uow.Areas.DeleteAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);
        }
    }
}