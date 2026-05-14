using L4WebAPI.DTOs;
using L4WebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace L4WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet] // GET api/category
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
        {
            var categories = await _categoryService.GetAllAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")] // GET api/category/{id}
        public async Task<ActionResult<CategoryDto>> GetById(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null)
                return NotFound(new { Message = $"Catégorie avec l'ID {id} non trouvée" });

            return Ok(category);
        }

        [HttpPost] // POST api/category
        public async Task<ActionResult<CategoryDto>> Create([FromBody] CategoryCreateDto dto)
        {
            var category = await _categoryService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [HttpPut("{id}")] // PUT api/category/{id}
        public async Task<ActionResult<CategoryDto>> Update(int id, [FromBody] CategoryUpdateDto dto)
        {
            var category = await _categoryService.UpdateAsync(id, dto);
            if (category == null)
                return NotFound(new { Message = $"Catégorie avec l'ID {id} non trouvée" });

            return Ok(category);
        }

        [HttpDelete("{id}")] // DELETE api/category/{id}
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _categoryService.DeleteAsync(id);
            if (!result)
                return NotFound(new { Message = $"Catégorie avec l'ID {id} non trouvée" });

            return NoContent();
        }
    }
}
