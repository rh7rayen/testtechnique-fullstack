using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace testtechnique.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Reference { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string NomProduit { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")] 
        public decimal PrixUnitaireHT { get; set; }

        [Required]
        public int QuantiteEnStock { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

        public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
    }
}