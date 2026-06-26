using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using InventoryAPI.Data;
using InventoryAPI.Models;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(ApplicationDbContext context, ILogger<OrdersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // --- DTOs ---
        public class OrderItemDto
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
        }

        public class CreateOrderDto
        {
            public string PaymentMethod { get; set; } = ""; // "Cash" | "Bank" | "Credit"
            public int? BankAccountId { get; set; }
            public int? CreditorId { get; set; }
            public List<OrderItemDto> Items { get; set; } = new();
            public string? Notes { get; set; }
        }

        // --- GET: api/orders with optional filters ---
        [HttpGet]
        public async Task<IActionResult> GetOrders(
            [FromQuery] string? paymentMethod,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var query = _context.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .Include(o => o.BankAccount)
                .Include(o => o.Creditor)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(paymentMethod))
                query = query.Where(o => o.PaymentMethod == paymentMethod);

            if (startDate.HasValue)
                query = query.Where(o => o.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(o => o.Date <= endDate.Value);

            var orders = await query
                .OrderByDescending(o => o.Date)
                .Select(o => new
                {
                    o.Id,
                    o.Date,
                    o.PaymentMethod,
                    o.TotalAmount,
                    BankName = o.BankAccount != null ? o.BankAccount.BankName : null,
                    CreditorName = o.Creditor != null ? o.Creditor.Name : null,
                    Items = o.Items.Select(i => new
                    {
                        i.ProductId,
                        ProductName = i.Product.Name,
                        i.Quantity,
                        i.Price
                    })
                })
                .ToListAsync();

            return Ok(orders);
        }

        // --- POST: api/orders ---
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (dto.Items == null || !dto.Items.Any())
                return BadRequest("Order must include at least one item.");

            if (dto.Items.Any(i => i.Quantity <= 0 || i.Price <= 0))
                return BadRequest("Quantity and Price must be greater than zero.");

            // Normalize payment method
            var paymentMethod = dto.PaymentMethod.Trim().ToLower();

            // Calculate total
            decimal totalAmount = dto.Items.Sum(i => i.Price * i.Quantity);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // --- Deduct stock ---
                foreach (var item in dto.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                        return NotFound($"Product {item.ProductId} not found.");

                    if (product.Stock < item.Quantity)
                        return BadRequest($"Insufficient stock for {product.Name}.");

                    product.Stock -= item.Quantity;
                    _context.Products.Update(product);
                }

                // --- Handle Payment Methods ---
                if (paymentMethod == "cash")
                {
                    var cash = await _context.Cash.FirstOrDefaultAsync();
                    if (cash == null)
                    {
                        cash = new Cash { Balance = 0m, Description = "Store Cash Balance" };
                        _context.Cash.Add(cash);
                    }
                    cash.Balance += totalAmount;
                }
                else if (paymentMethod == "bank")
                {
                    if (!dto.BankAccountId.HasValue)
                        return BadRequest("BankAccountId is required for bank payments.");
                    var bank = await _context.BankAccounts.FindAsync(dto.BankAccountId.Value);
                    if (bank == null) return NotFound("Bank account not found.");
                    bank.Balance += totalAmount;
                }
                else if (paymentMethod == "credit")
                {
                    if (!dto.CreditorId.HasValue)
                        return BadRequest("CreditorId is required for credit payments.");
                    var creditor = await _context.Creditors.FindAsync(dto.CreditorId.Value);
                    if (creditor == null) return NotFound("Creditor not found.");
                    creditor.OutstandingBalance += totalAmount;
                }
                else
                {
                    return BadRequest("Invalid payment method.");
                }

                // --- Create Order ---
                var order = new Order
                {
                    PaymentMethod = dto.PaymentMethod,
                    BankAccountId = dto.BankAccountId,
                    CreditorId = dto.CreditorId,
                    TotalAmount = totalAmount,
                    Date = DateTime.UtcNow,
                    Notes = dto.Notes,
                    Items = dto.Items.Select(i => new OrderItem
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        Price = i.Price
                    }).ToList()
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Order {OrderId} created with total {TotalAmount}", order.Id, order.TotalAmount);

                return Ok(new { order.Id, order.TotalAmount, order.PaymentMethod });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error creating order");
                return StatusCode(500, "An unexpected error occurred while creating the order.");
            }
        }
    }
}
