using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Riok.Mapperly.Abstractions;

namespace ECommerce.Mappers;

[Mapper]
public partial class ProductMapper
{
    [MapperIgnoreTarget(nameof(Product.ProductId))]
    [MapperIgnoreTarget(nameof(Product.SellerId))]
    [MapperIgnoreTarget(nameof(Product.CreatedAt))]
    [MapperIgnoreTarget(nameof(Product.Category))]
    [MapperIgnoreTarget(nameof(Product.Seller))]
    [MapperIgnoreSource(nameof(CreateProductRequest.SellerId))]
    public partial Product ToEntity(CreateProductRequest request);

    [MapperIgnoreTarget(nameof(Product.ProductId))]
    [MapperIgnoreTarget(nameof(Product.SellerId))]
    [MapperIgnoreTarget(nameof(Product.CreatedAt))]
    [MapperIgnoreTarget(nameof(Product.Category))]
    [MapperIgnoreTarget(nameof(Product.Seller))]
    public partial void UpdateEntity(UpdateProductRequest request, Product product);

    [MapProperty(nameof(Product.Category.Name), nameof(ProductResponse.CategoryName))]
    [MapProperty(nameof(Product.Seller.FullName), nameof(ProductResponse.SellerName))]
    public partial ProductResponse ToDto(Product product);
}
