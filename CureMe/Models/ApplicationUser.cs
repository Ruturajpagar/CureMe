using Microsoft.AspNetCore.Identity;

namespace CureMe.Models
{
    /// <summary>
    /// Represents the application user in the system, extending IdentityUser with additional properties.
    /// </summary>
    public class ApplicationUser: IdentityUser
    {
        /// <summary>
        /// Gets or sets a value indicating whether the user is a doctor.
        /// </summary>
        /// <value>
        /// <c>true</c> if the user is a doctor; otherwise, <c>false</c>.
        /// </value>
        public bool IsDoctor { get; set; }

        /// <summary>
        /// Gets or sets the full name of the user.
        /// </summary>
        /// <example>Dr. John Doe</example>
        public string FullName { get; set; }
    }
}
