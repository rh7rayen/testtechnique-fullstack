using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace testtechnique.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string PrenomOuRaisonSociale { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        public string Telephone { get; set; } = string.Empty;

        [StringLength(250)]
        public string Adresse { get; set; } = string.Empty;

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Livraison> Livraisons { get; set; } = new List<Livraison>();
    }
}