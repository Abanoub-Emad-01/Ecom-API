using Ecom.Models.DTOs.ProductDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> Getall()
        {
            var products = await _productService.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
                return NotFound(new { Message = "Product not found" });

            return Ok(product);




        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var N_product = await _productService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = N_product.Id }, N_product);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage)
                });

            var updatedProduct = await _productService.UpdateAsync(id, dto);

            if (updatedProduct == null)
                return NotFound(new { Message = "Product not found" });

            return Ok(updatedProduct);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { Message = "Product not found" });

            return Ok(new { Message = "Product deleted successfully" });
        }

    }
}