using System.Linq.Expressions;

namespace HealthCare.Api.Interfaces
{
    // Generic Repository Interface لتوحيد العمليات الأساسية لأي Entity
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    }
}
