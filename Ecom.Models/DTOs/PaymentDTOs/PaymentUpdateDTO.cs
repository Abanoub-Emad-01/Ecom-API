using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.PaymentDTOs
{
    public class PaymentUpdateDTO
    {
        public int Status { get; set; }   
        public DateTime? PaidAt { get; set; }
    }
}
