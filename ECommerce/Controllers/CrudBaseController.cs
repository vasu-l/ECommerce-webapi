using ECommerce.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CrudBaseController<T> : ControllerBase where T : class
    {
        protected readonly ICrudBaseService<T> _crudbaseService;

        public CrudBaseController(ICrudBaseService<T> crudbaseService)
        {
            _crudbaseService = crudbaseService;
        }

        // GET: api/[controller]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _crudbaseService.GetAllAsync();
            return Ok(result);
        }

        // GET: api/[controller]/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _crudbaseService.GetByIdAsync(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // POST: api/[controller]
        [HttpPost]
        public async Task<IActionResult> Create(T entity)
        {
            await _crudbaseService.AddAsync(entity);
            return NoContent();
        }

        // PUT: api/[controller]
        [HttpPut]
        public async Task<IActionResult> Update(T entity)
        {
            await _crudbaseService.Update(entity);
            return NoContent();
        }

        // DELETE: api/[controller]/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _crudbaseService.Delete(id);
            return NoContent();
        }
    }
}