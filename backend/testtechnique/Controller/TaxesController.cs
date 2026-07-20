using Microsoft.AspNetCore.Mvc;
using testtechnique.Models;
using testtechnique.Services;

namespace testtechnique.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaxesController : ControllerBase
    {
        private readonly TaxService _taxService;

        public TaxesController(TaxService taxService)
        {
            _taxService = taxService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tax>>> GetTaxes()
        {
            var taxes = await _taxService.GetAllTaxesAsync();
            return Ok(taxes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tax>> GetTax(int id)
        {
            var tax = await _taxService.GetTaxByIdAsync(id);
            if (tax == null) return NotFound(new { message = "Taxe introuvable" });
            return Ok(tax);
        }

        [HttpPost]
        public async Task<ActionResult<Tax>> PostTax([FromBody] Tax tax)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var createdTax = await _taxService.CreateTaxAsync(tax);
            return CreatedAtAction(nameof(GetTax), new { id = createdTax.Id }, createdTax);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTax(int id, [FromBody] Tax tax)
        {
            var result = await _taxService.UpdateTaxAsync(id, tax);
            if (!result) return NotFound(new { message = "Taxe introuvable pour modification" });
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTax(int id)
        {
            var result = await _taxService.DeleteTaxAsync(id);
            if (!result) return NotFound(new { message = "Taxe introuvable pour suppression" });
            return Ok(new { message = "Taxe supprimée avec succès" });
        }
    }
}