using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.DTOs.Forget_Password
{
    public class VerifyCodeDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Code { get; set; } = string.Empty;
    }
}
