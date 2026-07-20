using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace testtechnique.Models
{
    public class OrderTax
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        [ValidateNever]
        public Order Order { get; set; } = null!;

        [Required]
        public int TaxId { get; set; }

        [ForeignKey("TaxId")]
        public Tax Tax { get; set; } = null!;
    }
}