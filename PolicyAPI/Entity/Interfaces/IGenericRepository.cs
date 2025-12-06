using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
namespace PolicyApi.Entity.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        void Add(T entity);
        Task<T> AddAsync(T entity); 
        void Update(T entity);
        void Delete(T entity);
        Task<T> GetById(Int32 id);
        T GetSingleByCondition(Expression<Func<T, bool>> predicate);
        Task<T> GetSingleByConditionAsync(Expression<Func<T, bool>> predicate);
        IEnumerable<T> GetAll();
        Task<IEnumerable<T>> GetAllAsync();
        Task SaveChangesAsync();
    }
}
