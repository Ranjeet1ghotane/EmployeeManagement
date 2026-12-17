
namespace EmployeeManagement.API.Interfaces
{
    public interface IRegistrationEmailService
    {
        // Generates and sends a registration verification code.
        Task<string?> SendVerificationCodeAsync(string email);

        // Verifies the code and returns a temporary verification token.
        Task<string?> VerifyCodeAsync(string email, string code);

        // Validates and consumes the verification token.
        Task<bool> ConsumeVerificationAsync(
            string email,
            string verificationToken
        );
    }
}
