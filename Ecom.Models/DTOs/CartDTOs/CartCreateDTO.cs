using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.CartDTOs
{
    public class CartCreateDTO
    {
        [Required(ErrorMessage = "UserId is required.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "SessionId is required.")]
        [StringLength(100, ErrorMessage = "SessionId cannot exceed 100 characters.")]
        public string SessionId { get; set; } = null!;

        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
