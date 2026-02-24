using System.ComponentModel.DataAnnotations;

namespace BE_EXAM_PROJECT.DTOs
{
    public class UserDto
    {
        [Required(ErrorMessage = "Name is required.")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters long.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; }

        [Required]
        [RegularExpression("USER|ADMIN|SUPPORT", ErrorMessage = "Role must be USER, ADMIN, or SUPPORT.")]
        public string Role { get; set; }
    }
}