using Microsoft.EntityFrameworkCore;
using testtechnique.Data;
using testtechnique.Models;

namespace testtechnique.Services
{
    public class OrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.Product)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            if (order.ClientId <= 0)
                throw new Exception("Il n'est pas possible de créer une commande sans client.");

            decimal totalHT = 0;

            foreach (var line in order.OrderLines)
            {
                if (line.Quantite <= 0)
                    throw new Exception("La quantité d'une ligne de commande doit être supérieure à zéro.");

                var product = await _context.Products.FindAsync(line.ProductId);

                if (product == null)
                    throw new Exception($"Le produit avec l'identifiant {line.ProductId} n'existe pas.");

                if (product.QuantiteEnStock < line.Quantite)
                    throw new Exception($"Stock insuffisant pour le produit {product.NomProduit}.");

                line.PrixUnitaire = product.PrixUnitaireHT;
                line.TotalLigne = line.Quantite * line.PrixUnitaire;

                totalHT += line.TotalLigne;
            }

            order.TotalHT = totalHT;
            order.TotalTTC = totalHT * 1.19m;
            order.DateCommande = DateTime.UtcNow;
            order.Statut = "Brouillon";

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return order;
        }

        public async Task<bool> ValidateOrderAsync(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderLines)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null || order.Statut != "Brouillon")
                return false;

            foreach (var line in order.OrderLines)
            {
                var product = await _context.Products.FindAsync(line.ProductId);

                if (product != null)
                {
                    if (product.QuantiteEnStock < line.Quantite)
                        throw new Exception("Stock insuffisant pour valider la commande.");

                    product.QuantiteEnStock -= line.Quantite;
                }
            }

            order.Statut = "Validée";

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
                return false;

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}

