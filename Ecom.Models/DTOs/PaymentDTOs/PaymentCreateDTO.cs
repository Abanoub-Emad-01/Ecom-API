using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.PaymentDTOs
{
    public class PaymentCreateDTO
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string? Provider { get; set; }   
        public string? PaymentIntentId { get; set; }
        public int PaymentStatus { get; set; } = 0;

    }
}
