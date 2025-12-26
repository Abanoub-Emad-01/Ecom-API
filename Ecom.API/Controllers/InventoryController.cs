using Ecom.Models.DTOs.InventoryDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var inventories = await _inventoryService.GetAllAsync();
            return Ok(inventories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var inventory = await _inventoryService.GetByIdAsync(id);

            if (inventory == null)
                return NotFound($"Inventory With ID {id} IS Not Found");

            return Ok(inventory);
        }

        [HttpGet("ByProduct/{productId}")]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            var inventories = await _inventoryService.GetByProductIdAsync(productId);
            if (inventories == null)
                return NotFound($"Inventory With Product ID {productId} IS Not Found");

            return Ok(inventories);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InventoryCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var createdInventory = await _inventoryService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = createdInventory.Id }, createdInventory);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] InventoryUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var updatedInventory = await _inventoryService.UpdateAsync(id, dto);

            if (updatedInventory == null)
                return NotFound(new { Message = $"Inventory With ID {id} IS Not Found" });

            return Ok(updatedInventory);
        }



    }
}
