using Ecom.Models.DTOs.CouponDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponService : ControllerBase
    {
        private readonly ICouponService _couponService;
        public CouponService(ICouponService couponService)
        {
            _couponService = couponService;

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var coupons = await _couponService.GetAllAsync();
            return Ok(coupons);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var coupon = await _couponService.GetByIdAsync(id);
            if (coupon == null)
                return NotFound(new { Message = "Coupon not found" });
            return Ok(coupon);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CouponCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(e => e.ErrorMessage)
                });

            var newCoupon = await _couponService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = newCoupon.Id }, newCoupon);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CouponUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var updatedCoupon = await _couponService.UpdateAsync(id, dto);
            if (updatedCoupon == null)
                return NotFound(new { Message = "Coupon not found" });
            return Ok(updatedCoupon);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _couponService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { Message = "Coupon not found" });
            return Ok(new { Message = "Coupon deleted successfully" });
        }
        
        [HttpGet("ByCode/{code}")]
        public async Task<IActionResult> GetByCode([FromBody] string code)
        {
            var coupon = await _couponService.GetByCodeAsync(code);
            if (coupon == null)
                return NotFound(new { Message = "Coupon not found" });
            return Ok(coupon);
        }
    }
}
