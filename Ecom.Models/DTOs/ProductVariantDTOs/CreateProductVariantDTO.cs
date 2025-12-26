using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.ProductVariantDTOs
{
    public class CreateProductVariantDTO
    {
        [Required(ErrorMessage = "ProductId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "ProductId must be greater than 0")]
        public int ProductId { get; set; }

        [StringLength(100, ErrorMessage = "VariantName can't exceed 100 characters")]
        public string? VariantName { get; set; }

        [StringLength(50, ErrorMessage = "SKU can't exceed 50 characters")]
        public string? SKU { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Price must be non-negative")]
        public decimal? Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "StockQuantity must be non-negative")]
        public int StockQuantity { get; set; } = 0;
    }
}
