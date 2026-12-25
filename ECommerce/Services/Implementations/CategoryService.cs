using ECommerce.Data;
using ECommerce.Mappers;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;
    private readonly CategoryMapper _categoryMapper;
    private readonly ProductMapper _productMapper;

    public CategoryService(ApplicationDbContext context, CategoryMapper categoryMapper, ProductMapper productMapper)
    {
        _context = context;
        _categoryMapper = categoryMapper;
        _productMapper = productMapper;
    }

    public async Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync()
    {
        var entities = await _context.Categories
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        return entities.Select(_categoryMapper.ToDto).ToList();
    }

    public async Task<CategoryResponse?> GetCategoryByIdAsync(int id)
    {
        var entity = await _context.Categories.FindAsync(id);
        if (entity == null)
            return null;
        return _categoryMapper.ToDto(entity);
    }

    public async Task<IEnumerable<ProductResponse>> GetProductsByCategoryAsync(int id)
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Seller)
            .Where(p => p.CategoryId == id)
            .ToListAsync();

        return products.Select(_productMapper.ToDto).ToList();
    }

    public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request)
    {
        var now = DateTime.UtcNow;
        var entity = _categoryMapper.ToEntity(request);
        entity.CreatedAt = now;
        entity.UpdatedAt = now;
        entity.IsActive = true;
        _context.Categories.Add(entity);
        await _context.SaveChangesAsync();
        return _categoryMapper.ToDto(entity);
    }

    public async Task<CategoryResponse?> UpdateCategoryAsync(int id, UpdateCategoryRequest request)
    {
        var entity = await _context.Categories.FindAsync(id);
        if (entity == null)
            return null;

        _categoryMapper.UpdateEntity(request, entity);
        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return _categoryMapper.ToDto(entity);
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
}