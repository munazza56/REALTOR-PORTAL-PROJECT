using System.ComponentModel.DataAnnotations;

namespace REALTOR_E_PROJECT.Models
{
    public class CategoryListing
    {
        public int Id { get; set; }

        // ---- Category Section ----
        [Required(ErrorMessage = "Category Name is required")]
        public string CategoryName { get; set; }

        // ---- Listing Section ----
        [Required(ErrorMessage = "Listing Name is required")]
        public string ListingName { get; set; }
    }
}
