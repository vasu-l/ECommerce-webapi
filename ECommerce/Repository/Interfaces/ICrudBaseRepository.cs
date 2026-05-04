using System;


namespace ECommerce.Repository.Interfaces
{
    public interface ICrudBaseRepository<T>
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task AddAsync(T entity);       
        Task Update(T entity);         
        Task Delete(T entity);

    }
}
