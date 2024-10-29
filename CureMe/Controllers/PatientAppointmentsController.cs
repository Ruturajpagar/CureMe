using CureMe.Data;
using CureMe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CureMe.Controllers
{
    public class PatientAppointmentsController: Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public PatientAppointmentsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> PatientAppointmentsList()
        {
            var userDoctor = _userManager.GetUserAsync(User).Result.Email;
            var doctorDetails = _context.DoctorsDetails.FirstOrDefault(doctor => doctor.Email == userDoctor);
            List<Appointment> patientAppointments =  _context.Appointment.Where(appointment=> appointment.DoctorId == doctorDetails.Id).OrderByDescending(a => a.Status).ToList();
            return View(patientAppointments);
        }

        public async Task<IActionResult> ApproveAppointment(int Id)
        {
            Appointment appointment = await _context.Appointment.FirstOrDefaultAsync(a=> a.Id == Id);

            return View(appointment);
        }

        [HttpPost, ActionName("ApproveAppointment")]
        public async Task<IActionResult> ApproveAppointmentUpdate(int Id)
        {
            Appointment appointment = await _context.Appointment.FirstOrDefaultAsync(a => a.Id == Id);

            appointment.Status = "Approved";

            _context.Appointment.Update(appointment);
            _context.SaveChanges();

            return RedirectToAction("PatientAppointmentsList");
        }
    }
}
