using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = null!;
        public int? UserId { get; set; }
        public virtual ApplicationUser? User { get; set; }
        public int? AddressId { get; set; }
        public virtual Address? Address { get; set; }

        public decimal SubTotal { get; set; }
        public decimal Shipping { get; set; }
        public decimal Discount { get; set; } = 0m;
        public decimal Total { get; set; }

        public int PaymentMethod { get; set; }
        public int PaymentStatus { get; set; }
        public int OrderStatus { get; set; }

        public DateTime PlacedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        public virtual ICollection<OrderItem> OrderItems { get; set; }
        public virtual ICollection<Payment> Payments { get; set; }
    }
}
