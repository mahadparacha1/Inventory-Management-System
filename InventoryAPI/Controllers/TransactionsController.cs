using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.Models;
using InventoryAPI.Dtos.Transactions;

namespace InventoryAPI.Controllers
{

[Route("api/[controller]")]
[ApiController]
public class TransactionsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public TransactionsController(ApplicationDbContext context)
    {
        _context = context;
    }

[HttpPost]
public async Task<ActionResult<Transaction>> CreateTransaction([FromBody] CreateTransactionDto dto)
{
    var creditor = await _context.Creditors.FindAsync(dto.CreditorId);
    var bank = await _context.BankAccounts.FindAsync(dto.BankAccountId);

    if (creditor == null || bank == null)
        return BadRequest(new { message = "Invalid Creditor or BankAccount ID" });

    // Adjust balances
    creditor.OutstandingBalance -= dto.Amount;
    bank.Balance += dto.Amount;

    var transaction = new Transaction
    {
        CreditorId = dto.CreditorId,
        BankAccountId = dto.BankAccountId,
        Amount = dto.Amount,
        Notes = dto.Notes ?? string.Empty,
        Date = DateTime.UtcNow
    };

    _context.Transactions.Add(transaction);
    await _context.SaveChangesAsync();

    return CreatedAtAction(nameof(GetTransactions), new { id = transaction.Id }, transaction);
}


    [HttpGet]
    public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions()
    {
        return await _context.Transactions
            .Include(t => t.Creditor)
            .Include(t => t.BankAccount)
            .ToListAsync();
    }
}

}

    

