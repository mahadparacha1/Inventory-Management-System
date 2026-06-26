using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryAPI.Models;
using InventoryAPI.Data;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LedgerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LedgerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= DTOs =================
        public class ExpenseDto
        {
            public int Id { get; set; }
            public string Category { get; set; } = string.Empty;
            public decimal Amount { get; set; }
            public DateTime Date { get; set; }
            public string? Description { get; set; }
            public string Source { get; set; } = "Cash"; // Cash or Bank
            public int? BankAccountId { get; set; }
        }

        public class LedgerSummaryDto
        {
            public decimal TotalIncome { get; set; }
            public decimal TotalExpenses { get; set; }
            public decimal Balance { get; set; }
        }

        private static ExpenseDto ToDto(Expense e) => new ExpenseDto
        {
            Id = e.Id,
            Category = e.Category,
            Amount = e.Amount,
            Date = e.Date,
            Description = e.Description,
            Source = e.Source,
            BankAccountId = e.BankAccountId
        };

        // ➕ Add Expense
        [HttpPost("expenses")]
public async Task<IActionResult> AddExpense([FromBody] Expense expense)
{
    if (!ModelState.IsValid)
    {
        var errors = ModelState
            .Where(kvp => kvp.Value.Errors.Count > 0)
            .Select(kvp => new
            {
                Field = kvp.Key,
                Errors = kvp.Value.Errors.Select(e => e.ErrorMessage)
            });

        return BadRequest(new
        {
            message = "Validation failed",
            errors
        });
    }

    // 🔽 Deduct from cash or bank balance depending on payment method
    if (expense.Source == "Cash")
    {
        var cash = await _context.Cash.FirstOrDefaultAsync();
        if (cash == null || cash.Balance < expense.Amount)
            return BadRequest(new { message = "Insufficient cash balance." });

        cash.Balance -= expense.Amount;
        _context.Cash.Update(cash);
    }
    else if (expense.Source == "Bank")
    {
        if (expense.BankAccountId == null)
            return BadRequest(new { message = "Bank account must be selected for bank payments." });

        var bank = await _context.BankAccounts.FirstOrDefaultAsync(b => b.Id == expense.BankAccountId);
        if (bank == null || bank.Balance < expense.Amount)
            return BadRequest(new { message = "Invalid or insufficient bank balance." });

        bank.Balance -= expense.Amount;
        _context.BankAccounts.Update(bank);
    }

    _context.Expenses.Add(expense);
    await _context.SaveChangesAsync();

    return Ok(expense);
}

        // 📋 Get Expenses
        [HttpGet("expenses")]
        public async Task<IActionResult> GetExpenses([FromQuery] DateTime? start, [FromQuery] DateTime? end)
        {
            var query = _context.Expenses.AsQueryable();
            if (start.HasValue) query = query.Where(e => e.Date >= start.Value);
            if (end.HasValue) query = query.Where(e => e.Date <= end.Value);

            var expenses = await query.OrderByDescending(e => e.Date).ToListAsync();
            return Ok(expenses.Select(ToDto));
        }

        // 📊 Ledger Summary
        [HttpGet("summary")]
        public async Task<IActionResult> GetLedgerSummary()
        {
            var totalIncome = await _context.Orders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
            var totalExpenses = await _context.Expenses.SumAsync(e => (decimal?)e.Amount) ?? 0m;

            var cashBalance = await _context.Cash.SumAsync(c => (decimal?)c.Balance) ?? 0m;
            var bankBalance = await _context.BankAccounts.SumAsync(b => (decimal?)b.Balance) ?? 0m;

            var summary = new LedgerSummaryDto
            {
                TotalIncome = totalIncome,
                TotalExpenses = totalExpenses,
                Balance = cashBalance + bankBalance + totalIncome - totalExpenses
            };

            return Ok(summary);
        }

        // ✏️ Update Expense
        [HttpPut("expenses/{id}")]
        public async Task<IActionResult> UpdateExpense(int id, [FromBody] ExpenseDto dto)
        {
            if (id != dto.Id) return BadRequest("Mismatched expense ID.");

            var existing = await _context.Expenses.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (existing == null) return NotFound();

            // Reverse old effect
            if (existing.Source == "Cash")
            {
                var cash = await _context.Cash.FirstOrDefaultAsync();
                if (cash != null) cash.Balance += existing.Amount;
            }
            else if (existing.Source == "Bank" && existing.BankAccountId != null)
            {
                var oldBank = await _context.BankAccounts.FirstOrDefaultAsync(b => b.Id == existing.BankAccountId);
                if (oldBank != null) oldBank.Balance += existing.Amount;
            }

            // Apply new expense
            if (dto.Source == "Cash")
            {
                var cash = await _context.Cash.FirstOrDefaultAsync();
                if (cash == null || cash.Balance < dto.Amount)
                    return BadRequest("Insufficient cash balance.");
                cash.Balance -= dto.Amount;
            }
            else if (dto.Source == "Bank" && dto.BankAccountId != null)
            {
                var newBank = await _context.BankAccounts.FirstOrDefaultAsync(b => b.Id == dto.BankAccountId);
                if (newBank == null || newBank.Balance < dto.Amount)
                    return BadRequest("Invalid or insufficient bank balance.");
                newBank.Balance -= dto.Amount;
            }

            var updated = new Expense
            {
                Id = dto.Id,
                Category = dto.Category,
                Amount = dto.Amount,
                Date = dto.Date,
                Description = dto.Description,
                Source = dto.Source,
                BankAccountId = dto.BankAccountId
            };

            _context.Expenses.Update(updated);
            await _context.SaveChangesAsync();

            return Ok(ToDto(updated));
        }

        // 🗑 Delete Expense
        [HttpDelete("expenses/{id}")]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense == null) return NotFound();

            if (expense.Source == "Cash")
            {
                var cash = await _context.Cash.FirstOrDefaultAsync();
                if (cash != null) cash.Balance += expense.Amount;
            }
            else if (expense.Source == "Bank" && expense.BankAccountId != null)
            {
                var bank = await _context.BankAccounts.FirstOrDefaultAsync(b => b.Id == expense.BankAccountId);
                if (bank != null) bank.Balance += expense.Amount;
            }

            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
