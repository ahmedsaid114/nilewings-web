using System.Linq.Expressions;

namespace NileWings.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<T> AddAsync(T entity);
        Task<IEnumerable<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            bool isTracked = true
            );
        Task<T?> GetOneAsync(
            Expression<Func<T, bool>>? filter = null,
            bool isTracked = true
            );
        void Update(T entity);
        void Remove(T entity);
        Task<int> CommitAsync();
    }
}
