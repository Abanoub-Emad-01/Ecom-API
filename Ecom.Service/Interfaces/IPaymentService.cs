using Ecom.Infrastructure.Repositories;
using Ecom.Models.DTOs.OrderDTOs;
using Ecom.Models.DTOs.PaymentDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Interfaces
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentResponseDTO>> GetAllAsync();
        Task<PaymentResponseDTO> GetByIdAsync(int id);
        Task<PaymentResponseDTO> CreateAsync(PaymentCreateDTO dto);
        Task<PaymentResponseDTO> UpdateAsync(int id, PaymentUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
