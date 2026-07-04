using AutoMapper;
using ECommerce.Data;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CategoryService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync()
    {
        var entities = await _context.Categories
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        return _mapper.Map<List<CategoryResponse>>(entities);
    }

    public async Task<CategoryResponse?> GetCategoryByIdAsync(int id)
    {
        var entity = await _context.Categories.FindAsync(id);
        if (entity == null)
            return null;
        return _mapper.Map<CategoryResponse>(entity);
    }

    public async Task<IEnumerable<ProductResponse>> GetProductsByCategoryAsync(int id)
    {
        var products = await _context.Products
            .Where(p => p.CategoryId == id)
            .ToListAsync();

        return _mapper.Map<List<ProductResponse>>(products);
    }

    public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request)
    {
        var entity = _mapper.Map<Category>(request);
        _context.Categories.Add(entity);
        await _context.SaveChangesAsync();
        return _mapper.Map<CategoryResponse>(entity);
    }

    public async Task<CategoryResponse?> UpdateCategoryAsync(int id, UpdateCategoryRequest request)
    {
        var entity = await _context.Categories.FindAsync(id);
        if (entity == null)
            return null;

        _mapper.Map(request, entity);
        await _context.SaveChangesAsync();

        return _mapper.Map<CategoryResponse>(entity);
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