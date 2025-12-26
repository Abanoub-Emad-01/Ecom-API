using Ecom.Models.DTOs.CategoryDTOs;
using Ecom.Models.DTOs.ProductVariantDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductVariantController : ControllerBase
    {
        private readonly IProductVariantService _productVariantService;

        public ProductVariantController(IProductVariantService productVariantService)
        {
            _productVariantService = productVariantService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var variants = await _productVariantService.GetAllAsync();
            return Ok(variants);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var variant = await _productVariantService.GetByIdAsync(id);

            if (variant == null)
                return NotFound(new { Message = "Product Variant not found" });

            return Ok(variant);
        }

        [HttpGet("{productId}")]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            var variants = await _productVariantService.GetByProductIdAsync(productId);
            if(variants == null || !variants.Any())
                return NotFound(new { Message = "No Product Variants found for the given Product ID" });

            return Ok(variants);
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVariantDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var createdVariant = await _productVariantService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = createdVariant.Id }, createdVariant);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateProductVariantDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var updatedVariant = await _productVariantService.UpdateAsync(id, dto);

            if (updatedVariant == null)
                return NotFound(new { Message = $"Product Variant with ID {id} not found" });

            return Ok(updatedVariant);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productVariantService.DeleteAsync(id);

            if(!deleted)
                return NotFound(new { Message = $"Product Variant with ID {id} not found" });

            return Ok(new { Message = "Product Variant deleted successfully" });
        }

    }
}