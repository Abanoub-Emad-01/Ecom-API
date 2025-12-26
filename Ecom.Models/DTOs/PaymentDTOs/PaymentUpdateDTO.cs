using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.PaymentDTOs
{
    public class PaymentUpdateDTO
    {
        [Required]
        [Range(0, 2, ErrorMessage = "Status must be 0 (Pending), 1 (Paid), or 2 (Failed)")]
        public int Status { get; set; }

        public DateTime? PaidAt { get; set; }
    }
}
