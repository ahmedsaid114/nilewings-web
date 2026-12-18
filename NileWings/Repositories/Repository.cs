using System.Linq.Expressions;

namespace NileWings.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly INileWingsStore _store;

        public Repository(INileWingsStore store)
        {
            _store = store;
        }

        public async Task<T> AddAsync(T entity)
        {
            return await _store.AddAsync(entity);
        }

        public async Task<IEnumerable<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            bool isTracked = true
            )
        {
            var entities = _store.Set<T>();
            if (filter != null)
                entities = entities.Where(filter);
            return await Task.FromResult(entities.ToList());
        }

        public async Task<T?> GetOneAsync(
            Expression<Func<T, bool>>? filter = null,
            bool isTracked = true
            )
        {
            var entities = _store.Set<T>();
            if (filter != null)
                entities = entities.Where(filter);
            return await Task.FromResult(entities.FirstOrDefault());
        }

        /// <summary>
        /// Nothing to mark: the store hands out the live rows, so an edited object is already the
        /// row a real store would write on CommitAsync.
        /// </summary>
        public void Update(T entity)
        {
        }

        public void Remove(T entity)
        {
            _store.Remove(entity);
        }

        public async Task<int> CommitAsync()
        {
            return await _store.CommitAsync();
        }
    }
}
