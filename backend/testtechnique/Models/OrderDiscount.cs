using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace testtechnique.Models
{
    public class OrderDiscount
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        [ValidateNever]
        public Order Order { get; set; } = null!;

        [Required]
        public int DiscountId { get; set; }

        [ForeignKey("DiscountId")]
        public Discount Discount { get; set; } = null!;
    }
}