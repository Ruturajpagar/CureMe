using Microsoft.AspNetCore.Identity;

namespace CureMe.Models
{
    public class ApplicationUser: IdentityUser
    {
        public bool IsDoctor { get; set; }
    }
}
