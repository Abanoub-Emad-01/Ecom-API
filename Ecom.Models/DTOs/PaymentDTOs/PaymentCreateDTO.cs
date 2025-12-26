using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.PaymentDTOs
{
    public class PaymentCreateDTO
    {
        [Required(ErrorMessage = "OrderId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "OrderId must be greater than 0")]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [StringLength(100, ErrorMessage = "Provider name can't exceed 100 characters")]
        public string? Provider { get; set; }

        [StringLength(200, ErrorMessage = "PaymentIntentId can't exceed 200 characters")]
        public string? PaymentIntentId { get; set; }

        [Required]
        [Range(0, 2, ErrorMessage = "PaymentStatus must be 0 (Pending), 1 (Paid), or 2 (Failed)")]
        public int PaymentStatus { get; set; } = 0;

    }
}
