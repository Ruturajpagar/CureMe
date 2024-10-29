using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace CureMe.Controllers
{
    public class EmailSender: IEmailSender
    {
        public Task SendEmailAsync(string email,  string subject, string htmlMessage)
        {
            //logic for email
            return Task.CompletedTask;
        }
    }
}
