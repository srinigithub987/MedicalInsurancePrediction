using System.Linq.Expressions;

namespace LogIn.Entities.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        T GetSingleByCondition(Expression<Func<T, bool>> predicate);
        Task<T> GetSingleByConditionAsync(Expression<Func<T, bool>> predicate);
        IEnumerable<T> GetAll();
        Task<IEnumerable<T>> GetAllAsync();
        T GetById(object id);
        Task SaveChangesAsync();
    }
}
