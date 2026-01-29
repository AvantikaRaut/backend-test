using System.ComponentModel.DataAnnotations;

namespace GravityBackend.DTOs
{
    public class RegisterDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
        
        // Optional: Allow specifying role during register for simplicity, or default to User
        public string Role { get; set; } = "User"; 
    }
}
