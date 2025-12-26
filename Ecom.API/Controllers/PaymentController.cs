using Ecom.Models.DTOs.PaymentDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var payments = await _paymentService.GetAllAsync();
            return Ok(payments);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var payment = await _paymentService.GetByIdAsync(id);
            if (payment == null)
                return NotFound(new { Message = "Payment not found" });
            return Ok(payment);
        }
        [HttpPost]
        public async Task<IActionResult> Create(PaymentCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var newPayment = await _paymentService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = newPayment.Id }, newPayment);

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PaymentUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var updatedPayment = await _paymentService.UpdateAsync(id, dto);
            if (updatedPayment == null)
                return NotFound(new { Message = "Payment not found" });
            return Ok(updatedPayment);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _paymentService.DeleteAsync(id);
            if (!isDeleted)
                return NotFound(new { Message = "Payment not found" });
            return Ok(new { Message = "Payment deleted successfully" });
        }

    }
}
