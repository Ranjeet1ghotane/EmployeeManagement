
//EmailService only sends emails. It does not generate or verify the verification code.
//That responsibility belongs to PasswordService


using EmployeeManagement.API.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmployeeManagement.API.Services
{
   
    // Implements the email-sending functionality using Gmail SMTP.

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;


        //IConfiguration allows us to read settings from appsettings.json and other configuration sources.
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

    
        // Sends an email to the specified recipient using Gmail SMTP.
     
        public async Task SendEmailAsync(
            string recipientEmail,
            string subject,
            string message)
        {
            //Creates an email message.
            var email = new MimeMessage();

            //Specifies who is sending the email.
            email.From.Add(new MailboxAddress(
                "Employee Management",
                _configuration["EmailSettings:Email"]
            ));

            //Specifies who will receive the email.
            email.To.Add(MailboxAddress.Parse(recipientEmail));

            email.Subject = subject;

            email.Body = new TextPart("plain")
            {
                Text = message
            };

            using var smtpClient = new SmtpClient();

            //Connects our application to Gmail's SMTP server using a secure connection.
            await smtpClient.ConnectAsync(
                "smtp.gmail.com",
                587,
                SecureSocketOptions.StartTls
            );

            //Authenticates our application using the Gmail address and App Password
            await smtpClient.AuthenticateAsync(
                _configuration["EmailSettings:Email"],
                _configuration["EmailSettings:AppPassword"]
            );

            //Sends the email to the specified recipient    
            await smtpClient.SendAsync(email);

            await smtpClient.DisconnectAsync(true);
        }
    }
}
