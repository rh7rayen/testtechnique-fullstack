using Microsoft.EntityFrameworkCore;
using testtechnique.Data;
using testtechnique.Models;

namespace testtechnique.Services
{
    public class ClientService
    {
        private readonly AppDbContext _context;

        public ClientService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Client>> GetAllClientsAsync()
        {
            return await _context.Clients.ToListAsync();
        }

        public async Task<Client?> GetClientByIdAsync(int id)
        {
            return await _context.Clients.FindAsync(id);
        }

        public async Task<Client> CreateClientAsync(Client client)
        {
            client.DateCreation = DateTime.UtcNow;
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            return client;
        }

        public async Task<bool> UpdateClientAsync(int id, Client updatedClient)
        {
            var existingClient = await _context.Clients.FindAsync(id);

            if (existingClient == null)
                return false;

            existingClient.Nom = updatedClient.Nom;
            existingClient.PrenomOuRaisonSociale = updatedClient.PrenomOuRaisonSociale;
            existingClient.Email = updatedClient.Email;
            existingClient.Telephone = updatedClient.Telephone;
            existingClient.Adresse = updatedClient.Adresse;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
                return false;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}