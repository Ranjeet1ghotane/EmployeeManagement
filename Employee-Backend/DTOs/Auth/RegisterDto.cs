using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.DTOs.Auth
{
    public class RegisterDto
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(8)]
        public string Password { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string Department { get; set; }

        [Required]
        public string VerificationToken { get; set; } = string.Empty;
    }
}