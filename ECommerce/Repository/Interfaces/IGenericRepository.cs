namespace ECommerce.Repository.Interfaces
{
    public interface IGenericRepository
    {
        Task<string> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync<T>();
        Task AddAsync<T>(T entity);
        void Update<T>(T entity);
        void Delete<T>(T entity);
    }
}
