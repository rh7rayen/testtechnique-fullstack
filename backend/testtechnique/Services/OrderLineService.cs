using Microsoft.EntityFrameworkCore;
using testtechnique.Data;
using testtechnique.Models;

namespace testtechnique.Services
{
    public class OrderLineService
    {
        private readonly AppDbContext _context;

        public OrderLineService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderLine>> GetLinesByOrderIdAsync(int orderId)
        {
            return await _context.OrderLines
                .Where(ol => ol.OrderId == orderId)
                .Include(ol => ol.Product)
                .ToListAsync();
        }

        public async Task<bool> DeleteOrderLineAsync(int id)
        {
            var line = await _context.OrderLines
                .Include(ol => ol.Order)
                .FirstOrDefaultAsync(ol => ol.Id == id);

            if (line == null)
                return false;

            if (line.Order.Statut != "Brouillon")
                throw new Exception("Impossible de modifier ou de supprimer une ligne d'une commande déjà validée.");

            _context.OrderLines.Remove(line);
            await _context.SaveChangesAsync();

            var remainingLines = await _context.OrderLines
                .Where(ol => ol.OrderId == line.OrderId)
                .ToListAsync();

            decimal totalHT = remainingLines.Sum(l => l.TotalLigne);

            line.Order.TotalHT = totalHT;
            line.Order.TotalTTC = totalHT * 1.19m;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}