using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecom.Core.Entities;
using Ecom.Infrastructure.Data;
using Ecom.Core.Interfaces;

namespace Ecom.Infrastructure.Repositories
{
    public class ProductCategoryRepository :GenericRepository<ProductCategory>, IProductCategoryRepository
    {
        public ProductCategoryRepository(EcomDbContext context) : base(context)
        {
        }
    }
    
}
