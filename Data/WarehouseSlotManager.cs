using Microsoft.EntityFrameworkCore;
using SSAB_LIA_API.Dto;
using SSAB_LIA_API.Models;

namespace SSAB_LIA_API.Data
{
    public class WarehouseSlotManager
    {
        private readonly MyDbContext _context;
        private readonly EventHistoryManager _eventHistoryManager;

        public WarehouseSlotManager(MyDbContext context, EventHistoryManager eventHistoryManager)
        {
            _context = context;
            _eventHistoryManager = eventHistoryManager;
        }

        public async Task<List<Models.WarehouseSlot>> GetWarehouseSlots()
        {
            List<Models.WarehouseSlot> warehouseSlots = await _context.WarehouseSlots.ToListAsync();
            return warehouseSlots;
        }

        public async Task<Models.WarehouseSlot> GetWarehouseSlotAsync(Guid id)
        {
            var warehouseSlot = await _context.WarehouseSlots.FindAsync(id);
            return warehouseSlot;
        }

        public async Task RemoveSlotsAsync(ToRemoveDto toRemove)
        {
            foreach (var id in toRemove.EntityId)
            {
                var slot = await _context.WarehouseSlots.FindAsync(id);
                if (slot != null)
                {
                   
                    _eventHistoryManager.CreateHistoryEdit(
                        toRemove.UserId, slot.Id, EntityType.Slot, ActionType.Delete, slot.WarehouseId.ToString(), null);

                    slot.IsDeleted = true;

                    //_context.WarehouseSlots.Remove(slot);
                }
            }
            await _context.SaveChangesAsync();


        }

        public async Task<List<WarehouseSlotDto>> GetWarehouseSlotsAsync()
        {
            return await _context.WarehouseSlots
                .Select(ws => new WarehouseSlotDto
                {
                    Id = ws.Id,
                    SlotName = ws.SlotName,
                    SlotSize = ws.SlotSize,
                    ProductCount = ws.Products.Count
                }).ToListAsync();
        }

        public async Task AddWarehouseSlot(Models.WarehouseSlot warehouseSlot, string? userId = null)
        {
            await _context.WarehouseSlots.AddAsync(warehouseSlot);
            await _context.SaveChangesAsync(); 

            if (!string.IsNullOrWhiteSpace(userId))
            {
                _eventHistoryManager.CreateHistoryEdit(
                    userId,
                    warehouseSlot.Id,
                    EntityType.Slot,
                    ActionType.Create,
                    warehouseSlot.WarehouseId.ToString(),
                    null
                );
            }
        }



    }
}
