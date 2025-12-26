using Ecom.Models.DTOs.CartItemDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemController : ControllerBase
    {
        private readonly ICartItemService _cartItemService;
        public CartItemController(ICartItemService cartItemService)
        {
            _cartItemService = cartItemService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cartItems = await _cartItemService.GetAllAsync();
            return Ok(cartItems);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cartItem = await _cartItemService.GetByIdAsync(id);
            if (cartItem == null)
                return NotFound(new { Message = "CartItem not found" });
            return Ok(cartItem);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CartItemCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var newCartItem = await _cartItemService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = newCartItem.Id }, newCartItem);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CartItemUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var updatedCartItem = await _cartItemService.UpdateAsync(id, dto);

            if (updatedCartItem == null)
                return NotFound(new { Message = "CartItem not found" });

            return Ok(updatedCartItem);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _cartItemService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { Message = "CartItem not found" });

            return Ok(new { Message = "CartItem deleted successfully" });
        }
    }
}
