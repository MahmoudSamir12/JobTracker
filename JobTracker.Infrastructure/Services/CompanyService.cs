using AutoMapper;
using JobTracker.Application.DTOs;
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
    public class CompanyService : ICompanyService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyService> _logger;

        public CompanyService(IUnitOfWork uow, IMapper mapper, ILogger<CompanyService> logger)
        {
            _uow = uow;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IReadOnlyList<CompanyDto>> GetAllAsync(CancellationToken ct = default)
        {
            var companies = await _uow.Companies.GetAllWithIncludesAsync(
                q => q.Include(c => c.City).ThenInclude(c => c.Country)
                      .Include(c => c.Area), ct);
            return _mapper.Map<IReadOnlyList<CompanyDto>>(companies);
        }

        public async Task<(IReadOnlyList<CompanyDto> Items, int TotalCount)> GetPagedAsync(
     int page, int pageSize, string search = "",
     CancellationToken ct = default)
        {
            var result = await _uow.Companies.GetPagedAsync(
                page, pageSize,
                q =>
                {
                    // Include navigation properties
                    IQueryable<Company> query = q
                        .Include(c => c.City)
                        .ThenInclude(c => c.Country)
                        .Include(c => c.Area);

                    // Apply search filter before Skip/Take
                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        var term = search.ToLower();
                        query = query.Where(c =>
                            c.Name.ToLower().Contains(term) ||
                            c.City.Name.ToLower().Contains(term) ||
                            c.City.Country.Name.ToLower().Contains(term) ||
                            (c.Area != null && c.Area.Name.ToLower().Contains(term)));
                    }

                    return query;
                },
                ct);

            return (_mapper.Map<IReadOnlyList<CompanyDto>>(result.Items), result.TotalCount);
        }

        public async Task<CompanyDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            // Loads the city, country and area too, so the details and edit pages have them
            var entity = await _uow.Companies.GetByIdWithIncludesAsync(
                id,
                q => q.Include(c => c.City).ThenInclude(c => c.Country)
                      .Include(c => c.Area),
                ct)
                ?? throw new NotFoundException(nameof(Company), id);

            return _mapper.Map<CompanyDto>(entity);
        }

        public async Task<CompanyDto> CreateAsync(CreateCompanyDto dto, CancellationToken ct = default)
        {
            dto.AreaId = await ValidAreaAsync(dto.AreaId, dto.CityId, ct);

            var entity = _mapper.Map<Company>(dto);
            await _uow.Companies.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Company created: {Name}", entity.Name);
            return _mapper.Map<CompanyDto>(entity);
        }

        public async Task UpdateAsync(UpdateCompanyDto dto, CancellationToken ct = default)
        {
            var entity = await _uow.Companies.GetByIdAsync(dto.Id, ct)
                ?? throw new NotFoundException(nameof(Company), dto.Id);

            dto.AreaId = await ValidAreaAsync(dto.AreaId, dto.CityId, ct);

            _mapper.Map(dto, entity);
            await _uow.Companies.UpdateAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Company updated: {Name}", entity.Name);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow.Companies.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Company), id);

            await _uow.Companies.DeleteAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Company deleted: {Name}", entity.Name);
        }

        // An area only counts if it belongs to the chosen city. Otherwise it is cleared.
        private async Task<int?> ValidAreaAsync(int? areaId, int cityId, CancellationToken ct)
        {
            if (areaId is null or <= 0) return null;
            var ok = await _uow.Areas.ExistsAsync(a => a.Id == areaId && a.CityId == cityId, ct);
            return ok ? areaId : null;
        }
    }
}