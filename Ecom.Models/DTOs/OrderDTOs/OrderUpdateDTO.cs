using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.OrderDTOs
{
    public class OrderUpdateDTO
    {
        [Range(0, double.MaxValue, ErrorMessage = "Total cannot be negative.")]
        public decimal Total { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Discount cannot be negative.")]
        public decimal Discount { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [Range(0, 10, ErrorMessage = "Invalid status value.")] 
        public int Status { get; set; }
    }
}
