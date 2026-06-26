// Controllers/CashController.cs
using InventoryAPI.Data;
using InventoryAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CashController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CashController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/cash
        [HttpGet]
        public IActionResult GetCash()
        {
            var cash = _context.Cash.FirstOrDefault();
            if (cash == null)
            {
                // Optionally create a record if none exists
                cash = new Cash { Balance = 0, Description = "Initial balance" };
                _context.Cash.Add(cash);
                _context.SaveChanges();
            }
            return Ok(cash);
        }
    }
}
