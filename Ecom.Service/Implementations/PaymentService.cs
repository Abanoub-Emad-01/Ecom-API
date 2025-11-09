using Ecom.Core.Entities;
using Ecom.Core.Interfaces;
using Ecom.Infrastructure.Repositories;
using Ecom.Models.DTOs.PaymentDTOs;
using Ecom.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<PaymentResponseDTO>> GetAllAsync()
        {
            var payments = await _unitOfWork.Payments.GetAllAsync();

            return payments.Select(P => new PaymentResponseDTO
            {
                Status = P.Status,
                Id = P.Id,
                OrderId = P.OrderId,
                Amount = P.Amount,
                Provider = P.Provider,
                PaymentIntentId = P.PaymentIntentId,
                PaidAt = P.PaidAt,
                CreatedAt = P.CreatedAt
            });
        }

        public async Task<PaymentResponseDTO> GetByIdAsync(int id)
        {
            var payment = await _unitOfWork.Payments.GetByIdAsync(id);

            if (payment == null)
                return null;

            return new PaymentResponseDTO
            {
                Status = payment.Status,
                Id = payment.Id,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                Provider = payment.Provider,
                PaymentIntentId = payment.PaymentIntentId,
                PaidAt = payment.PaidAt,
                CreatedAt = payment.CreatedAt
            };
        }

        public async Task<PaymentResponseDTO> CreateAsync(PaymentCreateDTO dto)
        {
            var N_Payment = new Payment
            {
                OrderId = dto.OrderId,
                Amount = dto.Amount,
                Provider = dto.Provider,
                PaymentIntentId = dto.PaymentIntentId,
                Status = dto.PaymentStatus,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Payments.AddAsync(N_Payment);
            await _unitOfWork.SaveChangesAsync();

            return new PaymentResponseDTO
            {
                Status = N_Payment.Status,
                Id = N_Payment.Id,
                OrderId = N_Payment.OrderId,
                Amount = N_Payment.Amount,
                Provider = N_Payment.Provider,
                PaymentIntentId = N_Payment.PaymentIntentId,
                PaidAt = N_Payment.PaidAt,
                CreatedAt = N_Payment.CreatedAt
            };
        }

        public async Task<PaymentResponseDTO> UpdateAsync(int id , PaymentUpdateDTO dto)
        {
            var payment = await _unitOfWork.Payments.GetByIdAsync(id);

            if(payment == null)
                return null;

            payment.Status = dto.Status;
            payment.PaidAt = dto.PaidAt;
            
            _unitOfWork.Payments.Update(payment);
            await _unitOfWork.SaveChangesAsync();

            return new PaymentResponseDTO
            {
                Status = payment.Status,
                Id = payment.Id,
                Amount = payment.Amount,
                OrderId = payment.OrderId,
                Provider = payment.Provider,
                PaymentIntentId = payment.PaymentIntentId,
                PaidAt = payment.PaidAt,
                CreatedAt = payment.CreatedAt
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var payment = await _unitOfWork.Payments.GetByIdAsync(id);
            
            if (payment == null)
                return false;
            
            _unitOfWork.Payments.Delete(payment);
            await _unitOfWork.SaveChangesAsync();
            
            return true;
        }

    }
}
