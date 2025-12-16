using Microsoft.EntityFrameworkCore;
using SSAB_LIA_API.Dto;
using SSAB_LIA_API.Models;

namespace SSAB_LIA_API.Data
{
    public class WarehouseManager
    {

        private readonly MyDbContext _context;
        private readonly EventHistoryManager _eventHistoryManager;


        public WarehouseManager(MyDbContext context, EventHistoryManager eventHistoryManager)
        {
            _context = context;
            _eventHistoryManager = eventHistoryManager;
        }


        public async Task<List<Models.Warehouse>> GetWarehouses()
        {
            List<Models.Warehouse> warehouses = await _context.Warehouses.ToListAsync();
            return warehouses;
        }

        public async Task<Models.Warehouse> GetWarehouseAsync(Guid id)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);
            return warehouse;
        }

        public async Task<List<WarehouseDto>> GetWarehouseStackAsync()
        {
            var warehousesDto = await _context.Warehouses
                .Where(w => !w.IsDeleted)
                .Select(w => new WarehouseDto
                {
                    Id = w.Id,
                    Name = w.Name,
                    SlotKap = w.SlotKap,
                    WarehouseSlots = w.WarehouseSlots
                        .Where(s => !s.IsDeleted)
                        .Select(s => new WarehouseSlotDto
                        {
                            Id = s.Id,
                            SlotName = s.SlotName,
                            SlotSize = s.SlotSize,
                            ProductCount = s.Products.Count(p => !p.IsDeleted)
                        }).ToList()
                }).ToListAsync();

            return warehousesDto;
        }

        public async Task UpdateWarehouseAsync(Models.Warehouse WarehouseEdit, string userId)
        {
            var warehouse = await _context.Warehouses
                .Include(w => w.WarehouseSlots)
                .FirstOrDefaultAsync(w => w.Id == WarehouseEdit.Id);

            if(warehouse.Name != WarehouseEdit.Name)
            {
                await _eventHistoryManager.CreateHistoryEdit
                    (userId, warehouse.Id, EntityType.Warehouse, ActionType.Rename, warehouse.Name, WarehouseEdit.Name);
                warehouse.Name = WarehouseEdit.Name;
            }
            if(warehouse.SlotKap != WarehouseEdit.SlotKap)
            {
                await _eventHistoryManager.CreateHistoryEdit
                    (userId, warehouse.Id, EntityType.Warehouse, ActionType.Resize, warehouse.SlotKap.ToString(), WarehouseEdit.SlotKap.ToString());
                warehouse.SlotKap = WarehouseEdit.SlotKap;
            }

            foreach (var slot in WarehouseEdit.WarehouseSlots)
            {
                var existingSlot = warehouse.WarehouseSlots
                    .FirstOrDefault(s => s.Id == slot.Id);

                if (existingSlot != null && slot.Id != Guid.Empty)
                {
                    if(existingSlot.SlotName != slot.SlotName)
                    {
                        await _eventHistoryManager.CreateHistoryEdit
                            (userId, slot.Id, EntityType.Slot, ActionType.Rename, existingSlot.SlotName, slot.SlotName);
                        existingSlot.SlotName = slot.SlotName;
                    }
                    if(existingSlot.SlotSize != slot.SlotSize)
                    {
                        await _eventHistoryManager.CreateHistoryEdit
                            (userId, slot.Id, EntityType.Slot, ActionType.Resize, existingSlot.SlotSize.ToString(), slot.SlotSize.ToString());
                        existingSlot.SlotSize = slot.SlotSize;
                    }
                }
                else
                {
                    var newSlot = new WarehouseSlot
                    {
                        Id = Guid.NewGuid(),
                        SlotName = slot.SlotName,
                        SlotSize = slot.SlotSize,
                        IsDeleted = false
                    };

                    _context.Entry(newSlot).State = EntityState.Added;
                    await _eventHistoryManager.CreateHistoryNew(userId, newSlot.Id, EntityType.Slot, ActionType.Create);
                    warehouse.WarehouseSlots.Add(newSlot); // nytt
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task AddWarehouse(Models.Warehouse warehouse, string userId)
        {
            await _eventHistoryManager.CreateHistoryNew(userId, warehouse.Id, EntityType.Warehouse, ActionType.Create);
            foreach (var slot in warehouse.WarehouseSlots)
            {
                await _eventHistoryManager.CreateHistoryNew(userId, slot.Id, EntityType.Slot, ActionType.Create);
            }

            await _context.Warehouses.AddAsync(warehouse);
            await _context.SaveChangesAsync();

        }

        public async Task RemoveWarehouse(Dto.ToRemoveDto toRemove)
        {
            var warehouse = await _context.Warehouses
            .Include(w => w.WarehouseSlots)
            .FirstOrDefaultAsync(w => w.Id == toRemove.EntityId[0]);

            //if (warehouse.WarehouseSlots.Any(s => s.Products.Any()))  // Fixa vid tillfälle 
            //{
            //    Console.WriteLine("Products in slots");
            //    return;
            //}

            warehouse.IsDeleted = true;

            try
            {
                await _eventHistoryManager.CreateHistoryEdit(
                toRemove.UserId,
                warehouse.Id,
                EntityType.Warehouse,
                ActionType.Delete,
                warehouse.Name,  
                null);

                foreach (var slot in warehouse.WarehouseSlots)
                {
                    await _eventHistoryManager.CreateHistoryEdit(
                    toRemove.UserId,
                    slot.Id,
                    EntityType.Slot,
                    ActionType.Delete,
                    $"{warehouse.Name} / {slot.SlotName}",  
                    null);
                }

                //_context.WarehouseSlots.RemoveRange(warehouse.WarehouseSlots);
                //_context.Warehouses.Remove(warehouse);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("Problem");
                // Här kan du logga ex.InnerException.Message för detaljer
            }
        }

        public async Task<int> GetProductCountAsync(Guid slotId)
        {
            return await _context.Products
                .Where(p => p.WarehouseSlotId == slotId)
                .CountAsync();
        }
    }
}
