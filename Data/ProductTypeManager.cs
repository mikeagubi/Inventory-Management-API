using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SSAB_LIA_API.Dto;
using SSAB_LIA_API.Models;

namespace SSAB_LIA_API.Data
{
    public class ProductTypeManager
    {
        private readonly MyDbContext _context;
        private readonly EventHistoryManager _eventHistoryManager;

        public ProductTypeManager(MyDbContext context, EventHistoryManager eventHistoryManager)
        {
            _context = context;
            _eventHistoryManager = eventHistoryManager;
        }

  

        public async Task<List<ProductTypeDTO>> GetProductTypesAsync()
        {
            var productTypeDto = await _context.ProductTypes
                .Where(pt => !pt.IsDeleted)
                .Select(pt => new ProductTypeDTO
                {
                    Id = pt.Id,
                    Name = pt.Name,
                    Description = pt.Description,
                    IsDeleted = pt.IsDeleted,
                    Products = pt.Products
                        .Where(p => !p.IsDeleted && !p.WarehouseSlot.IsDeleted)
                        .Select(p => new ProductDTO
                        {
                            Id = p.Id,
                            Name = p.Name,
                            DateArrived = p.DateArrived,
                            IsDeleted = p.IsDeleted,
                            ProductTypeId = p.ProductTypeId,
                            ProductTypeName = pt.Name,
                            WarehouseSlotId = p.WarehouseSlotId,
                            WarehouseSlotName = p.WarehouseSlot.SlotName
                        }).ToList()
                }).ToListAsync();

            return productTypeDto;
        }



        public async Task<ProductTypeDTO> GetProductTypeByIdAsync(Guid id)
        {
            var productTypeDto = await _context.ProductTypes
                .Where(pt => pt.Id == id && !pt.IsDeleted)
                .Select(pt => new ProductTypeDTO
                {
                    Id = pt.Id,
                    Name = pt.Name,
                    Description = pt.Description,
                    IsDeleted = pt.IsDeleted,
                    Products = pt.Products
                        .Where(p => !p.IsDeleted && !p.WarehouseSlot.IsDeleted)
                        .Select(p => new ProductDTO
                        {
                            Id = p.Id,
                            Name = p.Name,
                            DateArrived = p.DateArrived,
                            IsDeleted = p.IsDeleted,
                            ProductTypeId = p.ProductTypeId,
                            ProductTypeName = pt.Name,
                            WarehouseSlotId = p.WarehouseSlotId,
                            WarehouseSlotName = p.WarehouseSlot.SlotName
                        }).ToList()
                })
                .FirstOrDefaultAsync(); 

            return productTypeDto;
        }




        public async Task<ProductType> CreateProductTypeAsync(CreateProductTypeDTO dto)
        {
            var productType = new ProductType
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description,
                IsDeleted = false
            };

            _context.ProductTypes.Add(productType);
            await _context.SaveChangesAsync();
            await _eventHistoryManager.CreateHistoryNew(
                dto.UserId,
                productType.Id,
                EntityType.ProductType,
                ActionType.Create
            );

            await _context.SaveChangesAsync();

            return productType;
        }


        public async Task<bool> DeleteProductType(Guid id, string userId)
        {
            var productType = await _context.ProductTypes
                .FirstOrDefaultAsync(pt => pt.Id == id && !pt.IsDeleted);

            var oldValue = JsonSerializer.Serialize(productType.IsDeleted);
            productType.IsDeleted = true;
            await _context.SaveChangesAsync();
            var newValue = JsonSerializer.Serialize(productType.IsDeleted);

            await _eventHistoryManager.CreateHistoryEdit(
                userId,
                productType.Id,
                EntityType.ProductType,
                ActionType.Delete,
                oldValue,
                newValue
            );

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
