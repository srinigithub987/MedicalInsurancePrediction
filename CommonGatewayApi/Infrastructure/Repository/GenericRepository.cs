using CommonGatewayApi.Entities.Interfaces;
using Microsoft.EntityFrameworkCore;
 using CommonGatewayApi.Infrastructure.Data; 
namespace CommonGatewayApi.Infrastructure.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AuthDbContext _context;
        private readonly DbSet<T> _dbSet;
        public GenericRepository(AuthDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }   
        public T GetSingleByCondition(System.Linq.Expressions.Expression<Func<T, bool>> predicate)
        {
            return _dbSet.FirstOrDefault(predicate)!;
        }

        public Task<T> GetSingleByConditionAsync(System.Linq.Expressions.Expression<Func<T, bool>> predicate)
        {
            return _dbSet.FirstOrDefaultAsync(predicate)!;
        }
    }
}
