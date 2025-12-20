using Ecom.Models.DTOs.CouponDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Interfaces
{
    public interface ICouponService
    {
        Task<IEnumerable<CouponResponseDTO>> GetAllAsync();
        Task<CouponResponseDTO?> GetByIdAsync(int id);
        Task<CouponResponseDTO> CreateAsync(CouponCreateDTO dto);
        Task<CouponResponseDTO?> UpdateAsync(int id, CouponUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<CouponResponseDTO?> GetByCodeAsync(string code);
    }
}
