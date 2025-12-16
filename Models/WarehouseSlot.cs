namespace SSAB_LIA_API.Models
{
    public class WarehouseSlot
    {
        public Guid Id { get; set; }
        public string SlotName { get; set; }
        public int SlotSize { get; set; }
        public Guid WarehouseId { get; set; }
        public bool IsDeleted { get; set; }


        public Models.Warehouse Warehouse { get; set; }
        public ICollection<Models.Product> Products { get; set; }

    }
}
