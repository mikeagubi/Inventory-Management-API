using Microsoft.AspNetCore.Mvc;
using SSAB_LIA_API.Data;
using SSAB_LIA_API.Dto;

namespace SSAB_LIA_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductTypeController : ControllerBase
    {
        private readonly ProductTypeManager _productTypeManager;

        public ProductTypeController(ProductTypeManager productTypeManager)
        {
            _productTypeManager = productTypeManager;
        }

       

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductTypeDTO>>> GetProductTypes()
        {
            var dtos = await _productTypeManager.GetProductTypesAsync();
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductTypeDTO>> GetProductType(Guid id)
        {
            var dto = await _productTypeManager.GetProductTypeByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }


        [HttpPost]
        public async Task<ActionResult> CreateProductType([FromBody] CreateProductTypeDTO dto)
        {
            // Returnera det man skapade, inte inkommande dto
            var created = await _productTypeManager.CreateProductTypeAsync(dto);
            return Ok(created);
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductTypeAsync(Guid id, [FromQuery] string userId)
        {
            var deleted = await _productTypeManager.DeleteProductType(id, userId);
            if(!deleted)
                return NotFound();

            return NoContent();
        }







    }
}
