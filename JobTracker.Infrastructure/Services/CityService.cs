using AutoMapper;
using JobTracker.Application.DTOs.City;
using JobTracker.Application.Exceptions;
using JobTracker.Application.Interfaces;
using JobTracker.Domain.Entities;
using JobTracker.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Infrastructure.Services
{
    public class CityService : ICityService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILogger<CityService> _logger;

        public CityService(IUnitOfWork uow, IMapper mapper, ILogger<CityService> logger)
        {
            _uow = uow;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IReadOnlyList<CityDto>> GetAllAsync(CancellationToken ct = default)
        {
            var cities = await _uow.Cities.GetAllWithIncludesAsync(
                q => q.Include(c => c.Country), ct);
            return _mapper.Map<IReadOnlyList<CityDto>>(cities);
        }

        public async Task<(IReadOnlyList<CityDto> Items, int TotalCount)> GetPagedAsync(
                                                                        int page, int pageSize, CancellationToken ct = default)
        {
            var result = await _uow.Cities.GetPagedAsync(
                page, pageSize,
                q => q.Include(c => c.Country),
                ct);

            return (_mapper.Map<IReadOnlyList<CityDto>>(result.Items), result.TotalCount);
        }

        public async Task<IReadOnlyList<CityDto>> GetByCountryAsync(int countryId, CancellationToken ct = default)
        {
            var cities = await _uow.Cities.GetAllWithIncludesAsync(
                q => q.Include(c => c.Country)
                       .Where(c => c.CountryId == countryId), ct);
            return _mapper.Map<IReadOnlyList<CityDto>>(cities);
        }

        public async Task<CityDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var city = await _uow.Cities.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(City), id);

            return _mapper.Map<CityDto>(city);
        }

        public async Task<CityDto> CreateAsync(CreateCityDto dto, CancellationToken ct = default)
        {
            var entity = _mapper.Map<City>(dto);
            await _uow.Cities.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("City created: {Name}", entity.Name);
            return _mapper.Map<CityDto>(entity);
        }

        public async Task UpdateAsync(UpdateCityDto dto, CancellationToken ct = default)
        {
            var entity = await _uow.Cities.GetByIdAsync(dto.Id, ct)
                ?? throw new NotFoundException(nameof(City), dto.Id);

            _mapper.Map(dto, entity);
            await _uow.Cities.UpdateAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("City updated: {Name}", entity.Name);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow.Cities.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(City), id);

            await _uow.Cities.DeleteAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("City deleted: {Name}", entity.Name);
        }
    }
}
