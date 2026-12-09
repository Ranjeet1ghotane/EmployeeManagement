
namespace EmployeeManagement.API.Interfaces
{
    public interface IPasswordService
    {
        //Generates a verification code and sends it to the registered email.
        Task<string?> ForgotPasswordAsync(string email);

        //Checks whether the entered verification code is valid.
        Task<bool> VerifyCodeAsync(string email, string code);

        //Resets the user's password after verification.
        Task<string?> ResetPasswordAsync(
            string email,
            string code,
            string newPassword
        );
    }
}
