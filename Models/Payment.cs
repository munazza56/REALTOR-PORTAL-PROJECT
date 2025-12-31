using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REALTOR_E_PROJECT.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Plan { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Please select a payment method")]
        public string PaymentMethod { get; set; } // JazzCash, Easypaisa, Credit Card

        [StringLength(100)]
        public string? CardName { get; set; }

        [StringLength(16, MinimumLength = 12)]
        public string? CardNumber { get; set; }

        public string? Expiry { get; set; }

        [StringLength(3, MinimumLength = 3)]
        public string? CVV { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;
    }
}

