using Microsoft.EntityFrameworkCore;
using testtechnique.Data;
using testtechnique.Models;

namespace testtechnique.Services
{
    public class DiscountService
    {
        private readonly AppDbContext _context;

        public DiscountService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Discount>> GetAllDiscountsAsync()
        {
            return await _context.Discounts.ToListAsync();
        }

        public async Task<Discount?> GetDiscountByIdAsync(int id)
        {
            return await _context.Discounts.FindAsync(id);
        }

        public async Task<Discount> CreateDiscountAsync(Discount discount)
        {
            _context.Discounts.Add(discount);
            await _context.SaveChangesAsync();
            return discount;
        }

        public async Task<bool> UpdateDiscountAsync(int id, Discount updatedDiscount)
        {
            var existing = await _context.Discounts.FindAsync(id);
            if (existing == null) return false;

            existing.Libelle = updatedDiscount.Libelle;
            existing.Type = updatedDiscount.Type;
            existing.Valeur = updatedDiscount.Valeur;
            existing.Etat = updatedDiscount.Etat;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDiscountAsync(int id)
        {
            var discount = await _context.Discounts.FindAsync(id);
            if (discount == null) return false;

            _context.Discounts.Remove(discount);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}