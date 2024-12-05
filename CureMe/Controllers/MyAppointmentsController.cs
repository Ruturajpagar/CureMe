using CureMe.Data;
using CureMe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CureMe.Controllers.Interfaces;

namespace CureMe.Controllers
{
    [Authorize(Roles = "Patient")]
    public class MyAppointmentsController: Controller, IMyAppointmentsController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public MyAppointmentsController( ApplicationDbContext context , UserManager<IdentityUser> userManager)
        { 
            _context = context;
            _userManager = userManager;
        }

        // get current users appointments with doctors
        public async Task<IActionResult> UserAppointments() 
        {   
            var user = await _userManager.GetUserAsync(User);
            var userId = user?.Id;

            IEnumerable<Appointment> appointments = await _context.Appointment.Where(a => a.UserId == userId).ToListAsync();

            return View(appointments);
        }
    }
}
