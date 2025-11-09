using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.InventoryDTOs
{
    public class InventoryCreateDTO
    {
        public int ProductId { get; set; }
        public int? VariantId { get; set; }
        public int Quantity { get; set; } = 0;
        public int Reserved { get; set; } = 0;
        public string? Warehouse { get; set; }
    }
}
