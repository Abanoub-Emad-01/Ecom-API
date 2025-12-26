using Ecom.Models.DTOs.ReviewDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reviews = await _reviewService.GetAllAsync();
            return Ok(reviews);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var reviews = await _reviewService.GetByIdAsync(id);
            if (reviews == null)
                return NotFound($"Review With ID {id} IS Not Found");

            return Ok(reviews);
        }

        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            var reviews = await _reviewService.GetByProductIdAsync(productId);
            if (reviews == null)
                return NotFound($"Review With Product ID {productId} IS Not Found");

            return Ok(reviews);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateReviewDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var createdReview = await _reviewService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdReview.Id }, createdReview);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateReviewDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var updatedReview = await _reviewService.UpdateAsync(id, dto);

            if (updatedReview == null)
                return NotFound(new { Message = $"Review With ID {id} IS Not Found" });

            return Ok(updatedReview);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _reviewService.DeleteAsync(id);

            if (!isDeleted)
                return NotFound($"Review With ID {id} IS Not Found");

            return NoContent();
        }

    }
}
