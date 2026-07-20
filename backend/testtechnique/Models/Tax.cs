using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace testtechnique.Models
{
    public enum TypeTaxe
    {
        Pourcentage,
        MontantFixe
    }

    public class Tax
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Libelle { get; set; } = string.Empty;

        [Required]
        public TypeTaxe Type { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Valeur { get; set; }

        public bool Etat { get; set; } = true;

        public ICollection<OrderTax> OrderTaxes { get; set; } = new List<OrderTax>();
    }
}