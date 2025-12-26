using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.ProductImageDTOs
{
    public class ProductImageUpdateDTO
    {
        public bool? IsPrimary { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "SortOrder cannot be negative.")]
        public int? SortOrder { get; set; }
    }
}
