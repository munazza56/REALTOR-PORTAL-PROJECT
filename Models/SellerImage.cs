using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace REALTOR_E_PROJECT.Models
{
    public class SellerImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        public string Location { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Required]
        public decimal Price { get; set; }

        public IFormFile Photo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int CategoryListingId { get; set; }

        [ForeignKey("CategoryListingId")]
        public CategoryListing CategoryListing { get; set; }
    }
}
