using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.ProductImageDTOs
{
    public class ProductImageCreateDTO
    {
        public int ProductId { get; set; }
        public IFormFile ImageFile { get; set; } = null!;
        public bool IsPrimary { get; set; } = false;
        public int SortOrder { get; set; } = 0;
    }
}
