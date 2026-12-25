using ECommerce.Data;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services;

public class CartService : ICartService
{
    private readonly ApplicationDbContext _context;
    public CartService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CartResponse?> GetCartByUserIdAsync(int userId)
    {
        var cart = await _context.Cart
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new Cart
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };
            _context.Cart.Add(cart);
            await _context.SaveChangesAsync();
        }

        var items = await _context.CartItem
            .Include(ci => ci.Product)
            .Where(ci => ci.CartId == cart.CartId)
            .ToListAsync();

        var responseDto = items.Select(item => new CartItemResponse
        {
            CartItemId = item.CartItemId,
            CartId = item.CartId,
            ProductId = item.ProductId,
            Product = item.Product,
            Quantity = item.Quantity
        }).ToList();

        return new CartResponse
        {
            CartId = cart.CartId,
            UserId = cart.UserId,
            Items = responseDto,
            TotalAmount = responseDto.Sum(i => i.Product?.Price ?? 0 * i.Quantity),
            CreatedAt = cart.CreatedAt,
            UpdatedAt = cart.UpdatedAt,
        };
    }

    public async Task<bool> DeleteCartAsync(int cartId)
    {
        var cart = await _context.Cart.FindAsync(cartId);
        if (cart == null)
            return false;

        var items = await _context.CartItem.Where(ci => ci.CartId == cartId).ToListAsync();
        _context.CartItem.RemoveRange(items);
        _context.Cart.Remove(cart);
        await _context.SaveChangesAsync();
        return true;
    }
}