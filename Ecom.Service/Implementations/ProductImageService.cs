using Ecom.Core.Interfaces;
using Ecom.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Ecom.Models.DTOs.ProductImageDTOs;
using Ecom.Core.Entities;
using Microsoft.Extensions.Configuration;


namespace Ecom.Service.Implementations
{
    public class ProductImageService : IProductImageService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly string _imageFolderPath;

        public ProductImageService(IUnitOfWork unitOfWork, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _imageFolderPath = config["AppSettings:ImageFolderPath"];
        }

        public async Task<IEnumerable<ProductImageResponseDTO>> GetAllAsync()
        {
            var images = await _unitOfWork.ProductImages.GetAllAsync();

            return images.Select(i => new ProductImageResponseDTO
            {
                Id = i.Id,
                ProductId = i.ProductId,
                Url = i.Url,
                IsPrimary = i.IsPrimary,
                SortOrder = i.SortOrder,
                CreatedAt = i.CreatedAt
            });
        }

        public async Task<ProductImageResponseDTO?> GetByIdAsync(int id)
        {
            var image = await _unitOfWork.ProductImages.GetByIdAsync(id);

            if (image == null) return null;

            return new ProductImageResponseDTO
            {
                Id = image.Id,
                ProductId = image.ProductId,
                Url = image.Url,
                IsPrimary = image.IsPrimary,
                SortOrder = image.SortOrder,
                CreatedAt = image.CreatedAt
            };
        }

        public async Task<IEnumerable<ProductImageResponseDTO>> GetByProductIdAsync(int productId)
        {
            var images = await _unitOfWork.ProductImages.FindAsync(i => i.ProductId == productId);

            return images.Select(i => new ProductImageResponseDTO
            {
                Id = i.Id,
                ProductId = i.ProductId,
                Url = i.Url,
                IsPrimary = i.IsPrimary,
                SortOrder = i.SortOrder,
                CreatedAt = i.CreatedAt
            });
        }


        public async Task<ProductImageResponseDTO> CreateAsync(ProductImageCreateDTO dto)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.ImageFile.FileName)}";
            var fullPath = Path.Combine(_imageFolderPath, fileName);

            
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await dto.ImageFile.CopyToAsync(stream);
            }

            
            var image = new ProductImage
            {
                ProductId = dto.ProductId,
                Url = $"/images/{fileName}",
                IsPrimary = dto.IsPrimary,
                SortOrder = dto.SortOrder,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.ProductImages.AddAsync(image);
            await _unitOfWork.SaveChangesAsync();

            return new ProductImageResponseDTO
            {
                Id = image.Id,
                ProductId = image.ProductId,
                Url = image.Url,
                IsPrimary = image.IsPrimary,
                SortOrder = image.SortOrder,
                CreatedAt = image.CreatedAt
            };
        }

        public async Task<ProductImageResponseDTO?> UpdateAsync(int id, ProductImageUpdateDTO dto)
        {
            var image = await _unitOfWork.ProductImages.GetByIdAsync(id);
            if (image == null) return null;

            image.IsPrimary = dto.IsPrimary ?? image.IsPrimary;
            image.SortOrder = dto.SortOrder ?? image.SortOrder;

            _unitOfWork.ProductImages.Update(image);
            await _unitOfWork.SaveChangesAsync();

            return new ProductImageResponseDTO
            {
                Id = image.Id,
                ProductId = image.ProductId,
                Url = image.Url,
                IsPrimary = image.IsPrimary,
                SortOrder = image.SortOrder,
                CreatedAt = image.CreatedAt
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var image = await _unitOfWork.ProductImages.GetByIdAsync(id);
            if (image == null) return false;

            var fullPath = Path.Combine(_imageFolderPath, Path.GetFileName(image.Url));
            if (File.Exists(fullPath))
                File.Delete(fullPath);

            _unitOfWork.ProductImages.Delete(image);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

    }
}
