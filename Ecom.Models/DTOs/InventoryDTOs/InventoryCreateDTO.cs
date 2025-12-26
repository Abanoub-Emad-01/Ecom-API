using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.InventoryDTOs
{
    public class InventoryCreateDTO
    {
        [Required(ErrorMessage = "ProductId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "ProductId must be a valid number greater than 0.")]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "VariantId must be valid if provided.")]
        public int? VariantId { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; } = 0;

        [Range(0, int.MaxValue, ErrorMessage = "Reserved cannot be negative.")]
        public int Reserved { get; set; } = 0;

        [StringLength(100, ErrorMessage = "Warehouse name cannot exceed 100 characters.")]
        public string? Warehouse { get; set; }
    }
}
