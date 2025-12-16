using SSAB_LIA_API.Models;

namespace SSAB_LIA_API.Dto
{
    public class ProductTypeDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; }
        public List<ProductDTO> Products { get; set; } = new();
    }
}
