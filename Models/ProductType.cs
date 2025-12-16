using System.Text.Json.Serialization;

namespace SSAB_LIA_API.Models
{
    public class ProductType
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; } = false;



        public ICollection<Models.Product> Products { get; set; }
    }
}
