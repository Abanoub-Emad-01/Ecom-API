using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.CartDTOs
{
    public class CartResponseDTO
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string? SessionId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalItems { get; set; } 
        public decimal TotalAmount { get; set; }
    }
}
