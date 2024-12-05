using Microsoft.AspNetCore.Identity.UI.Services;
using MailKit.Net.Smtp;
using MimeKit;

namespace CureMe.Services
{
    /// <summary>
    /// Provides email sending functionality using SMTP through Gmail and MailKit.
    /// </summary>
    public class EmailSender : IEmailSender
    {
        /// <summary>
        /// Gets the configuration used to retrieve email credentials.
        /// </summary>
        public IConfiguration Configuration { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailSender"/> class with the specified configuration.
        /// </summary>
        /// <param name="configuration">The configuration containing email credentials.</param>
        public EmailSender(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        /// <summary>
        /// Sends an email asynchronously using SMTP.
        /// </summary>
        /// <param name="email">The recipient's email address.</param>
        /// <param name="subject">The subject of the email.</param>
        /// <param name="htmlMessage">The HTML content of the email body.</param>
        /// <returns>A task representing the asynchronous email sending operation.</returns>
        /// <remarks>
        /// The method connects to Gmail's SMTP server, authenticates using credentials from the configuration, 
        /// and sends the email. The server certificate validation is bypassed for security reasons during 
        /// the connection. This is not recommended for production environments.
        /// </remarks>
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Cure Me", "ruturajpagar7@gmail.com"));
            message.To.Add(new MailboxAddress("", email));
            message.Subject = subject;

            message.Body = new TextPart("html") { Text = htmlMessage };
            using (var client = new SmtpClient())
            {
                    // bypassing certificate, not secure.
                    client.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

                    await client.ConnectAsync("smtp.gmail.com", 465, MailKit.Security.SecureSocketOptions.SslOnConnect);

                    var password = Configuration["emailPassword"];
                    await client.AuthenticateAsync("ruturajpagar7@gmail.com", password);

                    await client.SendAsync(message);
                
                    await client.DisconnectAsync(true);
                
            }
        }
    }
}
