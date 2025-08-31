namespace Inmobiliariam.Domain.Interfaces
{
    public interface IRepository<T, TId> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(TId id);
        Task AddAsync(T entity);
    }
}
