using Ecom.Models.DTOs.CartDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Interfaces
{
    public interface ICartService
    {
        Task<CartResponseDTO> GetByIdAsync(int id);
        Task<CartResponseDTO> CreateAsync(CartCreateDTO dto);
        Task<CartResponseDTO> UpdateAsync(int id , CartUpdateDTO dto);
        Task<bool> DeleteById(int id);
    }
}
