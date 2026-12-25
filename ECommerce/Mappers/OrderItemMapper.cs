using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Riok.Mapperly.Abstractions;

namespace ECommerce.Mappers;

[Mapper]
public partial class OrderItemMapper
{
    [MapperIgnoreTarget(nameof(OrderItem.OrderItemId))]
    [MapperIgnoreTarget(nameof(OrderItem.Product))]
    [MapperIgnoreTarget(nameof(OrderItem.TotalPrice))]
    public partial OrderItem ToEntity(CreateOrderItemRequest request);

    [MapperIgnoreSource(nameof(UpdateOrderItemRequest.OrderItemId))]
    [MapperIgnoreTarget(nameof(OrderItem.OrderItemId))]
    [MapperIgnoreTarget(nameof(OrderItem.OrderId))]
    [MapperIgnoreTarget(nameof(OrderItem.ProductId))]
    [MapperIgnoreTarget(nameof(OrderItem.Product))]
    [MapperIgnoreTarget(nameof(OrderItem.TotalPrice))]
    public partial void UpdateEntity(UpdateOrderItemRequest request, OrderItem item);

    [MapperIgnoreSource(nameof(OrderItem.OrderId))]
    [MapperIgnoreSource(nameof(OrderItem.UnitPrice))]
    [MapperIgnoreSource(nameof(OrderItem.TotalPrice))]
    public partial OrderItemResponse ToDto(OrderItem item);
}
