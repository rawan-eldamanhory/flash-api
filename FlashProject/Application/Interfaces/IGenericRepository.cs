using Application.Interfaces.ISpecifications;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<bool> Exists(int id);
        Task<bool> Exists(ISpecification<T> spec);
        void DeleteAsync(T entity);
        void DeleteRangeAsync(IEnumerable<T> entities);
        void UpdateAsync(T entity);
        void InsertAsync(T entity);
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<IReadOnlyList<T>> GetAllListAsync();
        Task<T> FindSpec(ISpecification<T> spec);
        Task<IEnumerable<T>> FindAllSpec(ISpecification<T> spec);
        Task<IReadOnlyList<T>> GetAllListWithIncludesAsync(ISpecification<T> spec);
        Task<int> CountAsync(ISpecification<T> specification);
    }
}
