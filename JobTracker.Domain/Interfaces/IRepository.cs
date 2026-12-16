using JobTracker.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Domain.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        //GetById
        Task<T?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<T?> GetByIdWithIncludesAsync(int id, Func<IQueryable<T>, IQueryable<T>> include,CancellationToken ct = default);

        //GetAll
        Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);

        Task<IReadOnlyList<T>> GetAllWithIncludesAsync(Func<IQueryable<T>, IQueryable<T>> include,CancellationToken ct = default);

        //pagination
        Task<(IReadOnlyList<T> Items, int TotalCount)> GetPagedAsync(
                int page,
                int pageSize,
                Func<IQueryable<T>, IQueryable<T>>? include = null,
                CancellationToken ct = default);

        //Find
        Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate,CancellationToken ct = default);

        //Add
        Task<T> AddAsync(T entity, CancellationToken ct = default);

        //Update
        Task UpdateAsync(T entity, CancellationToken ct = default);

        //Delete
        Task DeleteAsync(T entity, CancellationToken ct = default);

        //Exists
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate,
                               CancellationToken ct = default);
    }
}
