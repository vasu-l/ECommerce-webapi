using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;
using ECommerce.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/address")]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _service;

        public AddressController(IAddressService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Add(int userId, int accountId, AddressDto dto)
        {
            await _service.AddAddress(
                userId, accountId, dto.Type, dto.Street, dto.City, dto.State, dto.Pin, dto.Country);

            return Ok("Address added");
        }

        [HttpGet]
        public async Task<IActionResult> Get(int userId, int accountId)
        {
            var data = await _service.GetAddresses(userId, accountId);

            return Ok(data);
        }

        [HttpPut]
        public async Task<IActionResult> Update(Address address, int userId)
        {
            await _service.UpdateAddress(userId, address);

            return Ok("Updated");
        }


        [HttpDelete]
        public async Task<IActionResult> Delete(int addressId, int userId)
        {
            await _service.DeleteAddress(userId, addressId);

            return Ok("Deleted");
        }

        [HttpPost("set-default")]
        public async Task<IActionResult> SetDefault(int userId, int accountId, int addressId)
        {
            await _service.SetDefault(userId, accountId, addressId);

            return Ok("Default set");
        }
    }


}

