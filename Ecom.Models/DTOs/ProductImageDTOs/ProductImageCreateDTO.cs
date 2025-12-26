using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.ProductImageDTOs
{
    public class ProductImageCreateDTO
    {
        [Required(ErrorMessage = "ProductId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "ProductId must be valid.")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Image file is required.")]
        public IFormFile ImageFile { get; set; } = null!;

        public bool IsPrimary { get; set; } = false;

        [Range(0, int.MaxValue, ErrorMessage = "SortOrder cannot be negative.")]
        public int SortOrder { get; set; } = 0;
    }
}
