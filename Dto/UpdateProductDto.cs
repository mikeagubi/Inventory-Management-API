namespace SSAB_LIA_API.Dto
{
    public class UpdateProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime DateArrived { get; set; }
        public Guid ProductTypeId { get; set; }
        public Guid? WarehouseSlotId { get; set; }
    }
}
