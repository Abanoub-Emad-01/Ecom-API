using Ecom.Models.DTOs.AddressDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;
        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var addresses = await _addressService.GetAllAsync();
            return Ok(addresses);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var address = await _addressService.GetByIdAsync(id);
            if (address == null)
                return NotFound(new { Message = "Address not found" });
            return Ok(address);
        }
        [HttpPost]
        public async Task<IActionResult> Create(AddressCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var N_address = await _addressService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = N_address.Id }, N_address);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AddressUpdateDTO dto)
        {
            var updatedAddress = await _addressService.UpdateAsync(id, dto);
            if (updatedAddress == null)
                return NotFound(new { Message = "Address not found" });
            return Ok(updatedAddress);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _addressService.DeleteAsync(id);
            if (!result)
                return NotFound(new { Message = "Address not found" });
            return Ok(new { Message = "Address deleted successfully" });
        }
    }
}
