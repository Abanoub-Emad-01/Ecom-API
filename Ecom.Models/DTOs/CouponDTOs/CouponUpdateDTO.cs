using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.CouponDTOs
{
    public class CouponUpdateDTO
    {
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        public string? Description { get; set; }

        [Range(1, 2, ErrorMessage = "DiscountType must be 1 (Percentage) or 2 (Fixed Amount).")]
        public int? DiscountType { get; set; }

        [Range(0.1, double.MaxValue, ErrorMessage = "DiscountValue must be greater than 0.")]
        public decimal? DiscountValue { get; set; }

        public DateTime? StartDate { get; set; }

        [DateGreaterThan(nameof(StartDate), ErrorMessage = "EndDate must be greater than StartDate.")]
        public DateTime? EndDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "UsageLimit must be greater than 0.")]
        public int? UsageLimit { get; set; }

        public bool? IsActive { get; set; }
    }
}
