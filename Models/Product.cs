namespace SSAB_LIA_API.Models
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime DateArrived { get; set; }
        public bool IsDeleted { get; set; } = false;
        public Guid ProductTypeId { get; set; }
        public Guid? WarehouseSlotId { get; set; }

        public Models.WarehouseSlot WarehouseSlot { get; set; }
        public Models.ProductType ProductType { get; set; }
    }
}
