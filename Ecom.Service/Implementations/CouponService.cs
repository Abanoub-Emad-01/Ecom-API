using Ecom.Core.Entities;
using Ecom.Core.Interfaces;
using Ecom.Models.DTOs.CouponDTOs;
using Ecom.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Implementations
{
    public class CouponService : ICouponService
    {
        private readonly IUnitOfWork _unitOfWork;
        public CouponService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<CouponResponseDTO>> GetAllAsync()
        {
            var coupons = await _unitOfWork.Coupons.GetAllAsync();

            return coupons.Select(C => new CouponResponseDTO
            {
                Code = C.Code,
                CreatedAt = C.CreatedAt,
                Description = C.Description,
                DiscountType = C.DiscountType,
                DiscountValue = C.DiscountValue,
                EndDate = C.EndDate,
                Id = C.Id,
                IsActive = C.IsActive,
                StartDate = C.StartDate,
                UsageLimit = C.UsageLimit
            });

        }

        public async Task<CouponResponseDTO> GetByIdAsync(int id)
        {
            var coupon = await _unitOfWork.Coupons.GetByIdAsync(id);

            if (coupon == null)
                return null;

            return new CouponResponseDTO
            {
                Code = coupon.Code,
                CreatedAt = coupon.CreatedAt,
                Description = coupon.Description,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                EndDate = coupon.EndDate,
                Id = coupon.Id,
                IsActive = coupon.IsActive,
                StartDate = coupon.StartDate,
                UsageLimit = coupon.UsageLimit
            };

        }

        public async Task<CouponResponseDTO> CreateAsync(CouponCreateDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var coupon = new Coupon
            {
                Code = dto.Code,
                Description = dto.Description,
                DiscountType = dto.DiscountType,
                DiscountValue = dto.DiscountValue,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                UsageLimit = dto.UsageLimit,
                IsActive = dto.IsActive
            };

            await _unitOfWork.Coupons.AddAsync(coupon);
            await _unitOfWork.SaveChangesAsync();

            return new CouponResponseDTO
            {
                Code = coupon.Code,
                CreatedAt = coupon.CreatedAt,
                Description = coupon.Description,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                EndDate = coupon.EndDate,
                Id = coupon.Id,
                IsActive = coupon.IsActive,
                StartDate = coupon.StartDate,
                UsageLimit = coupon.UsageLimit
            };

        }

        public async Task<CouponResponseDTO> UpdateAsync(int id, CouponUpdateDTO dto)
        {
            var coupon = await _unitOfWork.Coupons.GetByIdAsync(id);

            if (coupon == null)
                return null;

            coupon.Description = dto.Description;
            coupon.DiscountType = dto.DiscountType ?? coupon.DiscountType;
            coupon.DiscountValue = dto.DiscountValue ?? coupon.DiscountValue;
            coupon.StartDate = dto.StartDate;
            coupon.EndDate = dto.EndDate;
            coupon.UsageLimit = dto.UsageLimit;
            coupon.IsActive = dto.IsActive ?? coupon.IsActive;

            _unitOfWork.Coupons.Update(coupon);
            await _unitOfWork.SaveChangesAsync();

            return new CouponResponseDTO
            {
                Code = coupon.Code,
                CreatedAt = coupon.CreatedAt,
                Description = coupon.Description,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                EndDate = coupon.EndDate,
                Id = coupon.Id,
                IsActive = coupon.IsActive,
                StartDate = coupon.StartDate,
                UsageLimit = coupon.UsageLimit
            };


        }

        public async Task<bool> DeleteAsync(int id)
        {
            var coupon = await _unitOfWork.Coupons.GetByIdAsync(id);

            if (coupon == null)
                return false;
            
            _unitOfWork.Coupons.Delete(coupon);
            await _unitOfWork.SaveChangesAsync();
            
            return true;
        }

        public async Task<CouponResponseDTO> GetByCodeAsync(string code)
        {
            var coupon = (await _unitOfWork.Coupons.FindAsync(C => C.Code == code && C.IsActive)).FirstOrDefault();

            if (coupon == null)
                return null;

            return new CouponResponseDTO
            {
                Code = coupon.Code,
                CreatedAt = coupon.CreatedAt,
                Description = coupon.Description,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                EndDate = coupon.EndDate,
                Id = coupon.Id,
                IsActive = coupon.IsActive,
                StartDate = coupon.StartDate,
                UsageLimit = coupon.UsageLimit
            };
        }

    }
}