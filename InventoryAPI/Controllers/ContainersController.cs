using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.Models;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContainersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ContainersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Container>>> GetContainers()
        {
            return await _context.Containers
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Container>> GetContainer(int id)
        {
            var container = await _context.Containers
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.ContainerId == id);

            if (container == null) return NotFound();
            return container;
        }

        [HttpPost]
        public async Task<ActionResult<Container>> CreateContainer(Container container)
        {
            _context.Containers.Add(container);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetContainer), new { id = container.ContainerId }, container);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContainer(int id, Container container)
        {
            if (id != container.ContainerId) return BadRequest();
            _context.Entry(container).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContainer(int id)
        {
            var container = await _context.Containers.FindAsync(id);
            if (container == null) return NotFound();
            _context.Containers.Remove(container);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
