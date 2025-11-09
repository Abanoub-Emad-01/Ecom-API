using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.OrderDTOs
{
    public class OrderUpdateDTO
    {
        public decimal Total { get; set; }
        public decimal Discount { get; set; }
        public int Status { get; set; }
    }
}
