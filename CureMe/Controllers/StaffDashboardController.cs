using CureMe.Data;
using CureMe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CureMe.Controllers
{
    /// <summary>
    /// Controller for managing the staff dashboard, doctor verifications, and communication with doctors.
    /// Only accessible to users with the "Staff" role.
    /// </summary>
    [Authorize(Roles = "Staff")]
    public class StaffDashboardController: Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<StaffDashboardController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="StaffDashboardController"/> class.
        /// </summary>
        /// <param name="context">The application database context used to access data.</param>
        /// <param name="emailSender">The email sender service used to send emails.</param>
        /// <param name="userManager">The user manager to interact with user-related data.</param>
        /// <param name="logger">The logger service to log errors or information.</param>
        public StaffDashboardController(ApplicationDbContext context, IEmailSender emailSender, UserManager<IdentityUser> userManager, ILogger<StaffDashboardController> logger)
        {
            _context = context;
            _emailSender = emailSender;
            _userManager = userManager;
            _logger = logger;
        }

        /// <summary>
        /// Displays the staff dashboard with a list of all doctors ordered by their verification status.
        /// </summary>
        /// <returns>A view containing the list of doctors.</returns>
        public async Task<ActionResult> StaffDashBoard()
        {
            List<DoctorsDetails> doctorsList = await _context.DoctorsDetails.OrderBy(d => d.Verified).ToListAsync();
            
            return View(doctorsList);
        }

        /// <summary>
        /// Retrieves a list of doctor verification meetings assigned to the current staff user.
        /// </summary>
        /// <returns>A view containing the list of doctors that the staff member is assigned to.</returns>
        public async Task<IActionResult> MyAssignedDoctors()
        {
            IdentityUser? currentStaffUser = await _userManager.GetUserAsync(User);

            if (currentStaffUser != null)
            {
                try
                {
                    IEnumerable<DoctorVerificationMeeting> meetings = await _context.DoctorVerificationMeetings.Where(m => m.StaffId == currentStaffUser.Id).ToListAsync();

                    var doctorIds = meetings.Select(m => m.DoctorId).ToList();

                    IEnumerable<DoctorsDetails> doctorsList = await _context.DoctorsDetails.Where(d => doctorIds.Contains(d.Id)).ToListAsync();

                    return View(doctorsList);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to load meetings list or doctors list");

                    TempData["ErrorMessage"] = "Failed to load doctors list";

                    IEnumerable<DoctorsDetails> emptyDoctorList = [];

                    return View(emptyDoctorList);
                }
            }
            else
            {
                IEnumerable<DoctorsDetails> emptyDoctorList = [];

                return View(emptyDoctorList);
            }
        }

        /// <summary>
        /// Displays the details of a specific doctor for verification.
        /// </summary>
        /// <param name="doctorId">The ID of the doctor to verify.</param>
        /// <param name="origin">The origin page that initiated the request for verification.</param>
        /// <returns>A view containing the details of the doctor to verify.</returns>
        public async Task<IActionResult> VerifyDoctor(int doctorId, string origin)
        {
            DoctorsDetails doctorDetails = await _context.DoctorsDetails.FirstOrDefaultAsync(doctor => doctor.Id == doctorId);

            TempData["Origin"] = origin;
            
            return View(doctorDetails);
        }

        /// <summary>
        /// Retrieves a doctor by their ID.
        /// </summary>
        /// <param name="doctorId">The ID of the doctor to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation, containing the doctor details.</returns>
        public async Task<DoctorsDetails?> GetDoctorById(int doctorId)
        { 
            return await _context.DoctorsDetails.FirstOrDefaultAsync(doctor => doctor.Id == doctorId);
        }

        /// <summary>
        /// Updates the details of a doctor in the database.
        /// </summary>
        /// <param name="doctor">The doctor details to update.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the update.</returns>
        public async Task<bool> UpdateDoctor(DoctorsDetails doctor)
        {
            _context.DoctorsDetails.Update(doctor);
            var Result = await _context.SaveChangesAsync();

            return Result > 0;
        }

        /// <summary>
        /// Sends a congratulatory email to a doctor after verification.
        /// </summary>
        /// <param name="doctor">The doctor to whom the email will be sent.</param>
        /// <returns>A task representing the asynchronous operation of sending the email.</returns>
        public async Task SendEmailToDoctor(DoctorsDetails doctor)
        {
            string emailSubject = "Congrats! Your Are Now A Verified Doctor On Cure Me";

            var emailBody = @"
                <html>
                <body>
                    <div style='padding: 20px; border: 1px solid #4CAF50; border-radius: 5px; background-color: #f9f9f9;'>
                        <h2 style='color: #4CAF50;'>Congratulations, " + doctor.Name + @"!</h2>
                        <p style='font-size: 16px;'>
                            You are now a verified doctor! 🎉
                        </p>
                        <p style='font-size: 16px;'>
                            You can start accepting appointments from patients and providing them with the care they need.
                        </p>
                        <p style='font-size: 16px;'>
                            Thank you for being a part of our community!
                        </p>
                        <footer style='margin-top: 20px; font-size: 12px; color: #888;'>
                            Best wishes,<br>
                            The CureMe Team
                        </footer>
                    </div>
                </body>
                </html>"
            ;

            await _emailSender.SendEmailAsync(doctor.Email, emailSubject, emailBody);
        }

        /// <summary>
        /// Verifies a doctor's account and notifies them via email.
        /// </summary>
        /// <param name="id">The ID of the doctor to verify.</param>
        /// <returns>A redirect to the origin page after the verification process is completed.</returns>
        [HttpPost, ActionName("VerifyDoctor")]
        public async Task<IActionResult> VerifyDoctorPost(int id)
        {
            DoctorsDetails? doctor = await GetDoctorById(id);

            if (doctor != null)
            {
                doctor.Verified = true;

                bool DoctorUpdatedSuccessfully = await UpdateDoctor(doctor);

                if (DoctorUpdatedSuccessfully)
                {
                    try
                    {
                        await SendEmailToDoctor(doctor);

                        TempData["SuccessMessage"] = "Doctor Verification Successfully";
                    }
                    catch (Exception ex)
                    {
                        TempData["ErrorMessage"] = "Failed to send email";

                        _logger.LogError(ex, "An error occured while sending verification successfull email to doctor");
                    }
                }
            }

            string? origin = TempData["Origin"] as string;

            return RedirectToAction(origin);
        }

        /// <summary>
        /// Displays the details of a doctor to be removed.
        /// </summary>
        /// <param name="doctorId">The ID of the doctor to remove.</param>
        /// <param name="origin">The origin page that initiated the request for removal.</param>
        /// <returns>A view containing the details of the doctor to remove.</returns>
        public async Task<IActionResult> RemoveDoctor(int doctorId, string origin)
        {
            DoctorsDetails doctorDetails = await _context.DoctorsDetails.FirstOrDefaultAsync(doctor => doctor.Id == doctorId);

            TempData["Origin"] = origin;

            return View(doctorDetails);
        }

        /// <summary>
        /// Removes a doctor from the system and redirects to the origin page.
        /// </summary>
        /// <param name="doctorId">The ID of the doctor to remove.</param>
        /// <returns>A redirect to the origin page after the doctor is removed.</returns>
        [HttpPost, ActionName("RemoveDoctor")]
        public async Task<IActionResult> RemoveDoctorPost(int doctorId)
        {
            DoctorsDetails doctorDetails = await _context.DoctorsDetails.FirstOrDefaultAsync(doctor => doctor.Id == doctorId);
            _context.DoctorsDetails.Remove(doctorDetails);
            _context.SaveChanges();

            string origin = TempData["Origin"] as string;
            
            TempData["SuccessMessage"] = "Doctor Deletion Successfull";
            return RedirectToAction(origin);
        }
    }
}
