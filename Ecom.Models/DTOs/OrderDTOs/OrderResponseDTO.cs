using Ecom.Models.DTOs.OrderItemDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.OrderDTOs
{
    public class OrderResponseDTO
    {
        //public int Id { get; set; }
        //public int? UserId { get; set; }
        //public string OrderNumber { get; set; }
        //public string Username { get; set; }
        //public decimal TotalAmount { get; set; }
        //public int Status { get; set; } // = "Pending";
        //public decimal discount { get; set; }

        public int Id { get; set; }
        public int? UserId { get; set; }
        public string OrderNumer { get; set; }
        public string Username { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Shipping { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public int Status { get; set; }
        public DateTime PlacedAt { get; set; }
        public List<OrderItemResponseDTO> Items { get; set; } = new();
    }
}
