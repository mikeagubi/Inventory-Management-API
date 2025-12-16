using Microsoft.AspNetCore.Mvc;
using SSAB_LIA_API.Dto;

namespace SSAB_LIA_API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]

    public class WarehouseSlotController : ControllerBase
    {
        private readonly Data.WarehouseSlotManager _warehouseSlotManager;

        public WarehouseSlotController(Data.WarehouseSlotManager warehouseSlotManager) 
        { 
            _warehouseSlotManager = warehouseSlotManager;
        }

        [HttpGet]
        public async Task<List<Models.WarehouseSlot>> GetWarehouseSlots()
        {
            var warehouseSlots = await _warehouseSlotManager.GetWarehouseSlots();
            return warehouseSlots;
        }

        [HttpGet("dto")]
        public async Task<ActionResult<List<WarehouseSlotDto>>> GetAllSlotsAsync()
        {
            var warehouseSlots = await _warehouseSlotManager.GetWarehouseSlotsAsync();
            if (!warehouseSlots.Any())
            {
                return NotFound();
            }
            return Ok(warehouseSlots);
        }

        [HttpGet("{id}")]
        public async Task<Models.WarehouseSlot> GetWarehouseSlotAsync(Guid id)
        {
            var warehouseSlot = await _warehouseSlotManager.GetWarehouseSlotAsync(id);
            return warehouseSlot;
        }


        [HttpPost("removeslots")]
        public async Task RemoveSlotsAsync(Dto.ToRemoveDto toRemove)
        {
            await _warehouseSlotManager.RemoveSlotsAsync(toRemove);
        }

        [HttpPost]
        public async Task PostWarehouseSlot([FromBody] Models.WarehouseSlot warehouseSlot, [FromQuery] string? userId)
        {
            await _warehouseSlotManager.AddWarehouseSlot(warehouseSlot, userId);
        }

    }
}
