using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace testtechnique.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string NumeroCommande { get; set; } = string.Empty;

        public DateTime DateCommande { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(20)]
        public string Statut { get; set; } = "Brouillon";

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalHT { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalTTC { get; set; } = 0;

        [Required]
        public int ClientId { get; set; }

        [ForeignKey("ClientId")]
        [ValidateNever]
        public Client Client { get; set; } = null!;

        public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
        public ICollection<OrderDiscount> OrderDiscounts { get; set; } = new List<OrderDiscount>();
    }
}