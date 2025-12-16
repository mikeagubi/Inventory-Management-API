using Microsoft.AspNetCore.Mvc;
using SSAB_LIA_API.Data;
using SSAB_LIA_API.Dto;
using SSAB_LIA_API.Models;

namespace SSAB_LIA_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseController : ControllerBase
    {
        private readonly Data.WarehouseManager _warehouseManager;

        public WarehouseController(Data.WarehouseManager warehouseManager)
        {
            _warehouseManager = warehouseManager;
        }

        [HttpGet]
        public async Task<List<Models.Warehouse>> GetWareHouses()
        {
            var warehuses = await _warehouseManager.GetWarehouses();
            return warehuses;
        }

        [HttpGet("stack")]
        public async Task<List<Dto.WarehouseDto>> GetWarehouseStackAsync()
        {

            return await _warehouseManager.GetWarehouseStackAsync();


        }

        [HttpGet("{id}")]
        public async Task<Models.Warehouse> GetWarehouseAsync(Guid id)
        {
            var warehouse = await _warehouseManager.GetWarehouseAsync(id);
            return warehouse;
        }

        [HttpPost]
        public async Task PostWarehouse([FromBody] Dto.WarehouseDto warehouseDto)
        {
            var warehouse = new Warehouse
            {
                Id = Guid.NewGuid(),
                Name = warehouseDto.Name,
                SlotKap = warehouseDto.SlotKap,
                IsDeleted = false,
                WarehouseSlots = warehouseDto.WarehouseSlots
            .Select(s => new WarehouseSlot
            {
                Id = Guid.NewGuid(),
                SlotName = s.SlotName,
                SlotSize = s.SlotSize,
                IsDeleted = false
            })
            .ToList()
            };


            await _warehouseManager.AddWarehouse(warehouse, warehouseDto.UserId);
        }

        [HttpPost("update")]
        public async Task UpdateWarehouse([FromBody] Dto.WarehouseDto warehouseDto)
        {

            var warehouse = new Warehouse
            {
                Id = warehouseDto.Id,
                Name = warehouseDto.Name,
                SlotKap = warehouseDto.SlotKap,
                WarehouseSlots = warehouseDto.WarehouseSlots
                .Select(s => new WarehouseSlot
                {
                    Id = s.Id,
                    SlotName = s.SlotName,
                    SlotSize = s.SlotSize
                })
                .ToList()
            };


            await _warehouseManager.UpdateWarehouseAsync(warehouse, warehouseDto.UserId);
        }

        [HttpPost("removewarehouse")]
        public async Task RemoveWarehouse([FromBody] Dto.ToRemoveDto toRemove)
        {

            await _warehouseManager.RemoveWarehouse(toRemove);
        }
    }
}
