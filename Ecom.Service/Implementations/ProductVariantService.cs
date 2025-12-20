using Ecom.Core.Entities;
using Ecom.Core.Interfaces;
using Ecom.Models.DTOs.ProductVariantDTOs;
using Ecom.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Ecom.Service.Implementations
{
    public class ProductVariantService : IProductVariantService
    {
        private readonly IUnitOfWork _unitOfWork;
        public ProductVariantService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<IEnumerable<ProductVariantResponseDTO>> GetAllAsync()
        {
            var variants = await _unitOfWork.ProductVariants.GetAllAsync();

            return variants.Select(v => new ProductVariantResponseDTO
            {
                Id = v.Id,
                ProductId = v.ProductId,
                VariantName = v.VariantName,
                SKU = v.SKU,
                Price = v.Price,
                StockQuantity = v.StockQuantity,
                IsActive = v.IsActive,
                CreatedAt = v.CreatedAt
            });
        }

        public async Task<ProductVariantResponseDTO> GetByIdAsync(int id)
        {
            var variant = await _unitOfWork.ProductVariants.GetByIdAsync(id);

            if (variant == null)
                return null;

            return new ProductVariantResponseDTO
            {
                Id = variant.Id,
                ProductId = variant.ProductId,
                VariantName = variant.VariantName,
                SKU = variant.SKU,
                Price = variant.Price,
                StockQuantity = variant.StockQuantity,
                IsActive = variant.IsActive,
                CreatedAt = variant.CreatedAt
            };
        }

        public async Task<IEnumerable<ProductVariantResponseDTO>> GetByProductIdAsync(int productId)
        {
            var variant = await _unitOfWork.ProductVariants.FindAsync(v => v.ProductId == productId);

            return variant.Select(v => new ProductVariantResponseDTO
            {
                Id = v.Id,
                ProductId = v.ProductId,
                VariantName = v.VariantName,
                SKU = v.SKU,
                Price = v.Price,
                StockQuantity = v.StockQuantity,
                IsActive = v.IsActive,
                CreatedAt = v.CreatedAt

            });
                
            
        }

        public async Task<ProductVariantResponseDTO> CreateAsync(CreateProductVariantDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var n_variant = new ProductVariant
            {
                ProductId = dto.ProductId,
                VariantName = dto.VariantName,
                SKU = dto.SKU,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity
            };

            await _unitOfWork.ProductVariants.AddAsync(n_variant);
            await _unitOfWork.SaveChangesAsync();

            return new ProductVariantResponseDTO
            {
                Id = n_variant.Id,
                ProductId = n_variant.ProductId,
                VariantName = n_variant.VariantName,
                SKU = n_variant.SKU,
                Price = n_variant.Price,
                StockQuantity = n_variant.StockQuantity,
                IsActive = n_variant.IsActive,
                CreatedAt = n_variant.CreatedAt
            };
        }

        public async Task<ProductVariantResponseDTO> UpdateAsync(int id, UpdateProductVariantDTO dto)
        {
            var variant = await _unitOfWork.ProductVariants.GetByIdAsync(id);

            if (variant == null)
                return null;


            variant.VariantName = dto.VariantName ?? variant.VariantName;
            variant.SKU = dto.SKU ?? variant.SKU;
            variant.Price = dto.Price ?? variant.Price;
            variant.StockQuantity = dto.StockQuantity ?? variant.StockQuantity;
            variant.IsActive = dto.IsActive ?? variant.IsActive;
            variant.UpdatedAt = DateTime.UtcNow;


            _unitOfWork.ProductVariants.Update(variant);
            await _unitOfWork.SaveChangesAsync();

            return new ProductVariantResponseDTO
            {
                Id = id,
                ProductId = variant.ProductId,
                VariantName = variant.VariantName,
                SKU = variant.SKU,
                Price = variant.Price,
                StockQuantity = variant.StockQuantity,
                IsActive = variant.IsActive,
                CreatedAt = variant.CreatedAt
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var variant = await _unitOfWork.ProductVariants.GetByIdAsync(id);

            if (variant == null) 
                return false;

            _unitOfWork.ProductVariants.Delete(variant);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }



    }
}
