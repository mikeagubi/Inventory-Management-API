namespace SSAB_LIA_API.Models
{
    public class Warehouse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int SlotKap { get; set; }
        public bool IsDeleted { get; set; }

        public ICollection<WarehouseSlot> WarehouseSlots { get; set; }

    }
}
