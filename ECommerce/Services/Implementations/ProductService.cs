using ECommerce.Data;
using ECommerce.Mappers;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;
    private readonly ProductMapper _productMapper;

    public ProductService(ApplicationDbContext context, ProductMapper productMapper)
    {
        _context = context;
        _productMapper = productMapper;
    }

    public async Task<IEnumerable<ProductResponse>> GetAllProductsAsync(int? categoryId = null)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Seller)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        var entities = await query.ToListAsync();
        return entities.Select(_productMapper.ToDto).ToList();
    }

    public async Task<ProductResponse?> GetProductByIdAsync(int id)
    {
        var entity = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Seller)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (entity == null)
            return null;

        return _productMapper.ToDto(entity);
    }

    public async Task<ProductResponse> CreateProductAsync(CreateProductRequest request, int sellerId)
    {
        var entity = _productMapper.ToEntity(request);
        entity.SellerId = sellerId;
        entity.CreatedAt = DateTime.UtcNow;

        await _context.Products.AddAsync(entity);
        await _context.SaveChangesAsync();

        return _productMapper.ToDto(entity);
    }

    public async Task<ProductResponse?> UpdateProductAsync(int id, UpdateProductRequest request)
    {
        var entity = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Seller)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (entity == null)
            return null;

        _productMapper.UpdateEntity(request, entity);
        await _context.SaveChangesAsync();

        return _productMapper.ToDto(entity);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var entity = await _context.Products.FindAsync(id);
        if (entity == null)
            return false;

        _context.Products.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ProductExistsAsync(int id)
    {
        return await _context.Products.AnyAsync(p => p.ProductId == id);
    }
}