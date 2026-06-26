using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.Models;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CreditorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public CreditorsController(ApplicationDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Creditor>>> GetAll()
            => Ok(await _context.Creditors.ToListAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<Creditor>> Get(int id)
        {
            var creditor = await _context.Creditors.FindAsync(id);
            return creditor == null ? NotFound() : Ok(creditor);
        }

        [HttpPost]
        public async Task<ActionResult<Creditor>> Create(Creditor creditor)
        {
            _context.Creditors.Add(creditor);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = creditor.Id }, creditor);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Creditor updated)
        {
            if (id != updated.Id) return BadRequest();
            var creditor = await _context.Creditors.FindAsync(id);
            if (creditor == null) return NotFound();

            creditor.Name = updated.Name;
            creditor.Contact = updated.Contact;
            creditor.OutstandingBalance = updated.OutstandingBalance;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var creditor = await _context.Creditors.FindAsync(id);
            if (creditor == null) return NotFound();
            _context.Creditors.Remove(creditor);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
