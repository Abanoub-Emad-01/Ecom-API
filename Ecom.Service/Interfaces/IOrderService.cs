using Ecom.Core.Entities;
using Ecom.Models.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderResponseDTO>> GetAllOrdersAsync();
        Task<OrderResponseDTO> GetOrderByIdAsync(int id);
        Task<OrderResponseDTO> CreateOrderAsync(OrderCreateDTO dto);
        Task<OrderResponseDTO> UpdateOrderAsync(int id, OrderUpdateDTO dto);
        Task<bool> DeleteOrderAsync(int id);
    }
}
