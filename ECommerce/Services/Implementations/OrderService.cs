using ECommerce.Data;
using ECommerce.Mappers;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using ECommerce.Model.Enum;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;
    private readonly OrderMapper _orderMapper;
    private readonly OrderItemMapper _orderItemMapper;

    public OrderService(ApplicationDbContext context, OrderMapper orderMapper, OrderItemMapper orderItemMapper)
    {
        _context = context;
        _orderMapper = orderMapper;
        _orderItemMapper = orderItemMapper;
    }

    public async Task<IEnumerable<OrderResponse>> GetAllOrdersAsync()
    {
        var entities = await _context.Orders.ToListAsync();
        return await BuildOrderResponses(entities);
    }

    public async Task<OrderResponse?> GetOrderByIdAsync(int id)
    {
        var entity = await _context.Orders.FindAsync(id);
        if (entity == null)
            return null;

        var result = await BuildOrderResponses(new[] { entity });
        return result.FirstOrDefault();
    }

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, int userId)
    {
        var cart = await _context.Cart
            .Where(c => c.UserId == userId)
            .FirstOrDefaultAsync()
            ?? throw new InvalidOperationException("Cart is empty.");

        var cartItems = await _context.CartItem
            .Where(ci => ci.CartId == cart.CartId)
            .ToListAsync();

        if (cartItems.Count == 0)
            throw new InvalidOperationException("Cart is empty.");

        var productIds = cartItems.Select(ci => ci.ProductId).ToList();
        var products = await _context.Products
            .Where(p => productIds.Contains(p.ProductId))
            .ToDictionaryAsync(p => p.ProductId, p => p.Price);

        var entity = _orderMapper.ToEntity(request);
        entity.UserId = userId;
        entity.TotalAmount = cartItems.Sum(ci =>
            {
                var price = products.GetValueOrDefault(ci.ProductId, 0);
                return price * ci.Quantity;
            });
        entity.PaymentStatus = OrderStatus.PendingPayment;
        entity.OrderDate = DateTime.UtcNow;

        _context.Orders.Add(entity);
        await _context.SaveChangesAsync();

        var orderItems = cartItems.Select(ci => new OrderItem
        {
            OrderId = entity.OrderId,
            ProductId = ci.ProductId,
            Quantity = ci.Quantity,
            UnitPrice = products.GetValueOrDefault(ci.ProductId, 0),
            TotalPrice = products.GetValueOrDefault(ci.ProductId, 0) * ci.Quantity,
        }).ToList();

        _context.OrderItems.AddRange(orderItems);
        _context.CartItem.RemoveRange(cartItems);
        await _context.SaveChangesAsync();

        var result = await BuildOrderResponses(new[] { entity });
        return result.First()!;
    }

    public async Task<OrderResponse?> UpdateOrderStatusAsync(int id, UpdateOrderRequest request)
    {
        var entity = await _context.Orders.FindAsync(id);
        if (entity == null)
            return null;

        if (!string.IsNullOrEmpty(request.Status))
        {
            _orderMapper.UpdateEntity(request, entity);
        }

        await _context.SaveChangesAsync();

        var result = await BuildOrderResponses(new[] { entity });
        return result.FirstOrDefault();
    }

    public async Task<bool> DeleteOrderAsync(int id)
    {
        var entity = await _context.Orders.FindAsync(id);
        if (entity == null)
            return false;

        _context.Orders.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task<List<OrderResponse>> BuildOrderResponses(IEnumerable<Order> orders)
    {
        var orderList = orders.ToList();
        if (orderList.Count == 0)
            return new List<OrderResponse>();

        var orderIds = orderList.Select(o => o.OrderId).ToList();

        var orderItems = await _context.OrderItems
            .Include(oi => oi.Product)
            .Where(oi => orderIds.Contains(oi.OrderId))
            .ToListAsync();

        var addressIds = orderList.Select(o => o.ShippingAddressId).Distinct().ToList();
        var addresses = await _context.Addresses
            .Where(a => addressIds.Contains(a.AddressId))
            .ToDictionaryAsync(a => a.AddressId, a => $"{a.Street}, {a.City}, {a.State} {a.PostalCode}, {a.Country}");

        var itemsByOrderId = orderItems
            .GroupBy(oi => oi.OrderId)
            .ToDictionary(g => g.Key, g => g.ToList());

        return orderList.Select(order =>
        {
            var items = itemsByOrderId.GetValueOrDefault(order.OrderId) ?? new List<OrderItem>();

            var response = _orderMapper.ToDto(order);
            response.Status = order.PaymentStatus.ToString();
            response.PaymentMethod = order.Payment.ToString();
            response.ShippingAddress = addresses.GetValueOrDefault(order.ShippingAddressId) ?? string.Empty;
            response.Items = items.Select(_orderItemMapper.ToDto).ToList();
            return response;
        }).ToList();
    }
}