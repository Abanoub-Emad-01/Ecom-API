using System;
using System.Collections.Generic;

namespace Ecom.Core.Entities
{
    public class Category
    {
     
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Slug { get; set; }

        public int? ParentCategoryId { get; set; }
        public virtual Category? ParentCategory { get; set; }

        public virtual ICollection<Category> Children { get; set; }

        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        public virtual ICollection<ProductCategory> ProductCategories { get; set; }
    }
}
