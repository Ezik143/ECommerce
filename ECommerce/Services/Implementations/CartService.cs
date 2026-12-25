using ECommerce.Data;
using ECommerce.Mappers;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services;

public class CartService : ICartService
{
    private readonly ApplicationDbContext _context;
    private readonly CartMapper _cartMapper;
    private readonly CartItemMapper _cartItemMapper;

    public CartService(ApplicationDbContext context, CartMapper cartMapper, CartItemMapper cartItemMapper)
    {
        _context = context;
        _cartMapper = cartMapper;
        _cartItemMapper = cartItemMapper;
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

        var responseDto = items.Select(_cartItemMapper.ToDto).ToList();
        var response = _cartMapper.ToDto(cart);
        response.Items = responseDto;
        response.TotalAmount = responseDto.Sum(i => i.Product?.Price ?? 0 * i.Quantity);
        return response;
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