using System.Linq.Expressions;

namespace CairoSteps_Api.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, bool Tracked = false,int pageNumber=1,int pageSize=0);

        Task<T> GetOneAsync(Expression<Func<T, bool>>? filter = null, bool Tracked = false);
        Task<T> CreateAsync(T entity);
        Task<T> DeleteAsync(T entity);
    }
}
