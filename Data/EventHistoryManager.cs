using Microsoft.EntityFrameworkCore;
using SSAB_LIA_API.Models;
using System.Text.Json;

namespace SSAB_LIA_API.Data
{
    public class EventHistoryManager
    {

        private readonly MyDbContext _context;
        private readonly EventHistoryManager _eventHistoryManager;

        public EventHistoryManager(MyDbContext context)
        {
            _context = context;
        }

        public async Task CreateHistoryNew(string userId, Guid entityId, EntityType entityType, ActionType actionType)
        {
            var history = new EventHistory
            {
                Id = Guid.NewGuid(),
                Entity = entityType,
                EntityId = entityId,
                Action = actionType,
                OldValue = null,
                NewValue = null,
                Timestamp = DateTime.UtcNow,
                UserId = userId
            };

            _context.EventHistorys.Add(history);
        }

        public async Task CreateHistoryEdit
            (string userId, Guid entityId, EntityType entityType, ActionType actionType, string oldValue, string newValue)
        {
            var history = new EventHistory
            {
                Id = Guid.NewGuid(),
                Entity = entityType,
                EntityId = entityId,
                Action = actionType,
                OldValue = oldValue,
                NewValue = newValue,
                Timestamp = DateTime.UtcNow,
                UserId = userId
            };

            _context.EventHistorys.Add(history);
        }


        // Hämtar de senaste händelserna för historiksidan.
        // Sorterar fallande på Timestamp (nyast först), begränsar antal med 'take' (standard 200)
        // och kör databasanropet asynkront.
        public async Task<List<EventHistory>> GetLatestAsync(int take = 200)
        {
            return await _context.EventHistorys
                .OrderByDescending(e => e.Timestamp)
                .Take(take)
                .ToListAsync();
        }

        

    }
}
