using Ecom.Models.DTOs.OrderItemDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemController : ControllerBase
    {
        private readonly IOrderItemService _orderItemService;
        public OrderItemController(IOrderItemService orderItemService)
        {
            _orderItemService = orderItemService;
        }

        [HttpGet]
        public async Task<IActionResult> Getall()
        {
            var orderItems = await _orderItemService.GetAllAsync();
            return Ok(orderItems);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var orderItem = await _orderItemService.GetByIdAsync(id);
            if (orderItem == null)
                return NotFound(new { Message = "OrderItem not found" });
            return Ok(orderItem);
        }
        [HttpPost]
        public async Task<IActionResult> Create(OrderItemCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var N_orderItem = await _orderItemService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = N_orderItem.Id }, N_orderItem);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, OrderItemUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var updatedOrderItem = await _orderItemService.UpdateAsync(id, dto);
            if (updatedOrderItem == null)
                return NotFound(new { Message = "OrderItem not found" });
            return Ok(updatedOrderItem);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _orderItemService.DeleteAsync(id);
            if (!result)
                return NotFound(new { Message = "OrderItem not found" });
            return Ok(new { Message = "OrderItem deleted successfully" });
        }

    }
}
