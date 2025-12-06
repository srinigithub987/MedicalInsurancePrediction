using Microsoft.EntityFrameworkCore;
using LogIn.Infrastructure.Data;
using LogIn.Entities.Models;
using System.Linq.Expressions;
using LogIn.Entities.Interfaces;

namespace LogIn.Infrastructure.Repository
{
   

    public class GenericRepository<T> :IGenericRepository<T> where T : class
    {
        private readonly UserDBContext _context;
        private readonly DbSet<T> _dbSet;
        public GenericRepository(UserDBContext context)
        {
            _context= context;
            _dbSet = _context.Set<T>();

        }

        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public void Delete(T entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<T> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<T>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public T GetById(object id)
        {
           return _dbSet.Find(id)!;
        }

        public T GetSingleByCondition(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.FirstOrDefault(predicate)!;
        }

        public async Task<T> GetSingleByConditionAsync(Expression<Func<T, bool>> predicate)
        {          
            return await _dbSet.FirstOrDefaultAsync(predicate)!;
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }

        public void Update(T entity)
        {
            throw new NotImplementedException();
        }
    }
}
