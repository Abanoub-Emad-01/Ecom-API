using Ecom.Models.DTOs.ProductImageDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Interfaces
{
    public interface IProductImageService
    {
        Task<IEnumerable<ProductImageResponseDTO>> GetAllAsync();
        Task<ProductImageResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<ProductImageResponseDTO>> GetByProductIdAsync(int productId);
        Task<ProductImageResponseDTO> CreateAsync(ProductImageCreateDTO dto);
        Task<ProductImageResponseDTO?> UpdateAsync(int id, ProductImageUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
