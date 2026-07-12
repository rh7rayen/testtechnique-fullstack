using Microsoft.AspNetCore.Mvc;
using testtechnique.Models;
using testtechnique.Services;

namespace testtechnique.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly ClientService _clientService;

        public ClientsController(ClientService clientService)
        {
            _clientService = clientService;
        }

        // GET : api/clients
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Client>>> GetClients()
        {
            var clients = await _clientService.GetAllClientsAsync();
            return Ok(clients);
        }

        // GET : api/clients/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Client>> GetClient(int id)
        {
            var client = await _clientService.GetClientByIdAsync(id);

            if (client == null)
                return NotFound(new { message = "Client introuvable." });

            return Ok(client);
        }

        // POST : api/clients
        [HttpPost]
        public async Task<ActionResult<Client>> PostClient(Client client)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdClient = await _clientService.CreateClientAsync(client);

            return CreatedAtAction(nameof(GetClient), new { id = createdClient.Id }, createdClient);
        }

        // PUT : api/clients/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutClient(int id, Client client)
        {
            var result = await _clientService.UpdateClientAsync(id, client);

            if (!result)
                return NotFound(new { message = "Impossible de modifier : le client est introuvable." });

            return NoContent();
        }

        // DELETE : api/clients/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var result = await _clientService.DeleteClientAsync(id);

            if (!result)
                return NotFound(new { message = "Impossible de supprimer : le client est introuvable." });

            return Ok(new { message = "Le client a été supprimé avec succès." });
        }
    }
}