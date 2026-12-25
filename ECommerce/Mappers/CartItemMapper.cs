using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Riok.Mapperly.Abstractions;

namespace ECommerce.Mappers;

[Mapper]
public partial class CartItemMapper
{
    [MapperIgnoreTarget(nameof(CartItem.CartItemId))]
    [MapperIgnoreTarget(nameof(CartItem.Product))]
    public partial CartItem ToEntity(AddCartItemRequest request);

    [MapperIgnoreSource(nameof(UpdateCartItemRequest.CartItemId))]
    [MapperIgnoreTarget(nameof(CartItem.CartItemId))]
    [MapperIgnoreTarget(nameof(CartItem.CartId))]
    [MapperIgnoreTarget(nameof(CartItem.ProductId))]
    [MapperIgnoreTarget(nameof(CartItem.Product))]
    public partial void UpdateEntity(UpdateCartItemRequest request, CartItem item);

    public partial CartItemResponse ToDto(CartItem item);
}
