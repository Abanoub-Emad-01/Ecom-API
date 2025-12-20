using Ecom.Models.DTOs.ProductVariantDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Interfaces
{
    public interface IProductVariantService
    {
        Task<IEnumerable<ProductVariantResponseDTO>> GetAllAsync();
        Task<ProductVariantResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<ProductVariantResponseDTO>> GetByProductIdAsync(int productId);
        Task<ProductVariantResponseDTO> CreateAsync(CreateProductVariantDTO dto);
        Task<ProductVariantResponseDTO> UpdateAsync(int id, UpdateProductVariantDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
