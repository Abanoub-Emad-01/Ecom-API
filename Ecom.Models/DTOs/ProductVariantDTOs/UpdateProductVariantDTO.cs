using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.ProductVariantDTOs
{
    public class UpdateProductVariantDTO
    {
        public string? VariantName { get; set; }
        public string? SKU { get; set; }
        public decimal? Price { get; set; }
        public int? StockQuantity { get; set; }
        public bool? IsActive { get; set; }

    }
}
