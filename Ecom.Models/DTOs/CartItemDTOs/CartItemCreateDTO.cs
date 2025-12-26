using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.CartItemDTOs
{
    public class CartItemCreateDTO
    {
        [Required(ErrorMessage = "CartId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "CartId must be greater than 0.")]
        public int CartId { get; set; }

        [Required(ErrorMessage = "ProductId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "ProductId must be greater than 0.")]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "VariantId must be greater than 0.")]
        public int? VariantId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "UnitPrice is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "UnitPrice must be greater than 0.")]
        public decimal UnitPrice { get; set; }
    }
}
