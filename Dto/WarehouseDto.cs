namespace SSAB_LIA_API.Dto
{
    public class WarehouseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int SlotKap { get; set; }
        public string? UserId { get; set; }

        public List<WarehouseSlotDto> WarehouseSlots { get; set; }
    }
}
