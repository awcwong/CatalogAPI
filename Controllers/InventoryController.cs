using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CatalogAPI.Data;
using CatalogAPI.DTOs;
using CatalogAPI.Models;

namespace CatalogAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly CatalogDbContext _context;

        public InventoryController(CatalogDbContext context)
        {
            _context = context;
        }

        [HttpGet("{sku}")]
        public async Task<ActionResult<InventoryDto>> GetInventory(string sku)
        {
            var inventory = await _context.Inventory.FirstOrDefaultAsync(i => i.Sku == sku);

            if (inventory == null)
            {
                return NotFound();
            }

            var inventoryDto = new InventoryDto
            {
                Sku = inventory.Sku,
                Quantity = inventory.Quantity
            };

            return Ok(inventoryDto);
        }

        [HttpPut("{sku}")]
        public async Task<IActionResult> UpdateInventory(string sku, UpdateInventoryRequest request)
        {
            var inventory = await _context.Inventory.FirstOrDefaultAsync(i => i.Sku == sku);

            if (inventory == null)
            {
                return NotFound();
            }

            inventory.Quantity = request.Quantity;
            
            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, "Error updating inventory");
            }
        }

        [HttpPost("{sku}/reserve")]
        public async Task<IActionResult> ReserveInventory(string sku, [FromBody] int quantity)
        {
            var inventory = await _context.Inventory.FirstOrDefaultAsync(i => i.Sku == sku);

            if (inventory == null)
            {
                return NotFound();
            }

            if (inventory.Quantity < quantity)
            {
                return BadRequest("Insufficient inventory");
            }

            inventory.Quantity -= quantity;
            
            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { RemainingQuantity = inventory.Quantity });
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, "Error reserving inventory");
            }
        }
    }
}