using Ecom.Core.Entities;
using Ecom.Core.Interfaces;
using Ecom.Models.DTOs.AddressDTOs;
using Ecom.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Implementations
{
    public class AddressService : IAddressService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddressService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<AddressResponseDTO>> GetAllAsync()
        {
            var addresses = await _unitOfWork.Addresses.GetAllAsync();

            return addresses.Select(a => new AddressResponseDTO
            {
                AddressLine1 = a.AddressLine1,
                AddressLine2 = a.AddressLine2,
                City = a.City,
                Governorate = a.Governorate,
                Area = a.Area,
                PostalCode = a.PostalCode,
                IsDefault = a.IsDefault,
                IsDeleted = a.IsDeleted,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                Id = a.Id,
                UserId = a.UserId
            });
        }

        public async Task<AddressResponseDTO> GetByIdAsync(int id)
        {
            var address = await _unitOfWork.Addresses.GetByIdAsync(id);

            if (address == null)
                return null;

            return new AddressResponseDTO
            {
                AddressLine1 = address.AddressLine1,
                AddressLine2 = address.AddressLine2,
                City = address.City,
                Governorate = address.Governorate,
                Area = address.Area,
                PostalCode = address.PostalCode,
                IsDefault = address.IsDefault,
                IsDeleted = address.IsDeleted,
                CreatedAt = address.CreatedAt,
                UpdatedAt = address.UpdatedAt,
                Id = address.Id,
                UserId = address.UserId
            };
        }

        public async Task<AddressResponseDTO> GetAddressesByUserIdAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            var user_Address = user.Addresses.FirstOrDefault(a => !a.IsDeleted);

            return new AddressResponseDTO
            {
                Id = user_Address.Id,
                AddressLine1 = user_Address.AddressLine1,
                AddressLine2 = user_Address.AddressLine2,
                City = user_Address.City,
                Governorate = user_Address.Governorate,
                Area = user_Address.Area,
                PostalCode = user_Address.PostalCode,
                IsDefault = user_Address.IsDefault,
                IsDeleted = user_Address.IsDeleted,
                CreatedAt = user_Address.CreatedAt,
                UpdatedAt = user_Address.UpdatedAt,
                UserId = user_Address.UserId
            };

        }

        public async Task<AddressResponseDTO> CreateAsync(AddressCreateDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var N_address = new Address
            {
                UserId = dto.UserId,
                AddressLine1 = dto.AddressLine1,
                AddressLine2 = dto.AddressLine2,
                City = dto.City,
                Governorate = dto.Governorate,
                Area = dto.Area,
                PostalCode = dto.PostalCode,
                IsDefault = dto.IsDefault,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Addresses.AddAsync(N_address);
            await _unitOfWork.SaveChangesAsync();

            return new AddressResponseDTO
            {
                AddressLine1 = dto.AddressLine1,
                AddressLine2 = dto.AddressLine2,
                City = dto.City,
                Governorate = dto.Governorate,
                Area = dto.Area,
                PostalCode = dto.PostalCode,
                IsDefault = dto.IsDefault,
                IsDeleted = N_address.IsDeleted,
                CreatedAt = N_address.CreatedAt,
                UpdatedAt = N_address.UpdatedAt,
                Id = N_address.Id,
                UserId = N_address.UserId
            };



        }

        public async Task<AddressResponseDTO> UpdateAsync(int id, AddressUpdateDTO dto)
        {
            var address = await _unitOfWork.Addresses.GetByIdAsync(id);
            if (address == null)
                return null;

            address.AddressLine1 = dto.AddressLine1 ?? address.AddressLine1;
            address.AddressLine2 = dto.AddressLine1 ?? address.AddressLine2;
            address.City = dto.City ?? address.City;
            address.Governorate = dto.Governorate ?? address.Governorate;
            address.Area = dto.Area ?? address.Area;
            address.PostalCode = dto.PostalCode ?? address.PostalCode;
            address.IsDefault = dto.IsDefault ?? address.IsDefault;
            address.IsDeleted = dto.IsDeleted ?? address.IsDeleted;

            _unitOfWork.Addresses.Update(address);
            await _unitOfWork.SaveChangesAsync();

            return new AddressResponseDTO
            {
                AddressLine1 = address.AddressLine1,
                AddressLine2 = address.AddressLine2,
                City = address.City,
                Governorate = address.Governorate,
                Area = address.Area,
                PostalCode = address.PostalCode,
                IsDefault = address.IsDefault,
                IsDeleted = address.IsDeleted,
                CreatedAt = address.CreatedAt,
                UpdatedAt = address.UpdatedAt,
                Id = address.Id,
                UserId = address.UserId
            };

        }
        public async Task<bool> DeleteAsync(int id)
        {
            var address = await _unitOfWork.Addresses.GetByIdAsync(id);

            if (address == null)
                return false;

            address.IsDeleted = true;
            address.UpdatedAt = DateTime.UtcNow;
           
            _unitOfWork.Addresses.Update(address);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        
    }
}
