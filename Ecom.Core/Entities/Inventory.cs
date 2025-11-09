using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entities
{
    public class Inventory
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;
        public int? VariantId { get; set; }
        public virtual ProductVariant? Variant { get; set; }
        public int Quantity { get; set; } = 0;
        public int Reserved { get; set; } = 0;
        public string? Warehouse { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
