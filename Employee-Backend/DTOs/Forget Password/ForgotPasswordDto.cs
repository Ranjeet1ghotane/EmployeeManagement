using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.DTOs.Forget_Password
{
    public class ForgotPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
