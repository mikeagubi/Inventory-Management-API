using SSAB_LIA_API.Models;

namespace SSAB_LIA_API.Data
{
    public class AuditLogManager
    {
        private readonly MyDbContext _context;

        public AuditLogManager(MyDbContext context)
        {
            _context = context;
        }


        public async Task LogAction(
    string? userId,           
    string entityType,
    Guid? entityId,
    string action,
    string? details = null)
        {
            var log = new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = userId,      
                EntityType = entityType,
                EntityId = entityId,
                Action = action,
                Details = details,
                HappenedAt = DateTimeOffset.UtcNow
            };

            await _context.AuditLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }

    }
}
