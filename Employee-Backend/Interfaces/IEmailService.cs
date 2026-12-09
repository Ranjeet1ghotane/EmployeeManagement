using EmployeeManagement.Models;

namespace EmployeeManagement.API.Interfaces
{

    /* 1. PasswordService generates a verification code.
     2. It calls IEmailService.SendEmailAsync().
     3. IEmailService sends the code using your Gmail SMTP account.
     4. Employee receives the code in their inbox. */


    //EmailService only sends emails. It does not generate or verify the verification code.
    //That responsibility belongs to PasswordService
    public interface IEmailService
    {
        Task SendEmailAsync(
            string recipientEmail,
            string subject,
            string message
        );
    }
}