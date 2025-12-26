using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.CartDTOs
{
    public class CartUpdateDTO
    {
        [StringLength(100, ErrorMessage = "SessionId cannot exceed 100 characters.")]
        public string? SessionId { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UserId { get; set; }
    }
}
