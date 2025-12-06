using Microsoft.EntityFrameworkCore;
using PolicyApi.Entity.Interfaces;
using PolicyApi.Infrasructure.Data;
using System.Linq.Expressions;

namespace PolicyApi.Infrasructure.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly PolicyDbContext _context;
        private readonly DbSet<T> _dbSet;
        public GenericRepository(PolicyDbContext dbContext)
        {
            _context = dbContext;
            _dbSet = _context.Set<T>();
        }

        public void Add(T entity)
        {  
            _dbSet.Add(entity);
            _context.SaveChanges();
        }
        public async Task<T> AddAsync(T entity)
        {
          
            await _dbSet.AddAsync(entity);
            _context.SaveChanges();
            return entity;
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public IEnumerable<T> GetAll()
        {
         return  _dbSet.ToList();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await Task.FromResult(_dbSet.AsEnumerable());
        }

        public async Task<T> GetById(Int32 id)
        {
            return await _dbSet.FindAsync(id);
        }

        public T GetSingleByCondition(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.FirstOrDefault(predicate);
        }

        public async Task<T> GetSingleByConditionAsync(Expression<Func<T, bool>> predicate)
        {
           return await _dbSet.FirstOrDefaultAsync(predicate);
        }

        public Task SaveChangesAsync()
        {
           return _context.SaveChangesAsync();
        }

        public void Update(T entity)
        {
           _dbSet.Update(entity);
        }
    }
}
