using ECommerce.Model.Dto.Response;

namespace ECommerce.Services;

public interface ICartService
{
    Task<CartResponse?> GetCartByUserIdAsync(int userId);
    Task<bool> DeleteCartAsync(int cartId);
}