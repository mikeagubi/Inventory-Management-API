using Microsoft.AspNetCore.Mvc;
using SSAB_LIA_API.Data;
using SSAB_LIA_API.Models;

namespace SSAB_LIA_API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class EventHistoryController : ControllerBase
    {
        private readonly Data.EventHistoryManager _eventHistoryManager;

        public EventHistoryController(EventHistoryManager eventHistoryManager)
        {
            _eventHistoryManager = eventHistoryManager;
        }

        [HttpGet]
        public async Task<ActionResult<List<EventHistory>>> Get([FromQuery] int take = 200)
        {
            var data = await _eventHistoryManager.GetLatestAsync(take);
            return Ok(data);
        }


        //[HttpGet]
        //public async Task<List<Models.EventHistory>> GetProductHistories()
        //{
        //    var productHistories = await _productHistoryManager.GetProductHistory();
        //    return productHistories;
        //}

        //[HttpGet("{id}")]
        //public async Task<Models.EventHistory> GetProductHistoryAsync(Guid id)
        //{
        //    var productHistory = await _productHistoryManager.GetProductHistoryAsync(id);
        //    return productHistory;
        //}

        //[HttpPost]
        //public async Task AddProductHistorie([FromBody] Models.EventHistory eventHistory)
        //{
        //    await _eventHistoryManager.AddEventHistory(eventHistory);
        //}
    }
}
