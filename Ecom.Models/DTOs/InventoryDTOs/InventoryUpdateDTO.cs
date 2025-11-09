using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.InventoryDTOs
{
    public class InventoryUpdateDTO
    {
        public int? ProductId { get; set; }
        public int? VariantId { get; set; }
        public int? Quantity { get; set; }
        public int? Reserved { get; set; }
        public string? Warehouse { get; set; }
    }
}
