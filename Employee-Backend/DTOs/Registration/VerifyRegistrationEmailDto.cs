using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.DTOs.Registration
{
    public class VerifyRegistrationEmailDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Code { get; set; } = string.Empty;
    }
}