using Ecom.Models.DTOs.ProductImageDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductImageController : ControllerBase
    {
        private readonly IProductImageService _productImageService;
        public ProductImageController(IProductImageService productImageService)
        {
            productImageService = _productImageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var images = await _productImageService.GetAllAsync();
            return Ok(images);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var image = await _productImageService.GetByIdAsync(id);

            if (image == null)
                return NotFound($"Product Image With ID {id} Is Not Found.");

            return Ok(image);
        }


        [HttpPost]
        public async Task<IActionResult> Create(ProductImageCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(e => e.ErrorMessage)
                });

            var N_Image = await _productImageService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = N_Image.Id }, N_Image);


        }

        [HttpGet("ByProduct/{productId}")]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            var images = await _productImageService.GetByProductIdAsync(productId);
            return Ok(images);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductImageUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var UpdatedImage = await _productImageService.UpdateAsync(id, dto);

            if (UpdatedImage == null)
                return NotFound($"Product Image With ID {id} Is Not Found");

            return Ok(UpdatedImage);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _productImageService.DeleteAsync(id);

            if (!isDeleted)
                return NotFound($"Product Image with ID {id} not found or already deleted.");

            return Ok($"Product Image with ID {id} deleted successfully.");
        }


    }
}
