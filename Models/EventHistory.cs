namespace SSAB_LIA_API.Models
{
    public enum EntityType
    {
        Warehouse = 0,
        Slot = 1,
        Product = 2,
        ProductType = 3
    }

    public enum ActionType
    {   
        Create = 0,
        Update = 1,
        Rename = 2,
        Resize = 3,
        Move = 4,
        Delete = 5
    }

    public class EventHistory
    {
        public Guid Id { get; set; }

        public EntityType Entity { get; set; }
        public Guid EntityId { get; set; }

        public ActionType Action { get; set; }

        // Kan vara JSON eller serialiserat objekt för att hålla gamla/nya värden
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }

        public DateTime Timestamp { get; set; }
        public string UserId { get; set; }

        public string? Note { get; set; }
    }
}
