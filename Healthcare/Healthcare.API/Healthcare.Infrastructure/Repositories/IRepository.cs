using System.Linq.Expressions;


namespace Healthcare.Domain.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetAsync(int id);
        Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>>? predicate = null);
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
        Task<int> SaveChangesAsync();
    }
}
