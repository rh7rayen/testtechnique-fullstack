using Microsoft.AspNetCore.Mvc;
using testtechnique.Models;
using testtechnique.Services;

namespace testtechnique.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LivraisonController : ControllerBase
    {
        private readonly LivraisonService _livraisonService;

        public LivraisonController(LivraisonService livraisonService)
        {
            _livraisonService = livraisonService;
        }

        // GET : api/livraison
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Livraison>>> GetLivraisons()
        {
            var livraisons = await _livraisonService.GetAllLivraisonsAsync();
            return Ok(livraisons);
        }

        // GET : api/livraison/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Livraison>> GetLivraison(int id)
        {
            var livraison = await _livraisonService.GetLivraisonByIdAsync(id);

            if (livraison == null)
                return NotFound(new { message = "Livraison introuvable." });

            return Ok(livraison);
        }

        // POST : api/livraison
        [HttpPost]
        public async Task<ActionResult<Livraison>> PostLivraison(Livraison livraison)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdLivraison = await _livraisonService.CreateLivraisonAsync(livraison);

            return CreatedAtAction(nameof(GetLivraison), new { id = createdLivraison.Id }, createdLivraison);
        }

        // PUT : api/livraison/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLivraison(int id, Livraison livraison)
        {
            var result = await _livraisonService.UpdateLivraisonAsync(id, livraison);

            if (!result)
                return NotFound(new { message = "Impossible de modifier : la livraison est introuvable." });

            return NoContent();
        }

        // DELETE : api/livraison/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLivraison(int id)
        {
            var result = await _livraisonService.DeleteLivraisonAsync(id);

            if (!result)
                return NotFound(new { message = "Impossible de supprimer : la livraison est introuvable." });

            return Ok(new { message = "La livraison a été supprimée avec succès." });
        }
    }
}