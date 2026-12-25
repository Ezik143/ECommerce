using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Riok.Mapperly.Abstractions;

namespace ECommerce.Mappers;

[Mapper]
public partial class CartMapper
{
    [MapperIgnoreTarget(nameof(Cart.CartId))]
    [MapperIgnoreTarget(nameof(Cart.CreatedAt))]
    [MapperIgnoreTarget(nameof(Cart.UpdatedAt))]
    public partial Cart ToEntity(CreateCartRequest request);

    [MapperIgnoreSource(nameof(UpdateCartRequest.CartId))]
    [MapperIgnoreTarget(nameof(Cart.CartId))]
    [MapperIgnoreTarget(nameof(Cart.CreatedAt))]
    [MapperIgnoreTarget(nameof(Cart.UpdatedAt))]
    public partial void UpdateEntity(UpdateCartRequest request, Cart cart);

    [MapperIgnoreTarget(nameof(CartResponse.Items))]
    [MapperIgnoreTarget(nameof(CartResponse.TotalAmount))]
    public partial CartResponse ToDto(Cart cart);
}
