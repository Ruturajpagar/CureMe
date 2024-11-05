using Microsoft.AspNetCore.Identity.UI.Services;
using MailKit.Net.Smtp;
using MimeKit;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text.Encodings.Web;

namespace CureMe.Services
{
    public class EmailSender : IEmailSender
    {
        public IConfiguration Configuration { get; }

        public EmailSender(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Cure Me", "ruturajpagar7@gmail.com"));
            message.To.Add(new MailboxAddress("", email)); // Recipient's email
            message.Subject = subject;

            //var htmlMessage = @"
            //    <html>
            //    <body>
            //        <div style='padding: 20px;'>
            //            <h2 style='color: #4A90E2;'>Welcome To Cure Me!</h2>
            //            <p>To complete your registration, please confirm your account by <a href='" + HtmlEncoder.Default.Encode(callbackUrl) + @"' style='color: #4A90E2; text-decoration: none; font-weight: bold;'>clicking here</a>.</p>
            //            <p>Thank you for joining us!</p>
            //            <footer style='margin-top: 20px; font-size: 12px; color: #888;'>
            //                <p>If you did not create an account, please do not click on above link.</p>
            //            </footer>
            //        </div>
            //    </body>
            //    </html>";

            message.Body = new TextPart("html") { Text = htmlMessage };
            using (var client = new SmtpClient())
            {
                try
                {
                    // bypassing certificate, not secure.
                    client.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

                    await client.ConnectAsync("smtp.gmail.com", 465, MailKit.Security.SecureSocketOptions.SslOnConnect);

                    var password = Configuration["emailPassword"];
                    await client.AuthenticateAsync("ruturajpagar7@gmail.com", password);

                    await client.SendAsync(message);
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to send email", ex);
                }
                finally
                {
                    await client.DisconnectAsync(true);
                }
            }
        }
    }
}
