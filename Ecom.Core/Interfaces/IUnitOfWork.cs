using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class;
        ICategoryRepository Categories { get; }
        IProductRepository Products { get; }
        IOrderRepository Orders { get; }
        IOrderItemRepository OrderItems { get; }
        ICartRepository Carts { get; }
        ICartItemRepository CartItems { get; }
        IReviewRepository Reviews { get; }
        IInventoryRepository Inventories { get; }
        ICouponRepository Coupons { get; }
        IUserRepository Users { get; }
        IProductCategoryRepository ProductCategories { get; }
        IProductImageRepository ProductImages { get; }
        IProductVariantRepository ProductVariants { get; }
        IPaymentRepository Payments { get; }
        IAddressRepository Addresses { get; }
        Task<int> SaveChangesAsync();
    }
}
