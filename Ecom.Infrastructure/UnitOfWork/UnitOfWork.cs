using Ecom.Core.Interfaces;
using Ecom.Infrastructure.Data;
using Ecom.Infrastructure.Repositories;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private Hashtable _repositories;

        private readonly EcomDbContext _context;

        public ICategoryRepository Categories { get; }
        public IProductRepository Products { get; }
        public IUserRepository User { get; }
        public IOrderRepository Orders { get; }
        public IOrderItemRepository OrderItems { get; }
        public ICartRepository Carts { get; }
        public ICartItemRepository CartItems { get; }
        public IPaymentRepository Payments { get; }
        public IAddressRepository Addresses { get; }
        public IReviewRepository Reviews { get; }
        public ICouponRepository Coupons { get; }
        public IInventoryRepository Inventories { get; }
        public IProductCategoryRepository ProductCategories { get; }
        public IProductImageRepository ProductImages { get; }
        public IProductVariantRepository ProductVariants { get; }
        public IReviewRepository ReviewRepository { get; }

        public IUserRepository Users => throw new NotImplementedException();

        public UnitOfWork(EcomDbContext context)
        {
            _context = context;

            Categories = new CategoryRepository(_context);
            Products = new ProductRepository(_context);
            User = new UserRepository(_context);
            Orders = new OrderRepository(_context);
            OrderItems = new OrderItemRepository(_context);
            Carts = new CartRepository(_context);
            CartItems = new CartItemRepository(_context);
            Payments = new PaymentRepository(_context);
            Addresses = new AddressRepository(_context);
            Reviews = new ReviewRepository(_context);
            Coupons = new CouponRepository(_context);
            Inventories = new InventoryRepository(_context);
            ProductCategories = new ProductCategoryRepository(_context);
            ProductImages = new ProductImageRepository(_context);
            ProductVariants = new ProductVariantRepository(_context);
            Reviews = new ReviewRepository(_context);

        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            if (_repositories == null)
                _repositories = new Hashtable();

            var type = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryInstance = new GenericRepository<TEntity>(_context);
                _repositories.Add(type, repositoryInstance);
            }

            return (IGenericRepository<TEntity>)_repositories[type];
        }


    }
}
