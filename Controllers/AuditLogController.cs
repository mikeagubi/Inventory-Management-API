using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using SSAB_LIA_API.Data;
using SSAB_LIA_API.Dto;
using SSAB_LIA_API.Models;

namespace SSAB_LIA_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogController : ControllerBase
    {
        private readonly AuditLogManager _manager;
        private readonly MyDbContext _db;

        public AuditLogController(AuditLogManager manager, MyDbContext db)
        {
            _manager = manager;
            _db = db;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<AuditLog>>> Get([FromQuery, Range(1, 500)] int take = 200)
        {
            var list = await _db.AuditLogs
                .AsNoTracking()                         
                .OrderByDescending(a => a.HappenedAt)   // nyast först
                .Take(take)
                .ToListAsync();

            return Ok(list);
        }

        
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AuditLogDto dto)
        {
            if (dto == null) return BadRequest("Body is required.");
            if (string.IsNullOrWhiteSpace(dto.EntityType)) return BadRequest("entityType is required.");
            if (string.IsNullOrWhiteSpace(dto.Action)) return BadRequest("action is required.");

            await _manager.LogAction(dto.UserId, dto.EntityType, dto.EntityId, dto.Action, dto.Details);
            return Ok(); // 200 räcker här
        }

       
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var row = await _db.AuditLogs.FindAsync(id);
            if (row == null) return NotFound();

            _db.AuditLogs.Remove(row);
            await _db.SaveChangesAsync();
            return NoContent(); // 204
        }
    }
}
