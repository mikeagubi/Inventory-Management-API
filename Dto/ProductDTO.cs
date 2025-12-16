namespace SSAB_LIA_API.Dto
{
    public class ProductDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime DateArrived { get; set; }
        public bool IsDeleted { get; set; }
        public Guid ProductTypeId { get; set; }
        public string ProductTypeName { get; set; }
        public string? WarehouseSlotName { get; set; }

        public Guid? WarehouseSlotId { get; set; }
    }
}
