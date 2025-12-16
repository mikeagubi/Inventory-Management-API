using Microsoft.AspNetCore.Mvc;
using SSAB_LIA_API.Data;
using SSAB_LIA_API.Dto;

namespace SSAB_LIA_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductManager _productManager;
        public ProductController(ProductManager productManager)
        {
            _productManager = productManager;
        }




        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetProducts()
        {
            var dtos = await _productManager.GetProductsAsync();
            return Ok(dtos);
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> GetProduct(Guid id)
        {
            var dto = await _productManager.GetProductByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }


        

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDTO dto)
        {
            try
            {
                await _productManager.CreateProductAsync(dto);
                return Ok($"Product {dto.Name} created successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(Guid id, [FromQuery] string userId)
        {
            var deleted = await _productManager.DeleteProduct(id, userId);
            if (!deleted)
                return NotFound();

            return NoContent();
        }


        [HttpPut("{id}/change-type")]
        public async Task<ActionResult> ChangeProductType(Guid id, [FromBody] Guid newProductTypeId, [FromQuery]string userId)
        {
            var updatedProduct = await _productManager.ChangeProductTypeAsync(id, newProductTypeId, userId);
            return Ok(updatedProduct);
        }


        [HttpGet("search")]
        public async Task<ActionResult<List<ProductDTO>>> SearchProducts(
            [FromQuery] string searchBy, 
            [FromQuery] string searchTerm)
        {
            if(string.IsNullOrWhiteSpace(searchTerm))
                return Ok(new List<ProductDTO>());

            var products = await _productManager.SearchProductsAsync(searchBy, searchTerm);
            return Ok(products);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] UpdateProductDto updatedProduct, [FromQuery] string userId)
        {
            if (updatedProduct == null)
                return BadRequest("Product is null");

            if (id != updatedProduct.Id)
                return BadRequest("ID mismatch");

            var success = await _productManager.UpdateProductAsync(updatedProduct, userId);

            if (!success)
                return NotFound();

            return Ok(success);
        }



        [HttpPost("move")]
        public async Task MoveProduct([FromBody] MoveProductDto dto)
        {
            await _productManager.MoveProduct(dto);

        }


    }
}
