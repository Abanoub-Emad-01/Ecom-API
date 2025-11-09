using Ecom.Core.Entities;
using Ecom.Core.Interfaces;
using Ecom.Infrastructure.UnitOfWork;
using Ecom.Models.DTOs.CartDTOs;
using Ecom.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Implementations
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;
        public CartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<CartResponseDTO> GetByIdAsync(int id)
        {
            var cart = await _unitOfWork.Carts.GetByIdAsync(id);

            if (cart == null)
                return null;

            return new CartResponseDTO
            {
                CreatedAt = DateTime.Now,
                Id = cart.Id,
                SessionId = cart.SessionId,
                UserId = cart.UserId,
                TotalItems = cart.CartItems?.Sum(ci => ci.Quantity) ?? 0,
                TotalAmount = cart.CartItems?.Sum(ci => ci.Quantity * ci.UnitPrice) ?? 0
            };
        }

        public async Task<CartResponseDTO> CreateAsync(CartCreateDTO dto)
        {
            var N_Cart = new Cart
            {
                UserId = dto.UserId,
                SessionId = dto.SessionId,
                CreatedAt = dto.CreatedAt ?? DateTime.UtcNow
            };

            await _unitOfWork.Carts.AddAsync(N_Cart);
            await _unitOfWork.SaveChangesAsync();

            return new CartResponseDTO
            {
                CreatedAt = N_Cart.CreatedAt,
                Id = N_Cart.Id,
                SessionId = N_Cart.SessionId,
                UserId = N_Cart.UserId,
                TotalItems = 0,
                TotalAmount = 0
            };
        }

        public async Task<CartResponseDTO> UpdateAsync(int id, CartUpdateDTO dto)
        {
            var cart = await _unitOfWork.Carts.GetByIdAsync(id);

            if (cart == null)
                return null;

            cart.UpdatedAt = DateTime.UtcNow;
            cart.SessionId = dto.SessionId ?? cart.SessionId;
            cart.UserId = dto.UserId ?? cart.UserId;

            _unitOfWork.Carts.Update(cart);
            await _unitOfWork.SaveChangesAsync();

            return new CartResponseDTO
            {
                CreatedAt = cart.CreatedAt,
                Id = cart.Id,
                SessionId = cart.SessionId,
                UserId = cart.UserId,
                TotalItems = cart.CartItems?.Sum(ci => ci.Quantity) ?? 0,
                TotalAmount = cart.CartItems?.Sum(ci => ci.Quantity * ci.UnitPrice) ?? 0
            };

        }

        public async Task<bool> DeleteById(int id)
        {
            var cart = await _unitOfWork.Carts.GetByIdAsync(id);
            
            if (cart == null)
                return false;

            _unitOfWork.Carts.Delete(cart);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }


    }
}
