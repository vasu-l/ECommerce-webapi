using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;

namespace ECommerce.Services
{
    public class CrudBaseService<T> : ICrudBaseService<T> where T : class
    {
        protected readonly ICrudBaseRepository<T> _crudBaseRepo;
        protected readonly IunitOfWork _unit;

        public CrudBaseService(ICrudBaseRepository<T> crudBaseRepo, IunitOfWork unit)
        {
            _crudBaseRepo = crudBaseRepo;
            _unit = unit;
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _crudBaseRepo.GetByIdAsync(id);
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _crudBaseRepo.GetAllAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _crudBaseRepo.AddAsync(entity);
            
        }

        public async Task Update(T entity)
        {
            await _crudBaseRepo.Update(entity);
        }

        public async Task Delete(int id)
        {
            var entity = await _crudBaseRepo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new Exception("Record not found");
            }

            await _crudBaseRepo.Delete(entity);
        }
    }
}
