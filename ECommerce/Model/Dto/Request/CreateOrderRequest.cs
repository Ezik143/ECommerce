using System.ComponentModel.DataAnnotations;

namespace ECommerce.Model.Dto.Request;

public class CreateOrderRequest
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }
    public int ShippingAddressId { get; set; }
    public string PaymentMethod { get; set; } = "CreditCard";
}
