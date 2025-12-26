using Ecom.Models.DTOs.CartDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cart = await _cartService.GetByIdAsync(id);
            if (cart == null)
                return NotFound(new { Message = "Cart not found" });
            return Ok(cart);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CartCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });

            var N_cart = await _cartService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = N_cart.Id }, N_cart);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CartUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                });

            var updatedCart = await _cartService.UpdateAsync(id, dto);

            if (updatedCart == null)
                return NotFound(new { Message = "Cart not found" });

            return Ok(updatedCart);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _cartService.DeleteById(id);

            if (!result)
                return NotFound(new { Message = "Cart not found" });

            return Ok(new { Message = "Cart deleted successfully" });
        }

    }
}
