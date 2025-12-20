using Ecom.Models.DTOs.InventoryDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Interfaces
{
    public interface IInventoryService
    {
        Task<IEnumerable<InventoryResponseDTO>> GetAllAsync();
        Task<InventoryResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<InventoryResponseDTO>> GetByProductIdAsync(int productId);
        Task<InventoryResponseDTO> CreateAsync(InventoryCreateDTO dto);
        Task<InventoryResponseDTO?> UpdateAsync(int id, InventoryUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
