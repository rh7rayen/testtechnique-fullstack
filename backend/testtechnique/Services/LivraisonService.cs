using Microsoft.EntityFrameworkCore;
using testtechnique.Data;
using testtechnique.Models;
namespace testtechnique.Services
{
    public class LivraisonService
    {
        private readonly AppDbContext _context;

        public LivraisonService(AppDbContext context)
        {
            _context = context;
        }

        // 1. جلب كل عمليات التوصيل
        public async Task<IEnumerable<Livraison>> GetAllLivraisonsAsync()
        {
            return await _context.Livraisons
                .Include(l => l.Client)
                .ToListAsync();
        }

        // 2. جلب توصيل معين بواسطة الـ Id
        public async Task<Livraison?> GetLivraisonByIdAsync(int id)
        {
            return await _context.Livraisons
                .Include(l => l.Client)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        // 3. إضافة توصيل جديد
        public async Task<Livraison> CreateLivraisonAsync(Livraison livraison)
        {
            livraison.DateCreation = DateTime.UtcNow;

            // إذا كانت هذه العنوان الرئيسي، نلغي الرئيسي عن باقي عناوين نفس العميل
            if (livraison.EstPrincipale)
            {
                var autresLivraisons = await _context.Livraisons
                    .Where(l => l.ClientId == livraison.ClientId)
                    .ToListAsync();

                foreach (var l in autresLivraisons)
                {
                    l.EstPrincipale = false;
                }
            }

            _context.Livraisons.Add(livraison);
            await _context.SaveChangesAsync();
            return livraison;
        }

        // 4. تعديل توصيل موجود
        public async Task<bool> UpdateLivraisonAsync(int id, Livraison updatedLivraison)
        {
            var existingLivraison = await _context.Livraisons.FindAsync(id);
            if (existingLivraison == null) return false;

            existingLivraison.Libelle = updatedLivraison.Libelle;
            existingLivraison.Rue = updatedLivraison.Rue;
            existingLivraison.Ville = updatedLivraison.Ville;
            existingLivraison.CodePostal = updatedLivraison.CodePostal;
            existingLivraison.Pays = updatedLivraison.Pays;
            existingLivraison.ClientId = updatedLivraison.ClientId;

            // Gestion de l'adresse principale
            if (updatedLivraison.EstPrincipale && !existingLivraison.EstPrincipale)
            {
                var autresLivraisons = await _context.Livraisons
                    .Where(l => l.ClientId == existingLivraison.ClientId && l.Id != id)
                    .ToListAsync();

                foreach (var l in autresLivraisons)
                {
                    l.EstPrincipale = false;
                }
            }
            existingLivraison.EstPrincipale = updatedLivraison.EstPrincipale;

            await _context.SaveChangesAsync();
            return true;
        }

        // 5. حذف توصيل
        public async Task<bool> DeleteLivraisonAsync(int id)
        {
            var livraison = await _context.Livraisons.FindAsync(id);
            if (livraison == null) return false;

            _context.Livraisons.Remove(livraison);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}