using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.CategoryDTOs
{
    public class CategoryCreateDTO
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
}
