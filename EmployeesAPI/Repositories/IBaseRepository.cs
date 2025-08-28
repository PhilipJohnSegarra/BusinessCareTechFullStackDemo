using System.Linq.Expressions;

namespace BCtechEmployeesAPI.Repositories
{
    public interface IBaseRepository<T> where T : class
    {
        Task Save();

        Task<T> AddAsync(T entity);

        Task AddRangeAsync(List<T> entity);

        Task UpdateAsync(T entity);

        Task UpdateAsync(T oldEntity, T newEntity);

        Task<List<T>> GetAll(Expression<Func<T, bool>>? filter = null, Expression<Func<T, object>>? order = null, bool isAsc = true);

        Task<T> GetAsync(Expression<Func<T, bool>> filter = null, Expression<Func<T, object>> order = null, bool isAsc = true, bool isTracked = true, Expression<Func<T, object>> include = null);


    }
}
