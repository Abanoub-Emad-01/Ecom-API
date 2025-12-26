using Ecom.Core.Entities;
using Ecom.Core.Interfaces;
using Ecom.Models.DTOs.OrderDTOs;
using Ecom.Models.DTOs.OrderItemDTOs;
using Ecom.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<OrderResponseDTO>> GetAllOrdersAsync()
        {
            var orders = await _unitOfWork.Orders.GetOrdersWithDetailsAsync();




            return orders.Select(o => new OrderResponseDTO
            {
                Id = o.Id,
                UserId = o.UserId,
                OrderNumer = o.OrderNumber,
                Username = o.User?.FullName ?? "",
                SubTotal = o.SubTotal,
                Shipping = o.Shipping,
                Discount = o.Discount,
                Total = o.Total,
                Status = o.OrderStatus,
                PlacedAt = o.PlacedAt,
                Items = o.OrderItems?.Select(i => new OrderItemResponseDTO
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name ?? "",
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice
                }).ToList()
            }).ToList();
        }
        

        public async Task<OrderResponseDTO> GetOrderByIdAsync(int id)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);

            if (order == null)
                return null;

            return new OrderResponseDTO
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderNumer = order.OrderNumber,
                Username = order.User?.FullName ?? "",
                SubTotal = order.SubTotal,
                Shipping = order.Shipping,
                Discount = order.Discount,
                Total = order.Total,
                Status = order.OrderStatus,
                PlacedAt = order.PlacedAt,
                Items = order.OrderItems?.Select(i => new OrderItemResponseDTO
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name ?? "",
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice
                }).ToList()
            };
        }

        public async Task<OrderResponseDTO> CreateOrderAsync(OrderCreateDTO dto_order)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(dto_order.Items.First().ProductId);
            var N_order = new Order
           {
               UserId = dto_order.UserId,
               OrderNumber = $"ORD-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
               Discount = dto_order.Discount,
               Shipping = dto_order.Shipping,
               OrderStatus = 0, // pending
               PaymentStatus = 0,
               SubTotal = dto_order.Items.Sum(x => x.UnitPrice * x.Quantity),
               Total = dto_order.Items.Sum(x => x.UnitPrice * x.Quantity) + dto_order.Shipping - dto_order.Discount,
               PlacedAt = DateTime.UtcNow,
               OrderItems = dto_order.Items.Select(i => new OrderItem
               {
                   ProductId = i.ProductId,
                   Quantity = i.Quantity,
                   UnitPrice = i.UnitPrice,
                   TotalPrice = i.Quantity * i.UnitPrice,
                   ProductName = product.Name
               }).ToList()
           };
            await _unitOfWork.Orders.AddAsync(N_order);
            await _unitOfWork.SaveChangesAsync();

            return new OrderResponseDTO
            {
                Id = N_order.Id,
                OrderNumer = N_order.OrderNumber,
                UserId = N_order.UserId,
                SubTotal = N_order.SubTotal,
                Shipping = N_order.Shipping,
                Discount = N_order.Discount,
                Total = N_order.Total,
                Status = N_order.OrderStatus,
                PlacedAt = N_order.PlacedAt,
                Items = N_order.OrderItems.Select(i => new OrderItemResponseDTO
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice,
                    ProductName = i.ProductName
                }).ToList()
            };
        }

        public async Task<OrderResponseDTO> UpdateOrderAsync(int id, OrderUpdateDTO dto_order)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            if (order == null) return null;

            
            order.Discount = dto_order.Discount;
            order.OrderStatus = dto_order.Status;
            order.UpdatedAt = DateTime.UtcNow;
            order.Total = order.SubTotal + order.Shipping - order.Discount;

            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveChangesAsync();

            return new OrderResponseDTO
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderNumer = order.OrderNumber,
                SubTotal = order.SubTotal,
                Shipping = order.Shipping,
                Discount = order.Discount,
                Total = order.Total,
                Status = order.OrderStatus,
                PlacedAt = order.PlacedAt
            };
        }
    
        public async Task<bool> DeleteOrderAsync(int id)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            if (order == null) return false;

            _unitOfWork.Orders.Delete(order);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }


    }
}
