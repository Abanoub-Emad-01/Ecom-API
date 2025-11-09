using Ecom.Models.DTOs.OrderItemDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Interfaces
{
    public interface IOrderItemService
    {
        Task<IEnumerable<OrderItemResponseDTO>> GetAllAsync();
        Task<OrderItemResponseDTO> GetByIdAsync(int id);
        Task<OrderItemResponseDTO> CreateAsync(OrderItemCreateDTO dto);
        Task<OrderItemResponseDTO> UpdateAsync(int id, OrderItemUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
