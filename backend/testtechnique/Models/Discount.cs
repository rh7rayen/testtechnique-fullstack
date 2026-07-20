using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace testtechnique.Models
{
    public enum TypeRemise
    {
        Pourcentage,
        MontantFixe
    }

    public class Discount
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Libelle { get; set; } = string.Empty;

        [Required]
        public TypeRemise Type { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Valeur { get; set; }

        public bool Etat { get; set; } = true;

        public ICollection<OrderDiscount> OrderDiscounts { get; set; } = new List<OrderDiscount>();
    }
}