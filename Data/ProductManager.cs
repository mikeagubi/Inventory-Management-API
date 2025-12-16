using System.Formats.Asn1;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SSAB_LIA_API.Dto;
using SSAB_LIA_API.Models;

namespace SSAB_LIA_API.Data
{
    public class ProductManager
    {
        private readonly MyDbContext _context;
        private readonly EventHistoryManager _eventHistoryManager;
        public ProductManager(MyDbContext context, EventHistoryManager eventHistoryManager)
        {
            _context = context;
            _eventHistoryManager = eventHistoryManager;
        }





        public async Task<List<ProductDTO>> GetProductsAsync()
        {
            var products = await _context.Products
                .Where(p => !p.IsDeleted)
                .Select(p => new ProductDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    DateArrived = p.DateArrived,
                    IsDeleted = p.IsDeleted,
                    ProductTypeId = p.ProductTypeId,
                    ProductTypeName = p.ProductType.Name,
                    WarehouseSlotId = p.WarehouseSlotId,
                    WarehouseSlotName = p.WarehouseSlot != null ? p.WarehouseSlot.SlotName : null,
                }).ToListAsync();

            return products;
        }


        public async Task<ProductDTO> GetProductByIdAsync(Guid id)
        {
            var product = await _context.Products
                .Where(p => p.Id == id && !p.IsDeleted)
                .Select(p => new ProductDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    DateArrived = p.DateArrived,
                    IsDeleted = p.IsDeleted,
                    ProductTypeId = p.ProductTypeId,
                    ProductTypeName = p.ProductType.Name,
                    WarehouseSlotId = p.WarehouseSlotId,
                    WarehouseSlotName = p.WarehouseSlot != null ? p.WarehouseSlot.SlotName : null
                }).FirstOrDefaultAsync();

            return product;
        }

        public async Task CreateProductAsync(CreateProductDTO dto)
        {
            var createdList = new List<Product>();
            var slot = await _context.WarehouseSlots
                .Include(s => s.Products.Where(p => !p.IsDeleted))
                .FirstOrDefaultAsync(s => s.Id == dto.WarehouseSlotId);

            int currentCount = slot.Products.Count();
            if (currentCount + dto.Quantity > slot.SlotSize)
            {
                throw new InvalidOperationException(
                    $"slot {slot.SlotName} cant hold more than {slot.SlotSize} products," +
                    $"there is totaly ({slot.SlotSize - currentCount}) slots left");
            }

            for (int i = 0; i < dto.Quantity; i++)
            {
                var product = new Product
                {
                    Id = Guid.NewGuid(),
                    Name = Random.Shared.Next(10000000, 99999999).ToString(),
                    DateArrived = DateTime.UtcNow,
                    IsDeleted = false,
                    ProductTypeId = dto.ProductTypeId,
                    WarehouseSlotId = dto.WarehouseSlotId
                };

                _context.Products.Add(product);
                createdList.Add(product);
            }

            await _context.SaveChangesAsync();

            foreach (var product in createdList)
            {
                await _eventHistoryManager.CreateHistoryNew(
                    dto.UserId,
                    product.Id,
                    EntityType.Product,
                    ActionType.Create);
            }

            await _context.SaveChangesAsync();
        }



        public async Task<bool> DeleteProduct(Guid id, string userId)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            var oldValue = JsonSerializer.Serialize(product.IsDeleted);
            product.IsDeleted = true;

            if (product == null) 
                return false;

            await _context.SaveChangesAsync();
            var newValue = JsonSerializer.Serialize(product.IsDeleted);

            await _eventHistoryManager.CreateHistoryEdit(
                userId,
                product.Id,
                EntityType.Product,
                ActionType.Delete,
                oldValue,
                newValue
            );

            await _context.SaveChangesAsync();
            return true;
        }



        public async Task<bool> ChangeProductTypeAsync(Guid productId, Guid newProductTypeId, string userId)
        {
            var product = await _context.Products.FindAsync(productId);

            var oldValue = JsonSerializer.Serialize(product.ProductTypeId);

            product.ProductTypeId = newProductTypeId;

            await _context.SaveChangesAsync();

            var newValue = JsonSerializer.Serialize(product.ProductTypeId);

            await _eventHistoryManager.CreateHistoryEdit(

                userId,
                product.Id,
                EntityType.Product,
                ActionType.Update,
                oldValue,
                newValue
            );

            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<List<ProductDTO>> SearchProductsAsync(string searchBy, string searchTerm)
        {
            var query = _context.Products
                .Where(p => !p.IsDeleted);

            query = searchBy.ToLower() switch
            {
                "name" => query.Where(p => p.Name == searchTerm),
                "slot" => query.Where(p => p.WarehouseSlot != null && p.WarehouseSlot.SlotName == searchTerm),
                "type" => query.Where(p => p.ProductType != null && p.ProductType.Name == searchTerm),
                _ => query
            };

            var products = await query
                .Select(p => new ProductDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    DateArrived = p.DateArrived,
                    IsDeleted = p.IsDeleted,
                    ProductTypeId = p.ProductTypeId,
                    ProductTypeName = p.ProductType.Name,
                    WarehouseSlotId = p.WarehouseSlotId,
                    WarehouseSlotName = p.WarehouseSlot != null ? p.WarehouseSlot.SlotName : null
                })
                .ToListAsync();

            return products;
        }


        public async Task<bool> UpdateProductAsync(UpdateProductDto dto, string userId)
        {
            var existing = await _context.Products.FindAsync(dto.Id);

            if (existing == null)
                return false;

            var oldValue = JsonSerializer.Serialize(existing);
            var newValue = JsonSerializer.Serialize(dto);
            if (existing.Name != dto.Name)
            {
                await _eventHistoryManager.CreateHistoryEdit(
                    userId,
                    existing.Id,
                    EntityType.Product,
                    ActionType.Rename,
                    existing.Name,
                    dto.Name);
            }
            if (existing.WarehouseSlotId != dto.WarehouseSlotId)
            {
                var newSLot = await _context.WarehouseSlots
                    .FirstOrDefaultAsync(s => s.Id == dto.WarehouseSlotId);
                var oldSlot = await _context.WarehouseSlots
                    .FirstOrDefaultAsync(s => s.Id == existing.WarehouseSlotId);
                await _eventHistoryManager.CreateHistoryEdit(
                    userId,
                    existing.Id,
                    EntityType.Product,
                    ActionType.Move,
                    oldSlot.SlotName,
                    newSLot.SlotName);
            }
            if (existing.ProductTypeId != dto.ProductTypeId)
            {
                var newType = await _context.ProductTypes
                    .FirstOrDefaultAsync(pt => pt.Id == dto.ProductTypeId);
                var oldType = await _context.ProductTypes
                    .FirstOrDefaultAsync(pt => pt.Id == existing.ProductTypeId);
                await _eventHistoryManager.CreateHistoryEdit(
                    userId,
                    existing.Id,
                    EntityType.Product,
                    ActionType.Update,
                    oldType.Name,
                    newType.Name);
            }
            if (existing.DateArrived != dto.DateArrived)
            {
                await _eventHistoryManager.CreateHistoryEdit(
                    userId,
                    existing.Id,
                    EntityType.Product,
                    ActionType.Update,
                    oldValue,
                    newValue);
            }
            existing.Name = dto.Name;
            existing.ProductTypeId = dto.ProductTypeId;
            existing.WarehouseSlotId = dto.WarehouseSlotId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task MoveProduct(Dto.MoveProductDto dto)
        {
            if (dto != null)
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == dto.Id);


                await _eventHistoryManager.CreateHistoryEdit(
                    dto.UserId,
                    dto.Id,
                    EntityType.Product,
                    ActionType.Move,
                    product.WarehouseSlotId.ToString(),
                    dto.MoveTo.ToString());

                product.WarehouseSlotId = dto.MoveTo;

                _context.SaveChangesAsync();

            }

        }



    }
}

