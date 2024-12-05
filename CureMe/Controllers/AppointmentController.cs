using CureMe.Data;
using CureMe.Models;
using CureMe.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace CureMe.Controllers
{
    /// <summary>
    /// Controller for managing appointment requests between users and doctors.
    /// It handles the doctors appointment booking by the users
    /// </summary>
    public class AppointmentController: Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppointmentController"/> class.
        /// </summary>
        /// <param name="context">The database context for accessing application data.</param>
        /// <param name="userManager">The user manager for accessing user-related data.</param>
        /// <param name="emailSender">The email sender for sending email notifications.</param>
        public AppointmentController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;
        }

        /// <summary>
        /// Displays the appointment booking page for a specific doctor.
        /// </summary>
        /// <param name="doctorId">The ID of the doctor the user is trying to book an appointment with.</param>
        /// <returns>A view displaying the doctor details and an appointment form.</returns>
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

        /// <summary>
        /// Handles the appointment booking submission from the user.
        /// </summary>
        /// <param name="obj">An object containing doctor and appointment information.</param>
        /// <returns>A redirect to the user appointments page if the appointment was successfully created, or the same view with validation errors.</returns>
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
