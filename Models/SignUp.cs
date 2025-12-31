using System.ComponentModel.DataAnnotations;

namespace REALTOR_E_PROJECT.Models
{
    public class SignUp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&]).{6,}$",
        ErrorMessage = "Password must contain upper, lower, digit, special character and 6+ characters")]

        public string Password { get; set; }
        [Required]
        [RegularExpression(@"^\d{10,11}$", ErrorMessage = "Contact number must be 10–11 digits")]
        public string Phone { get; set; }

        public string Role { get; set; } = "User";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
