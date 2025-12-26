using Ecom.Core.Entities;
using Ecom.Core.Interfaces;
using Ecom.Models.DTOs.OrderItemDTOs;
using Ecom.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Implementations
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        public OrderItemService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<OrderItemResponseDTO>> GetAllAsync()
        {
            var OrderItems = await _unitOfWork.OrderItems.GetAllAsync();

            return OrderItems.Select(i => new OrderItemResponseDTO
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? "",
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice
            }).ToList();
        }

        public async Task<OrderItemResponseDTO> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.OrderItems.GetByIdAsync(id);

            if (item == null)
                return null;

            return new OrderItemResponseDTO
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product?.Name ?? "",
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.TotalPrice
            };
        }

        public async Task<OrderItemResponseDTO> CreateAsync(OrderItemCreateDTO dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);////////////
            var N_item = new OrderItem
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                TotalPrice = dto.Quantity * dto.UnitPrice,
                ProductName = product.Name ////////////////////////
            };

            await _unitOfWork.OrderItems.AddAsync(N_item);
            await _unitOfWork.SaveChangesAsync();

            return new OrderItemResponseDTO
            {
                
                Id = N_item.Id,
                ProductId = N_item.ProductId,
                ProductName = N_item.Product?.Name ?? "",
                Quantity = N_item.Quantity,
                UnitPrice = N_item.UnitPrice,
                TotalPrice = N_item.TotalPrice
            };
        }

        public async Task<OrderItemResponseDTO> UpdateAsync(int id, OrderItemUpdateDTO dto)
        {
            var item = await _unitOfWork.OrderItems.GetByIdAsync(id);

            if (item == null)
                return null;

            item.ProductId = dto.ProductId ?? item.ProductId;
            item.Quantity = dto.Quantity ?? item.Quantity;
            item.UnitPrice = dto.UnitPrice ?? item.UnitPrice;
            item.TotalPrice = dto.Quantity * dto.UnitPrice ?? item.TotalPrice;

            _unitOfWork.OrderItems.Update(item);
            await _unitOfWork.SaveChangesAsync();

            return new OrderItemResponseDTO
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product?.Name ?? "",
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.TotalPrice
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _unitOfWork.OrderItems.GetByIdAsync(id);
            if (item == null)
                return false;
            _unitOfWork.OrderItems.Delete(item);
            await _unitOfWork.SaveChangesAsync();
            return true;

        }
    }
}
