using Ecom.Core.Entities;
using Ecom.Core.Interfaces;
using Ecom.Models.DTOs.ReviewDTOs;
using Ecom.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;
        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<IEnumerable<ReviewResponseDTO>> GetAllAsync()
        {
            var reviews = await _unitOfWork.Reviews.GetAllAsync();

            return reviews.Select(r => new ReviewResponseDTO
            {
                Id = r.Id,
                ProductId = r.ProductId,
                ProductName = r.Product?.Name ?? "",
                UserId = r.UserId,
                UserName = r.User?.FullName ?? "",
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                Approved = r.Approved,
                Title = r.Title
            });
        }
        public async Task<ReviewResponseDTO> GetByIdAsync(int id)
        {
            var review = await _unitOfWork.Reviews.GetByIdAsync(id);

            if (review == null)
                return null;

            return new ReviewResponseDTO
            {
                Id = review.Id,
                ProductId = review.ProductId,
                ProductName = review.Product?.Name ?? "",
                UserId = review.UserId,
                UserName = review.User?.FullName ?? "",
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                Approved = review.Approved,
                Title = review.Title
            };
        }
        public async Task<IEnumerable<ReviewResponseDTO>> GetByProductIdAsync(int productId)
        {
            var reviews = await _unitOfWork.Reviews.FindAsync(r => r.ProductId == productId);

            if (reviews == null)
                throw new ArgumentNullException(nameof(reviews));

            return reviews.Select(r => new ReviewResponseDTO
            {

                Id = r.Id,
                ProductId = r.ProductId,
                ProductName = r.Product?.Name ?? "",
                UserId = r.UserId,
                UserName = r.User?.FullName ?? "",
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                Approved = r.Approved,
                Title = r.Title
            });
        }
        public async Task<ReviewResponseDTO> CreateAsync(CreateReviewDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var N_review = new Review
            {
                ProductId = dto.ProductId,
                UserId = dto.UserId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow,
                Title = dto.Title
            };

            await _unitOfWork.Reviews.AddAsync(N_review);
            await _unitOfWork.SaveChangesAsync();

            return new ReviewResponseDTO
            {
                Id = N_review.Id,
                ProductId = N_review.ProductId,
                ProductName = N_review.Product?.Name ?? "",
                UserId = N_review.UserId,
                UserName = N_review.User?.FullName ?? "",
                Rating = N_review.Rating,
                Comment = N_review.Comment,
                CreatedAt = N_review.CreatedAt,
                Approved = N_review.Approved,
                Title = N_review.Title
            };


        }
        public async Task<ReviewResponseDTO> UpdateAsync(int id, UpdateReviewDTO dto)
        {
            var review = await _unitOfWork.Reviews.GetByIdAsync(id);

            if (review == null)
                return null;

            review.Rating = dto.Rating ?? review.Rating;
            review.Comment = dto.Comment ?? review.Comment;
            review.Approved = dto.Approved ?? review.Approved;
            review.Title = dto.Title ?? review.Title;

            _unitOfWork.Reviews.Update(review);
            await _unitOfWork.SaveChangesAsync();

            return new ReviewResponseDTO
            {
                Id = review.Id,
                ProductId = review.ProductId,
                ProductName = review.Product?.Name ?? "",
                UserId = review.UserId,
                UserName = review.User?.FullName ?? "",
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                Approved = review.Approved,
                Title = review.Title
            };





        }
        public async Task<bool> DeleteAsync(int id)
        {
            var review = await _unitOfWork.Reviews.GetByIdAsync(id);
            
            if (review == null)
                return false;
           
            _unitOfWork.Reviews.Delete(review);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}