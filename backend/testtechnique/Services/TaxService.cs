using Microsoft.EntityFrameworkCore;
using testtechnique.Data;
using testtechnique.Models;

namespace testtechnique.Services
{
    public class TaxService
    {
        private readonly AppDbContext _context;

        public TaxService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Tax>> GetAllTaxesAsync()
        {
            return await _context.Taxes.ToListAsync();
        }

        public async Task<Tax?> GetTaxByIdAsync(int id)
        {
            return await _context.Taxes.FindAsync(id);
        }

        public async Task<Tax> CreateTaxAsync(Tax tax)
        {
            _context.Taxes.Add(tax);
            await _context.SaveChangesAsync();
            return tax;
        }

        public async Task<bool> UpdateTaxAsync(int id, Tax updatedTax)
        {
            var existing = await _context.Taxes.FindAsync(id);
            if (existing == null) return false;

            existing.Libelle = updatedTax.Libelle;
            existing.Type = updatedTax.Type;
            existing.Valeur = updatedTax.Valeur;
            existing.Etat = updatedTax.Etat;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTaxAsync(int id)
        {
            var tax = await _context.Taxes.FindAsync(id);
            if (tax == null) return false;

            _context.Taxes.Remove(tax);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}