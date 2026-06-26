using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.Models;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankTransfersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BankTransfersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/banktransfers
        [HttpGet]
        public async Task<IActionResult> GetBankTransfers()
        {
            var transfers = await _context.BankTransfers
                .Include(t => t.SourceBank)
                .Include(t => t.DestinationBank)
                .Select(t => new
                {
                    t.Id,
                    t.Amount,
                    t.Date,
                    t.Notes,
                    SourceBankName = t.SourceBank != null ? t.SourceBank.BankName : (t.IsCashDeposit ? "Cash" : "-"),
                    DestinationBankName = t.DestinationBank != null ? t.DestinationBank.BankName : (t.IsCashDeposit ? "Bank" : "-"),
                    t.IsCashDeposit
                })
                .ToListAsync();

            return Ok(transfers);
        }

        // ✅ GET: api/banktransfers/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetBankTransfer(int id)
        {
            var transfer = await _context.BankTransfers
                .Include(t => t.SourceBank)
                .Include(t => t.DestinationBank)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transfer == null)
                return NotFound("Bank transfer not found.");

            return Ok(new
            {
                transfer.Id,
                transfer.Amount,
                transfer.Date,
                transfer.Notes,
                SourceBankName = transfer.SourceBank?.BankName ?? (transfer.IsCashDeposit ? "Cash" : "-"),
                DestinationBankName = transfer.DestinationBank?.BankName ?? (transfer.IsCashDeposit ? "Bank" : "-"),
                transfer.IsCashDeposit
            });
        }

        // ✅ POST: api/banktransfers
        [HttpPost]
        public async Task<IActionResult> CreateBankTransfer([FromBody] BankTransferDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (dto.Amount <= 0) return BadRequest("Amount must be greater than zero.");

            BankAccount? source = null;
            BankAccount? destination = null;

            // Fetch source and destination
            if (dto.SourceBankId.HasValue)
            {
                source = await _context.BankAccounts.FindAsync(dto.SourceBankId.Value);
                if (source == null) return NotFound("Source bank not found.");
            }

            if (dto.DestinationBankId.HasValue)
            {
                destination = await _context.BankAccounts.FindAsync(dto.DestinationBankId.Value);
                if (destination == null) return NotFound("Destination bank not found.");
            }

            // Handle cash deposits
            if (dto.IsCashDeposit)
            {
                // Deduct from cash balance
                var cash = await _context.Cash.FirstOrDefaultAsync();
                if (cash == null)
                {
                    cash = new Cash { Balance = 0m, Description = "Store Cash Balance" };
                    _context.Cash.Add(cash);
                    await _context.SaveChangesAsync();
                }

                if (cash.Balance < dto.Amount)
                    return BadRequest("Insufficient cash balance.");

                cash.Balance -= dto.Amount;

                if (destination != null)
                    destination.Balance += dto.Amount;
            }
            else
            {
                // Regular bank-to-bank transfer or withdrawal
                if (source != null)
                {
                    if (source.Balance < dto.Amount)
                        return BadRequest("Insufficient source bank balance.");
                    source.Balance -= dto.Amount;
                }

                if (destination != null)
                {
                    destination.Balance += dto.Amount;
                }
            }

            // Create transfer record
            var transfer = new BankTransfer
            {
                SourceBankId = dto.SourceBankId,
                DestinationBankId = dto.DestinationBankId,
                Amount = dto.Amount,
                Notes = dto.Notes,
                IsCashDeposit = dto.IsCashDeposit,
                Date = DateTime.UtcNow
            };

            _context.BankTransfers.Add(transfer);

            // Save everything in a single transaction
            await _context.SaveChangesAsync();

            return Ok(new
            {
                transfer.Id,
                transfer.Amount,
                transfer.Date,
                transfer.Notes,
                SourceBankName = source?.BankName ?? (transfer.IsCashDeposit ? "Cash" : "-"),
                DestinationBankName = destination?.BankName ?? (transfer.IsCashDeposit ? "Bank" : "-"),
                transfer.IsCashDeposit
            });
        }
    }

    // ✅ DTO for transfer input
    public class BankTransferDto
    {
        public int? SourceBankId { get; set; }
        public int? DestinationBankId { get; set; }
        public decimal Amount { get; set; }
        public bool IsCashDeposit { get; set; }
        public string? Notes { get; set; }
    }
}
