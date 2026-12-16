using JobTracker.Domain.Common;
using JobTracker.Domain.Interfaces;
using JobTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _dbSet.FindAsync(new object[] { id }, ct);

        public async Task<T?> GetByIdWithIncludesAsync(int id, Func<IQueryable<T>, IQueryable<T>> include,CancellationToken ct = default)
        {
            // NO AsNoTracking — EF Core must track this entity and its children
            var query = include(_dbSet);
            return await query.FirstOrDefaultAsync(e => e.Id == id, ct);
        }

        public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
            => await _dbSet.AsNoTracking().ToListAsync(ct);

        public async Task<IReadOnlyList<T>> GetAllWithIncludesAsync(
            Func<IQueryable<T>, IQueryable<T>> include,
            CancellationToken ct = default)
            => await include(_dbSet.AsNoTracking()).ToListAsync(ct);

        public async Task<(IReadOnlyList<T> Items, int TotalCount)> GetPagedAsync(
            int page, int pageSize, Func<IQueryable<T>, IQueryable<T>>? include = null, CancellationToken ct = default)
        {
            // Start with AsNoTracking base query
            IQueryable<T> query = _dbSet.AsNoTracking();

            // Apply includes AND filters (Where clauses) before counting
            if (include is not null)
                query = include(query);

            // Count AFTER filtering
            var total = await query.CountAsync(ct);

            // Then page
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, total);
        }

        public async Task<IReadOnlyList<T>> FindAsync(
            Expression<Func<T, bool>> predicate, CancellationToken ct = default)
            => await _dbSet.AsNoTracking().Where(predicate).ToListAsync(ct);

        public async Task<T> AddAsync(T entity, CancellationToken ct = default)
        {
            await _dbSet.AddAsync(entity, ct);
            return entity;
        }

        public Task UpdateAsync(T entity, CancellationToken ct = default)
        {
            _context.Entry(entity).State = EntityState.Modified;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(T entity, CancellationToken ct = default)
        {
            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task<bool> ExistsAsync(
            Expression<Func<T, bool>> predicate, CancellationToken ct = default)
            => await _dbSet.AnyAsync(predicate, ct);


        
    }
}
