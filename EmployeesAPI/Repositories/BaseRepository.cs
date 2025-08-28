using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Linq;
using BCtechEmployeesAPI.Data;

namespace BCtechEmployeesAPI.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        private readonly ApplicationDbContext _db;

        internal DbSet<T> _dbSet;
        public BaseRepository(ApplicationDbContext db)
        {
            _db = db;
            this._dbSet = _db.Set<T>();
        }

        public async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task AddRangeAsync(List<T> entity)
        {
            await _dbSet.AddRangeAsync(entity);
        }

        public async Task UpdateAsync(T oldEntity, T newEntity)
        {
            _db.Entry(oldEntity).CurrentValues.SetValues(newEntity);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _db.Update(entity);
            await _db.SaveChangesAsync();
        }
        public async Task<List<T>> GetAll(Expression<Func<T, bool>>? filter = null, Expression<Func<T, object>>? order = null, bool isAsc = true)
        {
            IQueryable<T> query = _dbSet;

            return await query.Where(filter)
                   .AsNoTracking()
                   .ToListAsync();
        }
        public async Task Save()
        {
            await _db.SaveChangesAsync();
        }
        public async Task<T> GetAsync(Expression<Func<T, bool>> filter = null, Expression<Func<T, object>> order = null, bool isAsc = true, bool isTracked = true, Expression<Func<T, object>> include = null)
        {
            IQueryable<T> query = _dbSet;
            if (!isTracked)
            {
                query = query.AsNoTracking();
            }

            if (isAsc && order != null && filter != null)
            {
                query = query
                    .OrderBy(order);
            }
            else if (!isAsc && order != null)
            {
                query = query
                    .OrderByDescending(order);
            }

            if (include != null)
            {
                query = query.Include(include);
            }

            return await query.FirstOrDefaultAsync(filter);
        }
    }
}
