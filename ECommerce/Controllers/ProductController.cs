using ECommerce.Data;
using ECommerce.Model.Dto.Request;
using ECommerce.Model.Dto.Response;
using ECommerce.Model.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductController> _logger;

        public ProductController(ApplicationDbContext context, ILogger<ProductController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts([FromQuery] int? categoryId)
        {
            try
            {
                var query = _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Seller)
                    .AsQueryable();

                if (categoryId.HasValue)
                    query = query.Where(p => p.CategoryId == categoryId.Value);

                var entities = await query.ToListAsync();

                var dto = entities.Select(ToResponse).ToList();

                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching products");
                return StatusCode(500, new { message = "Failed to load products" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            try
            {
                var entity = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Seller)
                    .FirstOrDefaultAsync(p => p.ProductId == id);

                if (entity == null)
                    return NotFound();

                var dto = ToResponse(entity);

                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching product {ProductId}", id);
                return StatusCode(500, new { message = "Failed to load product" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new { message = "Product data is required." });

                var entity = new Product
                {
                    SellerId = request.SellerId,
                    CategoryId = request.CategoryId,
                    Name = request.Name,
                    Description = request.Description,
                    Price = request.Price,
                    StockQuantity = request.StockQuantity,
                    ImageUrl = request.ImageUrl,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.Products.AddAsync(entity);
                await _context.SaveChangesAsync();

                var dto = ToResponse(entity);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                return StatusCode(500, new { message = ex.InnerException?.Message ?? ex.Message });
            }
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new { message = "Product data is required." });

                var entity = await _context.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.ProductId == id);

                if (entity == null)
                    return NotFound();

                entity.CategoryId = request.CategoryId;
                entity.Name = request.Name;
                entity.Description = request.Description;
                entity.Price = request.Price;
                entity.StockQuantity = request.StockQuantity;
                entity.ImageUrl = request.ImageUrl;
                await _context.SaveChangesAsync();

                var dto = ToResponse(entity);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product {ProductId}", id);
                return StatusCode(500, new { message = ex.InnerException?.Message ?? ex.Message });
            }
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var entity = await _context.Products.FindAsync(id);
                if (entity == null)
                    return NotFound();

                _context.Products.Remove(entity);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product {ProductId}", id);
                return StatusCode(500, new { message = "Failed to delete product" });
            }
        }

        private static ProductResponse ToResponse(Product product) => new()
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
}
