using L4WebAPI.DTOs;
using L4WebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace L4WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SaleController : ControllerBase
    {
        private readonly ISaleService _saleService;

        public SaleController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        [HttpGet] // GET api/sale
        public async Task<ActionResult<IEnumerable<SaleDto>>> GetAll()
        {
            var sales = await _saleService.GetAllAsync();
            return Ok(sales);
        }

        [HttpGet("{id}")] // GET api/sale/{id}
        public async Task<ActionResult<SaleDto>> GetById(int id)
        {
            var sale = await _saleService.GetByIdAsync(id);
            if (sale == null)
                return NotFound(new { Message = $"Vente avec l'ID {id} non trouvée" });

            return Ok(sale);
        }

        [HttpPost] // POST api/sale
        public async Task<ActionResult<SaleDto>> Create([FromBody] SaleCreateDto dto)
        {
            var sale = await _saleService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = sale.Id }, sale);
        }

        [HttpDelete("{id}")] // DELETE api/sale/{id}
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _saleService.DeleteAsync(id);
            if (!result)
                return NotFound(new { Message = $"Vente avec l'ID {id} non trouvée" });

            return NoContent();
        }
    }
}
