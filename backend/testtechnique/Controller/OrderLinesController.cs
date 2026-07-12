using Microsoft.AspNetCore.Mvc;
using testtechnique.Models;
using testtechnique.Services;

namespace testtechnique.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderLinesController : ControllerBase
    {
        private readonly OrderLineService _orderLineService;

        public OrderLinesController(OrderLineService orderLineService)
        {
            _orderLineService = orderLineService;
        }

        // GET: api/orderlines/order/5
        [HttpGet("order/{orderId}")]
        public async Task<ActionResult<IEnumerable<OrderLine>>> GetOrderLines(int orderId)
        {
            var lines = await _orderLineService.GetLinesByOrderIdAsync(orderId);
            return Ok(lines);
        }

        // DELETE: api/orderlines/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderLine(int id)
        {
            try
            {
                var result = await _orderLineService.DeleteOrderLineAsync(id);
                if (!result) return NotFound(new { message = "Ligne de commande introuvable" });
                return Ok(new { message = "Ligne supprimée et totaux mis à jour" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}