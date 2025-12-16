using System.ComponentModel.DataAnnotations;

namespace SSAB_LIA_API.Dto
{
    public class CreateProductDTO
    {
        public string? Name { get; set; }
        public string? UserId { get; set; }

        public DateTime? DateArrived { get; set; }
        public Guid ProductTypeId { get; set; }
        public Guid? WarehouseSlotId { get; set; }
        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
    }
}
