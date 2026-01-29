using EasyVault.Domain.Interface;
using EasyVault.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EasyVault.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T>  where T : class
    {
        protected internal readonly ApplicationDbContext _db;
        protected internal readonly DbSet<T> _dbSet;
        public Repository(ApplicationDbContext db)
        {
           _db = db;
            _dbSet = _db.Set<T>();
        }
        public async Task<T> AddAsync(T entity)     
        {
              await  _dbSet.AddAsync(entity);
             return entity;
        }

 public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
             return predicate == null 
                ? await _dbSet.CountAsync() 
                : await _dbSet.CountAsync(predicate);
        }

        public async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        {
           return await _dbSet.AnyAsync(predicate);
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        {
             return _dbSet.FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task UpdateAsync(T entity)
        {
             _dbSet.Update(entity);
            await Task.CompletedTask;
        }
    }

}
