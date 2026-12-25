using ECommerce.Data;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;
    public CategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync()
    {
        var entities = await _context.Categories
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        return entities.Select(ToResponse).ToList();
    }

    public async Task<CategoryResponse?> GetCategoryByIdAsync(int id)
    {
        var entity = await _context.Categories.FindAsync(id);
        if (entity == null)
            return null;
        return ToResponse(entity);
    }

    public async Task<IEnumerable<ProductResponse>> GetProductsByCategoryAsync(int id)
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Seller)
            .Where(p => p.CategoryId == id)
            .ToListAsync();

        return products.Select(ToProductResponse).ToList();
    }

    public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request)
    {
        var now = DateTime.UtcNow;
        var entity = new Category
        {
            Name = request.Name,
            Slug = request.Slug,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            SortOrder = request.SortOrder,
            CreatedAt = now,
            UpdatedAt = now,
            IsActive = true
        };
        _context.Categories.Add(entity);
        await _context.SaveChangesAsync();
        return ToResponse(entity);
    }

    public async Task<CategoryResponse?> UpdateCategoryAsync(int id, UpdateCategoryRequest request)
    {
        var entity = await _context.Categories.FindAsync(id);
        if (entity == null)
            return null;

        entity.Name = request.Name;
        entity.Slug = request.Slug;
        entity.Description = request.Description;
        entity.ImageUrl = request.ImageUrl;
        entity.SortOrder = request.SortOrder;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return ToResponse(entity);
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var entity = await _context.Categories.FindAsync(id);
        if (entity == null)
            return false;

        _context.Categories.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    private static CategoryResponse ToResponse(Category category) => new()
    {
        CategoryId = category.CategoryId,
        Name = category.Name,
        Slug = category.Slug,
        Description = category.Description,
        ImageUrl = category.ImageUrl,
        SortOrder = category.SortOrder,
        IsActive = category.IsActive,
        CreatedAt = category.CreatedAt,
        UpdatedAt = category.UpdatedAt
    };

    private static ProductResponse ToProductResponse(Product product) => new()
    {
        ProductId = product.ProductId,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name ?? string.Empty,
        SellerId = product.SellerId,
        SellerName = product.Seller?.FullName ?? string.Empty,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        StockQuantity = product.StockQuantity,
        ImageUrl = product.ImageUrl,
        CreatedAt = product.CreatedAt
    };
}