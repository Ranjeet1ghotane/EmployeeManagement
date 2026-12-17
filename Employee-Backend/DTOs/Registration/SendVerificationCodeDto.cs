using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.DTOs.Registration
{
    public class SendVerificationCodeDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}