using Ecom.Models.DTOs.OrderItemDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.OrderDTOs
{
    public class OrderCreateDTO
    {

        public int UserId { get; set; }
        public decimal Discount { get; set; }
        public decimal Shipping { get; set; }
        public List<OrderItemCreateDTO> Items { get; set; } = new();

    }
}
