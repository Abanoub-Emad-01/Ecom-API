using Ecom.Core.Entities;
using Ecom.Core.Interfaces;
using Ecom.Models.DTOs.InventoryDTOs;
using Ecom.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Implementations
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        public InventoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<InventoryResponseDTO>> GetAllAsync()
        {
            var inventories = await _unitOfWork.Inventories.GetAllAsync();

            return inventories.Select(i => new InventoryResponseDTO
            {
                Id = i.Id,
                ProductId = i.ProductId,
                VariantId = i.VariantId,
                Quantity = i.Quantity,
                Reserved = i.Reserved,
                Warehouse = i.Warehouse,
                UpdatedAt = i.UpdatedAt,
                ProductName = i.Product?.Name
            });
        }

        public async Task<InventoryResponseDTO> GetByIdAsync(int id)
        {
            var inventory = await _unitOfWork.Inventories.GetByIdAsync(id);

                if (inventory == null)
                return null;

                return new InventoryResponseDTO()
                {
                    Id = inventory.Id,
                    ProductId = inventory.ProductId,
                    VariantId = inventory.VariantId,
                    Quantity = inventory.Quantity,
                    Reserved = inventory.Reserved,
                    Warehouse = inventory.Warehouse,
                    UpdatedAt = inventory.UpdatedAt,
                    ProductName = inventory.Product?.Name
                };
        }

        public async Task<IEnumerable<InventoryResponseDTO>> GetByProductIdAsync(int productId)
        {
            var inventories = await _unitOfWork.Inventories
                .FindAsync(i => i.ProductId == productId);

            return inventories.Select(i => new InventoryResponseDTO
            {
                Id = i.Id,
                ProductId = i.ProductId,
                VariantId = i.VariantId,
                Quantity = i.Quantity,
                Reserved = i.Reserved,
                Warehouse = i.Warehouse,
                UpdatedAt = i.UpdatedAt,
                ProductName = i.Product?.Name
            });
        }


        public async Task<InventoryResponseDTO> CreateAsync(InventoryCreateDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var N_inventory = new Inventory()
            {
                ProductId = dto.ProductId,
                VariantId = dto.VariantId,
                Quantity = dto.Quantity,
                Reserved = dto.Reserved,
                Warehouse = dto.Warehouse,
                UpdatedAt = DateTime.UtcNow
            };

            _unitOfWork.Inventories.AddAsync(N_inventory);
            _unitOfWork.SaveChangesAsync();

            return new InventoryResponseDTO
            {
                Id = N_inventory.Id,
                ProductId = N_inventory.ProductId,
                VariantId = N_inventory.VariantId,
                Quantity = N_inventory.Quantity,
                Reserved = N_inventory.Reserved,
                Warehouse = N_inventory.Warehouse,
                UpdatedAt = N_inventory.UpdatedAt
            };
           
        }

        public async Task<InventoryResponseDTO> UpdateAsync(int id, InventoryUpdateDTO dto)
        {
            var inventory = await _unitOfWork.Inventories.GetByIdAsync(id);

            if (inventory == null)
                return null;

            inventory.ProductId = dto.ProductId ?? inventory.ProductId;
            inventory.VariantId = dto.VariantId;
            inventory.Quantity = dto.Quantity ?? inventory.Quantity;
            inventory.Reserved = dto.Reserved ?? inventory.Reserved;
            inventory.Warehouse = dto.Warehouse;
            inventory.UpdatedAt = DateTime.Now;

            _unitOfWork.Inventories.Update(inventory);
            await _unitOfWork.SaveChangesAsync();


            return new InventoryResponseDTO
            {
                Id = inventory.Id,
                ProductId = inventory.ProductId,
                VariantId = inventory.VariantId,
                Quantity = inventory.Quantity,
                Reserved = inventory.Reserved,
                Warehouse = inventory.Warehouse,
                UpdatedAt = inventory.UpdatedAt,
                ProductName = inventory.Product?.Name
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var inventory = await _unitOfWork.Inventories.GetByIdAsync(id);
            if (inventory == null)
                return false;

            _unitOfWork.Inventories.Delete(inventory);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

    }
}
