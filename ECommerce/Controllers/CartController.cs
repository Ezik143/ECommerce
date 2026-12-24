using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetCartByUserId(int userId)
        {
            var result = await _cartService.GetCartByUserIdAsync(userId);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCart(int id)
        {
            var deleted = await _cartService.DeleteCartAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}