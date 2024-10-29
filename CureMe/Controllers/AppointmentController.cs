using CureMe.Data;
using CureMe.Models;
using CureMe.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Numerics;


namespace CureMe.Controllers
{
    public class AppointmentController: Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AppointmentController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<IActionResult> Appointment(int doctorId)
        {
            var doctor = await _context.DoctorsDetails.FirstOrDefaultAsync(d => d.Id == doctorId);

            var user = _userManager.GetUserAsync(User);

            var appointment = new Appointment
            { 
                UserId = user.Result.Id,
                UserName = user.Result.Email
            };

            var doctorAndAppointmentView = new DoctorAndAppointment
            {
                DoctorId = doctorId,
                DoctorName = doctor.Name,
                Appointment = appointment
            };

            return View(doctorAndAppointmentView);
        }

        [HttpPost]
        public IActionResult Appointment( DoctorAndAppointment obj )
        {   
            if (ModelState.IsValid)
            {
                Appointment appointment = obj.Appointment;
                _context.Appointment.Add(appointment);
                _context.SaveChanges();

                return RedirectToAction("UserAppointments", "MyAppointments");
            }

            return View(obj);
        }
    }
}
