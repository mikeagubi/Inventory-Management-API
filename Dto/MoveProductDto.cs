namespace SSAB_LIA_API.Dto
{
    public class MoveProductDto
    {
        public Guid Id { get; set; }
        public Guid MoveTo { get; set; }
        public string UserId { get; set; }
    }
}
