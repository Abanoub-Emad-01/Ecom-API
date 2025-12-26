using Ecom.Models.DTOs.OrderItemDTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.OrderDTOs
{
    public class OrderCreateDTO
    {

        [Required(ErrorMessage = "UserId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "UserId must be greater than 0.")]
        public int UserId { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Discount cannot be negative.")]
        public decimal Discount { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Shipping cannot be negative.")]
        public decimal Shipping { get; set; }

        [Required(ErrorMessage = "Order Items are required.")]
        [MinLength(1, ErrorMessage = "Order must contain at least one item.")]
        public List<OrderItemCreateDTO> Items { get; set; } = new();

    }
}
