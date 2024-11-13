using Microsoft.AspNetCore.Identity;

namespace CureMe.Models
{
    public class ApplicationUser: IdentityUser
    {
        public bool IsDoctor { get; set; }

        public string FullName { get; set; }
    }
}
