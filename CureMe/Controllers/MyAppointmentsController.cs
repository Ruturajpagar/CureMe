using CureMe.Data;
using CureMe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CureMe.Controllers
{
    /// <summary>
    /// Controller only accessible to users with the "Patient" role.
    /// It is for managing user appointments with doctors.
    /// </summary>
    [Authorize(Roles = "Patient")]
    public class MyAppointmentsController: Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="MyAppointmentsController"/> class.
        /// </summary>
        /// <param name="context">The application database context used to access data.</param>
        /// <param name="userManager">The user manager to interact with user-related data.</param>
        public MyAppointmentsController( ApplicationDbContext context , UserManager<IdentityUser> userManager)
        { 
            _context = context;
            _userManager = userManager;
        }

        /// <summary>
        /// Retrieves the appointments of the currently authenticated user.
        /// </summary>
        /// <returns>A view containing the list of appointments for the user.</returns>
        public async Task<IActionResult> UserAppointments() 
        {   
            var user = await _userManager.GetUserAsync(User);
            var userId = user?.Id;

            IEnumerable<Appointment> appointments = await _context.Appointment.Where(a => a.UserId == userId).ToListAsync();

            return View(appointments);
        }
    }
}
