namespace SSAB_LIA_API.Dto
{
    public class WarehouseSlotDto
    {
        public Guid Id { get; set; }
        public string SlotName { get; set; }
        public int SlotSize { get; set; }
        public int ProductCount { get; set; }
    }
}
