using CureMe.Data;
using CureMe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CureMe.Controllers.Interfaces;
namespace CureMe.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class PatientAppointmentsController: Controller, IPatientAppointmentsController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;

        public PatientAppointmentsController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;
        }

        // get all patient appointments assigned to current user(doctor)
        public async Task<IActionResult> PatientAppointmentsList()
        {
            var userDoctor = _userManager.GetUserAsync(User).Result.Email;

            var doctorDetails = _context.DoctorsDetails.FirstOrDefault(doctor => doctor.Email == userDoctor);

            List<Appointment> patientAppointments =  _context.Appointment.Where(appointment=> appointment.DoctorId == doctorDetails.Id).OrderByDescending(a => a.Status).ToList();
            
            return View(patientAppointments);
        }

        public async Task<IActionResult> ApproveAppointment(int Id)
        {
            Appointment appointment = await _context.Appointment.FirstOrDefaultAsync(a => a.Id == Id);

            return View(appointment);
        }

        // approve the patient appointment and send email to patient about approval
        [HttpPost, ActionName("ApproveAppointment")]
        public async Task<IActionResult> ApproveAppointmentUpdate(int Id)
        {
            Appointment appointment = await _context.Appointment.FirstOrDefaultAsync(a => a.Id == Id);

            appointment.Status = "Approved";

            _context.Appointment.Update(appointment);
            _context.SaveChanges();

            var patient = await _userManager.FindByIdAsync(appointment.UserId);
            string patientEmail = patient.Email;

            var htmlMessage = @"
                <html>
                <body>
                    <div style='padding: 20px; border: 1px solid #ccc; border-radius: 5px; background-color: #f9f9f9;'>
                        <h2 style='color: #4A90E2;'>Appointment Confirmation</h2>
                        <p style='font-size: 16px;'>
                            Your appointment with <strong>Dr. " + appointment.DoctorName + @"</strong> has been approved!
                        </p>
                        <p style='font-size: 16px;'>
                            <strong>Date:</strong> " + appointment.Date + @"<br>
                            <strong>Time:</strong> " + appointment.Time + @"
                        </p>
                        <p style='font-size: 16px;'>
                            You can visit the doctor during your scheduled time. If you have any questions or need to reschedule, please don't hesitate to contact us.
                        </p>
                        <footer style='margin-top: 20px; font-size: 12px; color: #888;'>
                            Thank you for choosing our services!
                        </footer>
                    </div>
                </body>
                </html>";

            await _emailSender.SendEmailAsync(patientEmail, "Doctor Appointment Approved", htmlMessage);

            return RedirectToAction("PatientAppointmentsList");
        }

        public async Task<IActionResult> DeleteAppointment (int appointmentId)
        {
            Appointment appointmentDetails = await _context.Appointment.FirstOrDefaultAsync(appointment => appointment.Id ==  appointmentId);

            return View(appointmentDetails);
        }

        // delete patient appointment request and tell patient via email about appointment disapproval
        [HttpPost, ActionName("DeleteAppointment")]
        public async Task<IActionResult> DeleteAppointmentConfirmation(int appointmentId)
        {
            Appointment appointment = await _context.Appointment.FirstOrDefaultAsync(a => a.Id == appointmentId);
            

            if (appointment.Status == "Pending Approval")
            {
                var doctorDetails = await _context.DoctorsDetails.FirstOrDefaultAsync(d => appointment.DoctorId == d.Id);
                var patientDetails = await _userManager.FindByIdAsync(appointment.UserId);

                var htmlMessage = @"
                    <html>
                        <body style='background-color: #f4f4f4; margin: 0; padding: 0;'>
                            <div style='width: 100%; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px; background-color: #fff;'>
                                <h2 style='color: #4A90E2; text-align: center; font-size: 24px; margin-bottom: 20px;'>Appointment Update</h2>
            
                                <p style='font-size: 16px; color: #333;'>
                                    Dear " + patientDetails.UserName + @",
                                </p>

                                <p style='font-size: 16px; color: #333;'>
                                    We regret to inform you that your appointment with <strong>Dr. " + doctorDetails.Name + @"</strong>, scheduled for <strong>" + appointment.Date.ToString("MMMM dd, yyyy") + @"</strong> at <strong>" + appointment.Time.ToString("h:mm tt") + @"</strong>, has been <strong>denied</strong>.
                                </p>

                                <p style='font-size: 16px; color: #333;'>
                                    Unfortunately, <strong>Dr. " + doctorDetails.Name + @"</strong> will be unavailable at that time due to prior commitments. We apologize for any inconvenience this may cause.
                                </p>

                                <p style='font-size: 16px; color: #333;'>
                                    Please <strong>reschedule</strong> your appointment at a time that works better for you. You can contact us at any time for assistance with finding a new available slot.
                                </p>

                                <p style='font-size: 16px; color: #333;'>
                                    We truly appreciate your understanding and cooperation. If you have any questions or need further assistance, please don't hesitate to reach out.
                                </p>

                                <div style='margin-top: 30px; text-align: center;'>
                                    <footer style='font-size: 14px; color: #888;'>
                                        Thank you for choosing Cure Me. We look forward to assisting you!
                                    </footer>
                                </div>
                            </div>
                        </body>
                    </html>
                ";

                await _emailSender.SendEmailAsync(patientDetails.Email, "Appointment Status Update", htmlMessage);

            }

            _context.Appointment.Remove(appointment);
            await _context.SaveChangesAsync();

            return RedirectToAction("PatientAppointmentsList");
        }
    }
}
