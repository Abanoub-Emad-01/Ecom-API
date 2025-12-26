using Ecom.Core.Entities;
using Ecom.Core.Interfaces;
using Ecom.Models.DTOs.CartItemDTOs;
using Ecom.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Implementations
{
    public class CartItemService : ICartItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        public CartItemService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<CartItemResponseDTO>> GetAllAsync()
        {
            var cartItems = await _unitOfWork.CartItems.GetAllAsync();

            return cartItems.Select(ci => new CartItemResponseDTO
            {
                Id = ci.Id,
                CartId = ci.CartId,
                ProductId = ci.ProductId,
                VariantId = ci.VariantId,
                ProductName = ci.Product.Name,
                Quantity = ci.Quantity,
                UnitPrice = ci.UnitPrice,
                TotalPrice = ci.Quantity * ci.UnitPrice
            });



        }

        public async Task<CartItemResponseDTO> GetByIdAsync(int id)
        {
            var cartItem = await _unitOfWork.CartItems.GetByIdAsync(id);
            var product = await _unitOfWork.Products.GetByIdAsync(cartItem.ProductId);

            if (cartItem == null)
                return null;

            return new CartItemResponseDTO
            {
                CartId = cartItem.CartId,
                ProductId = cartItem.ProductId,
                VariantId = cartItem.VariantId,
                ProductName = product.Name,
                Quantity = cartItem.Quantity,
                UnitPrice = cartItem.UnitPrice,
                Id = cartItem.Id,
                TotalPrice = cartItem.UnitPrice
            };

        }

        public async Task<CartItemResponseDTO> CreateAsync(CartItemCreateDTO dto)
        {
            var cart = await _unitOfWork.Carts.GetByIdAsync(dto.CartId);
            if (cart == null) 
                throw new InvalidOperationException("Cart not found");


            var existing = (await _unitOfWork.CartItems.FindAsync(ci => ci.CartId == dto.CartId && ci.ProductId == dto.ProductId && ci.VariantId == dto.VariantId))
                           .FirstOrDefault();

            if (existing != null)
            {
                existing.Quantity += dto.Quantity;
                _unitOfWork.CartItems.Update(existing);
                await _unitOfWork.SaveChangesAsync();

                return new CartItemResponseDTO
                {
                    Id = existing.Id,
                    CartId = existing.CartId,
                    ProductId = existing.ProductId,
                    ProductName = existing.Product?.Name ?? "",
                    VariantId = existing.VariantId,
                    Quantity = existing.Quantity,
                    UnitPrice = existing.UnitPrice,
                    TotalPrice = existing.UnitPrice * existing.Quantity
                };
            }


            var newItem = new CartItem
            {
                CartId = dto.CartId,
                ProductId = dto.ProductId,
                VariantId = dto.VariantId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice
            };

            await _unitOfWork.CartItems.AddAsync(newItem);
            await _unitOfWork.SaveChangesAsync();

            return new CartItemResponseDTO
            {
                Id = newItem.Id,
                CartId = newItem.CartId,
                ProductId = newItem.ProductId,
                ProductName = newItem.Product?.Name ?? "",
                VariantId = newItem.VariantId,
                Quantity = newItem.Quantity,
                UnitPrice = newItem.UnitPrice,
                TotalPrice = newItem.UnitPrice * newItem.Quantity
            };
        }

        public async Task<CartItemResponseDTO> UpdateAsync(int id, CartItemUpdateDTO dto) 
        {
            var item = await _unitOfWork.CartItems.GetByIdAsync(id);
            if (item == null) return null;

            item.Quantity = dto.Quantity;
            item.UnitPrice = dto.UnitPrice;

            _unitOfWork.CartItems.Update(item);
            await _unitOfWork.SaveChangesAsync();

            return new CartItemResponseDTO
            {
                Id = item.Id,
                CartId = item.CartId,
                ProductId = item.ProductId,
                ProductName = item.Product?.Name ?? "",
                VariantId = item.VariantId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.UnitPrice * item.Quantity
            };



        }

        public async Task<bool> DeleteAsync(int id)
        {
            var Item = await _unitOfWork.CartItems.GetByIdAsync(id);

            if (Item == null) 
                return false;

            _unitOfWork.CartItems.Delete(Item);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

      
    }
}
