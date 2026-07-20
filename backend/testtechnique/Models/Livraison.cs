using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace testtechnique.Models
{
    public class Livraison
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Libelle { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Rue { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Ville { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string CodePostal { get; set; } = string.Empty;

        [StringLength(100)]
        public string Pays { get; set; } = string.Empty;

        public bool EstPrincipale { get; set; } = false;

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

        [Required]
        public int ClientId { get; set; }

        [ForeignKey("ClientId")]
        public Client Client { get; set; } = null!;
    }
}