using CureMe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CureMe.Data
{
    /// <summary>
    /// Represents the application's database context, inheriting from IdentityDbContext to handle user authentication.
    /// Provides DbSet properties for interacting with application data related to doctors, appointments, and users.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationDbContext"/> class with the specified options.
        /// </summary>
        /// <param name="options">The options for configuring the database context.</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}

        /// <summary>
        /// Gets or sets the DbSet of doctor details.
        /// </summary>
        public DbSet<DoctorsDetails> DoctorsDetails { get; set; }

        /// <summary>
        /// Gets or sets the DbSet of appointments.
        /// </summary>
        public DbSet<Appointment> Appointment { get; set; }

        /// <summary>
        /// Gets or sets the DbSet of application users.
        /// </summary>
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        /// <summary>
        /// Gets or sets the DbSet of doctor verification meetings.
        /// </summary>
        public DbSet<DoctorVerificationMeeting> DoctorVerificationMeetings { get; set; }
    }
}
