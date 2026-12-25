using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using ECommerce.Model.Enum;
using Riok.Mapperly.Abstractions;

namespace ECommerce.Mappers;

[Mapper]
public partial class OrderMapper
{
    [MapperIgnoreSource(nameof(CreateOrderRequest.UserId))]
    [MapProperty(nameof(CreateOrderRequest.PaymentMethod), nameof(Order.Payment), Use = nameof(MapPaymentMethod))]
    [MapperIgnoreTarget(nameof(Order.OrderId))]
    [MapperIgnoreTarget(nameof(Order.UserId))]
    [MapperIgnoreTarget(nameof(Order.TotalAmount))]
    [MapperIgnoreTarget(nameof(Order.PaymentStatus))]
    [MapperIgnoreTarget(nameof(Order.OrderDate))]
    public partial Order ToEntity(CreateOrderRequest request);

    [MapperIgnoreSource(nameof(UpdateOrderRequest.PaymentMethod))]
    [MapperIgnoreTarget(nameof(Order.OrderId))]
    [MapperIgnoreTarget(nameof(Order.UserId))]
    [MapperIgnoreTarget(nameof(Order.ShippingAddressId))]
    [MapperIgnoreTarget(nameof(Order.TotalAmount))]
    [MapperIgnoreTarget(nameof(Order.Payment))]
    [MapperIgnoreTarget(nameof(Order.OrderDate))]
    [MapProperty(nameof(UpdateOrderRequest.Status), nameof(Order.PaymentStatus), Use = nameof(MapStatus))]
    public partial void UpdateEntity(UpdateOrderRequest request, Order order);

    [MapProperty(nameof(Order.OrderDate), nameof(OrderResponse.CreatedAt))]
    [MapperIgnoreSource(nameof(Order.ShippingAddressId))]
    [MapperIgnoreSource(nameof(Order.Payment))]
    [MapperIgnoreSource(nameof(Order.PaymentStatus))]
    [MapperIgnoreTarget(nameof(OrderResponse.Status))]
    [MapperIgnoreTarget(nameof(OrderResponse.PaymentMethod))]
    [MapperIgnoreTarget(nameof(OrderResponse.ShippingAddress))]
    [MapperIgnoreTarget(nameof(OrderResponse.Items))]
    public partial OrderResponse ToDto(Order order);

    private static PaymentMethod MapPaymentMethod(string paymentMethod) =>
        System.Enum.Parse<PaymentMethod>(paymentMethod);

    private static OrderStatus MapStatus(string? status) =>
        string.IsNullOrEmpty(status) ? default : System.Enum.Parse<OrderStatus>(status);
}
