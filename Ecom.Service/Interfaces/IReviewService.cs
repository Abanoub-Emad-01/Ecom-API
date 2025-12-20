using Ecom.Models.DTOs.ReviewDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Interfaces
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewResponseDTO>> GetAllAsync();
        Task<ReviewResponseDTO> GetByIdAsync(int id);
        Task<IEnumerable<ReviewResponseDTO>> GetByProductIdAsync(int productId);
        Task<ReviewResponseDTO> CreateAsync(CreateReviewDTO dto);
        Task<ReviewResponseDTO> UpdateAsync(int id, UpdateReviewDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
