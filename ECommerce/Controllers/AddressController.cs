using ECommerce.Model.Dto.Request;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        [HttpGet("user/{userId:int}")]
        public async Task<ActionResult<IEnumerable<object>>> GetAddressesByUserId(int userId)
        {
            var result = await _addressService.GetAddressesByUserIdAsync(userId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAddress(CreateAddressRequest request, [FromQuery] int? userId)
        {
            if (request == null)
                return BadRequest("Address data is required.");

            var result = await _addressService.CreateAddressAsync(request, userId);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAddress(int id, UpdateAddressRequest request)
        {
            if (request == null)
                return BadRequest("Address data is required.");

            var result = await _addressService.UpdateAddressAsync(id, request);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            var deleted = await _addressService.DeleteAddressAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}