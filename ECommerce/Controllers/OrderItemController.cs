using ECommerce.Model.Dto.Request;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemController : ControllerBase
    {
        private readonly IOrderItemService _orderItemService;

        public OrderItemController(IOrderItemService orderItemService)
        {
            _orderItemService = orderItemService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrderItems()
        {
            var result = await _orderItemService.GetAllOrderItemsAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderItem(int id)
        {
            var result = await _orderItemService.GetOrderItemByIdAsync(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetOrderItemsByOrderId(int orderId)
        {
            var result = await _orderItemService.GetOrderItemsByOrderIdAsync(orderId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderItem(CreateOrderItemRequest request)
        {
            if (request == null)
                return BadRequest("OrderItem data is required.");

            var result = await _orderItemService.CreateOrderItemAsync(request);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrderItem(int id, UpdateOrderItemRequest request)
        {
            if (request == null)
                return BadRequest("OrderItem data is required.");

            var result = await _orderItemService.UpdateOrderItemAsync(id, request);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderItem(int id)
        {
            var deleted = await _orderItemService.DeleteOrderItemAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}