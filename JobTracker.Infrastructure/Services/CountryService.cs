using AutoMapper;
using JobTracker.Application.DTOs.Country;
using JobTracker.Application.Exceptions;
using JobTracker.Application.Interfaces;
using JobTracker.Domain.Entities;
using JobTracker.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Infrastructure.Services
{
    public class CountryService : ICountryService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly ILogger<CountryService> _logger;
        private const string CacheKey = "countries_all";

        public CountryService(
            IUnitOfWork uow,
            IMapper mapper,
            IMemoryCache cache,
            ILogger<CountryService> logger)
        {
            _uow = uow;
            _mapper = mapper;
            _cache = cache;
            _logger = logger;
        }

        public async Task<IReadOnlyList<CountryDto>> GetAllAsync(CancellationToken ct = default)
        {
            if (_cache.TryGetValue(CacheKey, out IReadOnlyList<CountryDto>? cached) && cached is not null)
                return cached;

            // Include Cities so AutoMapper can count them for CityCount
            var countries = await _uow.Countries.GetAllWithIncludesAsync(
                q => q.Include(c => c.Cities), ct);

            var dtos = _mapper.Map<IReadOnlyList<CountryDto>>(countries);
            _cache.Set(CacheKey, dtos, TimeSpan.FromMinutes(30));
            return dtos;
        }

        public async Task<(IReadOnlyList<CountryDto> Items, int TotalCount)> GetPagedAsync(
                                                                        int page, int pageSize, CancellationToken ct = default)
        {
            var result = await _uow.Countries.GetPagedAsync(
                page, pageSize,
                q => q.Include(c => c.Cities),
                ct);

            return (_mapper.Map<IReadOnlyList<CountryDto>>(result.Items), result.TotalCount);
        }

        public async Task<CountryDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var country = await _uow.Countries.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Country), id);

            return _mapper.Map<CountryDto>(country);
        }

        public async Task<CountryDto> CreateAsync(CreateCountryDto dto, CancellationToken ct = default)
        {
            var entity = _mapper.Map<Country>(dto);
            await _uow.Countries.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _cache.Remove(CacheKey);
            _logger.LogInformation("Country created: {Name} ({Code})", entity.Name, entity.Code);

            return _mapper.Map<CountryDto>(entity);
        }

        public async Task UpdateAsync(UpdateCountryDto dto, CancellationToken ct = default)
        {
            var entity = await _uow.Countries.GetByIdAsync(dto.Id, ct)
                ?? throw new NotFoundException(nameof(Country), dto.Id);

            _mapper.Map(dto, entity);
            await _uow.Countries.UpdateAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _cache.Remove(CacheKey);
            _logger.LogInformation("Country updated: {Name}", entity.Name);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow.Countries.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Country), id);

            await _uow.Countries.DeleteAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _cache.Remove(CacheKey);
            _logger.LogInformation("Country deleted: {Name}", entity.Name);
        }
    }
}
