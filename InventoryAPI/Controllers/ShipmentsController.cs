using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.Models;
using InventoryAPI.Dtos.Shipments;
using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShipmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ShipmentsController> _logger;

        public ShipmentsController(ApplicationDbContext context, ILogger<ShipmentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShipmentDto>>> GetShipments()
        {
            try
            {
                var shipments = await _context.Shipments
                    .Include(s => s.Product)
                    .Include(s => s.Category)
                    .Include(s => s.Supplier)
                    .Include(s => s.ShipmentCosts)
                    .Select(s => new ShipmentDto
                    {
                        Id = s.Id,
                        ContainerNumber = s.ContainerNumber,
                        ProductName = s.Product.Name,
                        CategoryName = s.Category.Name,
                        SupplierName = s.Supplier.Name,
                        Quantity = s.Quantity,
                        Price = s.Price,
                        ShipmentDate = s.ShipmentDate
                    })
                    .ToListAsync();

                return Ok(shipments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving shipments");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPost]
        public async Task<ActionResult<object>> CreateShipment([FromBody] CreateShipmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Validate foreign keys
                var product = await _context.Products.FindAsync(dto.ProductId);
                if (product == null)
                    return BadRequest(new { message = $"Product {dto.ProductId} not found." });

                var category = await _context.Categories.FindAsync(dto.CategoryId);
                if (category == null)
                    return BadRequest(new { message = $"Category {dto.CategoryId} not found." });

                var supplier = await _context.Suppliers.FindAsync(dto.SupplierId);
                if (supplier == null)
                    return BadRequest(new { message = $"Supplier {dto.SupplierId} not found." });

                var shipment = new Shipment
                {
                    ContainerNumber = dto.ContainerNumber.Trim(),
                    ShipmentDate = dto.ShipmentDate,
                    CategoryId = dto.CategoryId,
                    SupplierId = dto.SupplierId,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    Price = dto.Price
                };

                _context.Shipments.Add(shipment);
                product.Stock += dto.Quantity;
                product.Price = dto.Price;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Shipment {ShipmentId} created successfully", shipment.Id);

                return Ok(new
                {
                    shipment.Id,
                    UpdatedStock = product.Stock,
                    UpdatedPrice = product.Price
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error creating shipment");
                return StatusCode(500, new { message = "Failed to create shipment" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShipment(int id, [FromBody] UpdateShipmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var shipment = await _context.Shipments
                    .Include(s => s.Product)
                    .FirstOrDefaultAsync(s => s.Id == id);
                
                if (shipment == null)
                    return NotFound(new { message = "Shipment not found" });

                // Validate foreign keys
                var product = await _context.Products.FindAsync(dto.ProductId);
                if (product == null)
                    return BadRequest(new { message = $"Product {dto.ProductId} not found." });

                var category = await _context.Categories.FindAsync(dto.CategoryId);
                if (category == null)
                    return BadRequest(new { message = $"Category {dto.CategoryId} not found." });

                var supplier = await _context.Suppliers.FindAsync(dto.SupplierId);
                if (supplier == null)
                    return BadRequest(new { message = $"Supplier {dto.SupplierId} not found." });

                // Adjust stock if quantity or product changed
                if (shipment.ProductId != dto.ProductId || shipment.Quantity != dto.Quantity)
                {
                    // Revert old stock
                    if (shipment.Product != null)
                        shipment.Product.Stock -= shipment.Quantity;
                    
                    // Add new stock
                    product.Stock += dto.Quantity;
                }

                shipment.ContainerNumber = dto.ContainerNumber.Trim();
                shipment.ProductId = dto.ProductId;
                shipment.CategoryId = dto.CategoryId;
                shipment.SupplierId = dto.SupplierId;
                shipment.Quantity = dto.Quantity;
                shipment.Price = dto.Price;
                shipment.ShipmentDate = dto.ShipmentDate;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Shipment {ShipmentId} updated successfully", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error updating shipment {ShipmentId}", id);
                return StatusCode(500, new { message = "Failed to update shipment" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShipment(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var shipment = await _context.Shipments
                    .Include(s => s.Product)
                    .FirstOrDefaultAsync(s => s.Id == id);
                
                if (shipment == null)
                    return NotFound(new { message = "Shipment not found" });

                // Revert stock and delete shipment
                shipment.Product.Stock -= shipment.Quantity;
                _context.Shipments.Remove(shipment);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Shipment {ShipmentId} deleted successfully", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error deleting shipment {ShipmentId}", id);
                return StatusCode(500, new { message = "Failed to delete shipment" });
            }
        }

        [HttpGet("{shipmentId}/costs")]
        public async Task<IActionResult> GetShipmentCosts(int shipmentId)
        {
            try
            {
                var shipmentExists = await _context.Shipments
                    .AnyAsync(s => s.Id == shipmentId);
                
                if (!shipmentExists)
                    return NotFound(new { message = "Shipment not found." });

                var costs = await _context.ShipmentCosts
                    .Where(c => c.ShipmentId == shipmentId)
                    .OrderByDescending(c => c.Date)
                    .Select(c => new { c.Id, c.Description, Cost = c.Cost, c.Date })
                    .ToListAsync();

                return Ok(costs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving costs for shipment {ShipmentId}", shipmentId);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPost("{shipmentId}/costs")]
        public async Task<IActionResult> AddShipmentCost(int shipmentId, [FromBody] ShipmentCostDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var shipment = await _context.Shipments
                    .Include(s => s.Product)
                    .Include(s => s.ShipmentCosts)
                    .FirstOrDefaultAsync(s => s.Id == shipmentId);
                
                if (shipment == null)
                    return NotFound(new { message = "Shipment not found." });

                var cost = new ShipmentCost
                {
                    ShipmentId = shipmentId,
                    Description = dto.Description.Trim(),
                    Cost = dto.Cost,
                    Date = dto.Date
                };

                _context.ShipmentCosts.Add(cost);

                // Calculate total additional costs including the new one
                var totalAdditionalCosts = shipment.ShipmentCosts.Sum(c => c.Cost) + dto.Cost;
                
                // Calculate landed cost per unit (original price + additional costs per unit)
                var additionalCostPerUnit = totalAdditionalCosts / shipment.Quantity;
                var newLandedCost = shipment.Price + additionalCostPerUnit;

                // Update product price with landed cost
                if (shipment.Product != null)
                {
                    shipment.Product.Price = newLandedCost;
                    _logger.LogInformation("Updated product {ProductId} price from {OldPrice} to {NewPrice}", 
                        shipment.Product.Id, shipment.Product.Price, newLandedCost);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Added cost to shipment {ShipmentId} and updated product price to {NewPrice}", 
                    shipmentId, newLandedCost);

                return Ok(new { 
                    cost.Id, 
                    cost.Description, 
                    Cost = cost.Cost, 
                    cost.Date,
                    TotalAdditionalCosts = totalAdditionalCosts,
                    AdditionalCostPerUnit = additionalCostPerUnit,
                    NewProductPrice = newLandedCost
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error adding cost to shipment {ShipmentId}", shipmentId);
                return StatusCode(500, new { message = "Failed to add cost" });
            }
        }

        [HttpDelete("costs/{id}")]
        public async Task<IActionResult> DeleteShipmentCost(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var cost = await _context.ShipmentCosts
                    .Include(c => c.Shipment)
                    .ThenInclude(s => s.Product)
                    .Include(c => c.Shipment.ShipmentCosts)
                    .FirstOrDefaultAsync(c => c.Id == id);
                
                if (cost == null)
                    return NotFound(new { message = "Cost not found." });

                // Remove the cost
                _context.ShipmentCosts.Remove(cost);

                // Recalculate product price without this cost
                var shipment = cost.Shipment;
                var remainingCosts = shipment.ShipmentCosts
                    .Where(c => c.Id != id)
                    .Sum(c => c.Cost);
                
                var additionalCostPerUnit = remainingCosts / shipment.Quantity;
                var newLandedCost = shipment.Price + additionalCostPerUnit;

                // Update product price
                if (shipment.Product != null)
                {
                    shipment.Product.Price = newLandedCost;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Deleted cost {CostId} and updated product price to {NewPrice}", 
                    id, newLandedCost);

                return NoContent();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error deleting cost {CostId}", id);
                return StatusCode(500, new { message = "Failed to delete cost" });
            }
        }

        [HttpGet("{shipmentId}/debug")]
        public async Task<IActionResult> DebugShipment(int shipmentId)
        {
            try
            {
                var shipment = await _context.Shipments
                    .Include(s => s.Product)
                    .Include(s => s.ShipmentCosts)
                    .FirstOrDefaultAsync(s => s.Id == shipmentId);
                
                if (shipment == null)
                    return NotFound(new { message = "Shipment not found." });

                var totalCosts = shipment.ShipmentCosts.Sum(c => c.Cost);
                var costPerUnit = totalCosts / shipment.Quantity;
                var calculatedLandedCost = shipment.Price + costPerUnit;

                return Ok(new
                {
                    ShipmentId = shipment.Id,
                    OriginalPrice = shipment.Price,
                    Quantity = shipment.Quantity,
                    TotalAdditionalCosts = totalCosts,
                    CostPerUnit = costPerUnit,
                    CalculatedLandedCost = calculatedLandedCost,
                    CurrentProductPrice = shipment.Product?.Price ?? 0,
                    ProductId = shipment.Product?.Id,
                    Costs = shipment.ShipmentCosts.Select(c => new { c.Id, c.Description, c.Cost, c.Date })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error debugging shipment {ShipmentId}", shipmentId);
                return StatusCode(500, new { message = "Failed to debug shipment" });
            }
        }

        [HttpGet("{shipmentId}/recalculate")]
        public async Task<IActionResult> RecalculateLandedCost(int shipmentId)
        {
            try
            {
                var shipment = await _context.Shipments
                    .Include(s => s.Product)
                    .Include(s => s.ShipmentCosts)
                    .FirstOrDefaultAsync(s => s.Id == shipmentId);
                
                if (shipment == null)
                    return NotFound(new { message = "Shipment not found." });

                var totalAdditionalCosts = shipment.ShipmentCosts.Sum(c => c.Cost);
                if (shipment.Quantity == 0)
                    return BadRequest(new { message = "Shipment quantity cannot be zero." });

                var additionalCostPerUnit = totalAdditionalCosts / shipment.Quantity;
                var landedCost = shipment.Price + additionalCostPerUnit;

                return Ok(new
                {
                    OriginalPrice = shipment.Price,
                    TotalAdditionalCosts = totalAdditionalCosts,
                    AdditionalCostPerUnit = additionalCostPerUnit,
                    LandedCostPerUnit = landedCost,
                    CurrentProductPrice = shipment.Product?.Price ?? 0,
                    Quantity = shipment.Quantity
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recalculating landed cost for shipment {ShipmentId}", shipmentId);
                return StatusCode(500, new { message = "Failed to recalculate cost" });
            }
        }
    }
}
