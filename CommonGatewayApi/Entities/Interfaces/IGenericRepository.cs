using System.Linq.Expressions;

namespace CommonGatewayApi.Entities.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        T GetSingleByCondition(Expression<Func<T, bool>> predicate);
        Task<T> GetSingleByConditionAsync(Expression<Func<T, bool>> predicate);
    }
}
