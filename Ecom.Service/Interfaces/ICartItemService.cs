using Ecom.Infrastructure.Repositories;
using Ecom.Models.DTOs.CartItemDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Interfaces
{
    public interface ICartItemService
    {
        Task<IEnumerable<CartItemResponseDTO>> GetAllAsync();
        Task<CartItemResponseDTO?> GetByIdAsync(int id);
        Task<CartItemResponseDTO> CreateAsync(CartItemCreateDTO dto); 
        Task<CartItemResponseDTO?> UpdateAsync(int id, CartItemUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
