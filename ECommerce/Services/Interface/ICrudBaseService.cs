namespace ECommerce.Services.Interface
{
    public interface ICrudBaseService<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task Update(T entity);
        Task Delete(int id);

    }
}
