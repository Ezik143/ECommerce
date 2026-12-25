using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Riok.Mapperly.Abstractions;

namespace ECommerce.Mappers;

[Mapper]
public partial class CategoryMapper
{
    [MapperIgnoreTarget(nameof(Category.CategoryId))]
    [MapperIgnoreTarget(nameof(Category.IsActive))]
    [MapperIgnoreTarget(nameof(Category.CreatedAt))]
    [MapperIgnoreTarget(nameof(Category.UpdatedAt))]
    public partial Category ToEntity(CreateCategoryRequest request);

    [MapperIgnoreTarget(nameof(Category.CategoryId))]
    [MapperIgnoreTarget(nameof(Category.CreatedAt))]
    [MapperIgnoreTarget(nameof(Category.UpdatedAt))]
    public partial void UpdateEntity(UpdateCategoryRequest request, Category category);

    public partial CategoryResponse ToDto(Category category);
}
