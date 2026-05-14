using L4WebAPI.DTOs;
using L4WebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace L4WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet] // GET api/product
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("{id}")] // GET api/product/{id}
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound(new { Message = $"Produit avec l'ID {id} non trouvé" });

            return Ok(product);
        }

        [HttpGet("category/{categoryId}")] // GET api/product/category/{categoryId}
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetByCategory(int categoryId)
        {
            var products = await _productService.GetByCategoryAsync(categoryId);
            return Ok(products);
        }

        [HttpPost] // POST api/product
        public async Task<ActionResult<ProductDto>> Create([FromBody] ProductCreateDto dto)
        {
            var product = await _productService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [HttpPut("{id}")] // PUT api/product/{id}
        public async Task<ActionResult<ProductDto>> Update(int id, [FromBody] ProductUpdateDto dto)
        {
            var product = await _productService.UpdateAsync(id, dto);
            if (product == null)
                return NotFound(new { Message = $"Produit avec l'ID {id} non trouvé" });

            return Ok(product);
        }

        [HttpDelete("{id}")] // DELETE api/product/{id}
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productService.DeleteAsync(id);
            if (!result)
                return NotFound(new { Message = $"Produit avec l'ID {id} non trouvé" });

            return NoContent();
        }
    }
}
