using InventoryAPI.Data;
using InventoryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetProducts()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.Stock,
                    p.CategoryId,
                    CategoryName = p.Category!.Name,
                    p.SupplierId,
                    SupplierName = p.Supplier!.Name
                })
                .ToListAsync();

            return Ok(products);
        }

        // ✅ GET: api/products/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<object>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.Stock,
                    p.CategoryId,
                    CategoryName = p.Category!.Name,
                    p.SupplierId,
                    SupplierName = p.Supplier!.Name
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound(new { message = $"Product with ID {id} not found." });

            return Ok(product);
        }

        // ✅ POST: api/products
        [HttpPost]
        public async Task<ActionResult<object>> CreateProduct([FromBody] Product product)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Validate Category
            if (!await _context.Categories.AnyAsync(c => c.Id == product.CategoryId))
                return BadRequest(new { message = $"Category with ID {product.CategoryId} does not exist." });

            // Validate Supplier
            if (!await _context.Suppliers.AnyAsync(s => s.Id == product.SupplierId))
                return BadRequest(new { message = $"Supplier with ID {product.SupplierId} does not exist." });

            try
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error saving product.", error = ex.Message });
            }

            return await GetProduct(product.Id);
        }

        // ✅ PUT: api/products/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult<object>> UpdateProduct(int id, [FromBody] Product product)
        {
            if (id != product.Id) return BadRequest(new { message = "Mismatched product ID." });
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Validate Category
            if (!await _context.Categories.AnyAsync(c => c.Id == product.CategoryId))
                return BadRequest(new { message = $"Category with ID {product.CategoryId} does not exist." });

            // Validate Supplier
            if (!await _context.Suppliers.AnyAsync(s => s.Id == product.SupplierId))
                return BadRequest(new { message = $"Supplier with ID {product.SupplierId} does not exist." });

            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null) return NotFound(new { message = $"Product with ID {id} not found." });

            // Update fields
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.SupplierId = product.SupplierId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating product.", error = ex.Message });
            }

            return await GetProduct(id);
        }

        // ✅ DELETE: api/products/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = $"Product with ID {id} not found." });

            _context.Products.Remove(product);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting product.", error = ex.Message });
            }

            return NoContent();
        }
    }
}
