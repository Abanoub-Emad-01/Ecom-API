using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.ProductVariantDTOs
{
    public class ProductVariantDTO
    {
        public int ProductId { get; set; }
        public string VariantName { get; set; } = null!;
        public decimal AdditionalPrice { get; set; }
        public int StockQuantity { get; set; }
    }
}
