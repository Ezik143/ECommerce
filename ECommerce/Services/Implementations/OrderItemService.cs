using ECommerce.Data;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services;

public class OrderItemService : IOrderItemService
{
    private readonly ApplicationDbContext _context;
    public OrderItemService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OrderItemResponse>> GetAllOrderItemsAsync()
    {
        var items = await _context.OrderItems
            .Include(oi => oi.Product)
            .ToListAsync();
        return items.Select(ToResponse).ToList();
    }

    public async Task<OrderItemResponse?> GetOrderItemByIdAsync(int id)
    {
        var entity = await _context.OrderItems
            .Include(oi => oi.Product)
            .FirstOrDefaultAsync(oi => oi.OrderItemId == id);

        if (entity == null)
            return null;

        return ToResponse(entity);
    }

    public async Task<IEnumerable<OrderItemResponse>> GetOrderItemsByOrderIdAsync(int orderId)
    {
        var entities = await _context.OrderItems
            .Where(oi => oi.OrderId == orderId)
            .Include(oi => oi.Product)
            .ToListAsync();

        return entities.Select(ToResponse).ToList();
    }

    public async Task<OrderItemResponse> CreateOrderItemAsync(CreateOrderItemRequest request)
    {
        var entity = new OrderItem
        {
            OrderId = request.OrderId,
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            UnitPrice = request.UnitPrice
        };
        entity.TotalPrice = entity.Quantity * entity.UnitPrice;

        _context.OrderItems.Add(entity);
        await _context.SaveChangesAsync();

        return ToResponse(entity);
    }

    public async Task<OrderItemResponse?> UpdateOrderItemAsync(int id, UpdateOrderItemRequest request)
    {
        var entity = await _context.OrderItems
            .Include(oi => oi.Product)
            .FirstOrDefaultAsync(oi => oi.OrderItemId == id);

        if (entity == null)
            return null;

        entity.OrderItemId = request.OrderItemId;
        entity.Quantity = request.Quantity;
        entity.UnitPrice = request.UnitPrice;
        entity.TotalPrice = entity.Quantity * entity.UnitPrice;
        await _context.SaveChangesAsync();

        return ToResponse(entity);
    }

    public async Task<bool> DeleteOrderItemAsync(int id)
    {
        var entity = await _context.OrderItems.FindAsync(id);
        if (entity == null)
            return false;

        _context.OrderItems.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    private static OrderItemResponse ToResponse(OrderItem item) => new()
    {
        OrderItemId = item.OrderItemId,
        ProductId = item.ProductId,
        Product = item.Product,
        Quantity = item.Quantity
    };
}