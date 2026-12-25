using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;

namespace ECommerce.Services;

public interface IOrderService
{
    Task<IEnumerable<OrderResponse>> GetAllOrdersAsync();
    Task<OrderResponse?> GetOrderByIdAsync(int id);
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, int userId);
    Task<OrderResponse?> UpdateOrderStatusAsync(int id, UpdateOrderRequest request);
    Task<bool> DeleteOrderAsync(int id);
}