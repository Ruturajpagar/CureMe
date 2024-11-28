using CureMe.Data;
using CureMe.Models;
using CureMe.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CureMe.Controllers.Interfaces;

namespace CureMe.Controllers
{
    public class AppointmentController: Controller, IAppointmentController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;

        public AppointmentController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;
        }
        public async Task<IActionResult> Appointment(int doctorId)
        {
            var doctor = await _context.DoctorsDetails.FirstOrDefaultAsync(d => d.Id == doctorId);

            var user = _userManager.GetUserAsync(User);

            var appointment = new Appointment
            { 
                UserId = user.Result.Id,
                UserName = user.Result.UserName,
                DoctorName = doctor.Name
            };

            var doctorAndAppointmentView = new DoctorAndAppointment
            {
                DoctorId = doctorId,
                DoctorName = doctor.Name,
                DoctorEmail = doctor.Email,
                Appointment = appointment
            };

            return View(doctorAndAppointmentView);
        }

        [HttpPost]
        public async Task<IActionResult> Appointment( DoctorAndAppointment obj )
        {   
            if (ModelState.IsValid)
            {
                // create new appointment of user with doctor as per user requested schedule
                Appointment appointment = obj.Appointment;
                _context.Appointment.Add(appointment);
                _context.SaveChanges();

                // send email to doctor about new appointment request
                var htmlMessage = @"
                    <html>
                    <body>
                        <div style='padding: 20px; border: 1px solid #ccc; border-radius: 5px; background-color: #f9f9f9;'>
                            <h2 style='color: #4A90E2;'>Appointment Request</h2>
                            <p style='font-size: 16px;'>
                                A patient, <strong>" + obj.Appointment.UserName + @"</strong>, has requested an appointment.
                            </p>
                            <p style='font-size: 16px;'>
                                <strong>Date:</strong> " + obj.Appointment.Date + @"<br>
                                <strong>Time:</strong> " + obj.Appointment.Time + @"
                            </p>
                            <p style='font-size: 16px;'>
                                If you are available, please approve the appointment.
                            </p>
                            <footer style='margin-top: 20px; font-size: 12px; color: #888;'>
                                Thank you for your attention to this request!
                            </footer>
                        </div>
                    </body>
                    </html>";

                await _emailSender.SendEmailAsync(obj.DoctorEmail, "New Appointment Requested", htmlMessage);

                // tempdata to show notification of successfull appointment request creation
                TempData["SuccessMessage"] = "Appointment Scheduled Successfully";

                return RedirectToAction("UserAppointments", "MyAppointments");
            }

            return View(obj);
        }
    }
}
