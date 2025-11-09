using Ecom.Models.DTOs.AddressDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Interfaces
{
    public interface IAddressService
    {
        Task<IEnumerable<AddressResponseDTO>> GetAllAsync();
        Task<AddressResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<AddressResponseDTO>> GetAddressesByUserIdAsync(int userId);
        Task<AddressResponseDTO> CreateAsync(AddressCreateDTO dto);
        Task<AddressResponseDTO?> UpdateAsync(int id, AddressUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
