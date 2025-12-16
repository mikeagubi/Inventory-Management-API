namespace SSAB_LIA_API.Dto
{
    public class AuditLogDto
    {
        public Guid Id { get; set; }                
        public string? UserId { get; set; }          
        public string EntityType { get; set; } = ""; 
        public Guid? EntityId { get; set; }         
        public string Action { get; set; } = "";     
        public string? Details { get; set; }         
        public DateTimeOffset HappenedAt { get; set; }
    }
}
