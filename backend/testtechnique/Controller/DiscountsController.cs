using Microsoft.AspNetCore.Mvc;
using testtechnique.Models;
using testtechnique.Services;

namespace testtechnique.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountsController : ControllerBase
    {
        private readonly DiscountService _discountService;

        public DiscountsController(DiscountService discountService)
        {
            _discountService = discountService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Discount>>> GetDiscounts()
        {
            var discounts = await _discountService.GetAllDiscountsAsync();
            return Ok(discounts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Discount>> GetDiscount(int id)
        {
            var discount = await _discountService.GetDiscountByIdAsync(id);
            if (discount == null) return NotFound(new { message = "Remise introuvable" });
            return Ok(discount);
        }

        [HttpPost]
        public async Task<ActionResult<Discount>> PostDiscount([FromBody] Discount discount)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _discountService.CreateDiscountAsync(discount);
            return CreatedAtAction(nameof(GetDiscount), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutDiscount(int id, [FromBody] Discount discount)
        {
            var result = await _discountService.UpdateDiscountAsync(id, discount);
            if (!result) return NotFound(new { message = "Remise introuvable pour modification" });
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDiscount(int id)
        {
            var result = await _discountService.DeleteDiscountAsync(id);
            if (!result) return NotFound(new { message = "Remise introuvable pour suppression" });
            return Ok(new { message = "Remise supprimée avec succès" });
        }
    }
}