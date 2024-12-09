using CureMe.Data;
using CureMe.Models;
using CureMe.Models.ViewModels;
using CureMe.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Configuration;

namespace CureMe.Controllers
{
    /// <summary>
    /// Controller for managing the doctor's dashboard, including verification meeting scheduling.
    /// It handles the doctor verification form and assigning of staff to the verification meeting
    /// </summary>
    [Authorize(Roles = "Doctor")]
    public class DoctorsDashboardController: Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<DoctorsDashboardController> _logger;
        private IConfiguration _configuration { get; }
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="DoctorsDashboardController"/> class.
        /// </summary>
        /// <param name="context">The database context for accessing application data.</param>
        /// <param name="userManager">The user manager for accessing user-related data.</param>
        /// <param name="emailSender">The email sender for sending email notifications.</param>
        /// <param name="logger">The logger for logging errors and actions.</param>
        public DoctorsDashboardController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IEmailSender emailSender, ILogger<DoctorsDashboardController> logger, IConfiguration configuration, HttpClient httpClient)
        {
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;
            _logger = logger;
            _configuration = configuration;
            _httpClient = httpClient;
        }

        /// <summary>
        /// Displays the doctor's dashboard, including the status of their verification request.
        /// </summary>
        /// <returns>A view displaying the doctor's dashboard with the verification status.</returns>
        public async Task<IActionResult> DoctorsDashboard()
        { 
            //get current doctor details and check if he is already verified or not to render respective view
            var userEmail = _userManager.GetUserAsync(User).Result.Email;

            DoctorsDetails doctorsDetails = await _context.DoctorsDetails.FirstOrDefaultAsync(doctor => doctor.Email == userEmail);

            @ViewBag.AppliedForVerification = "Not Applied";

            if (doctorsDetails != null && !doctorsDetails.Verified)
            {   
                @ViewBag.AppliedForVerification = "Applied"; 
            }
            else if (doctorsDetails != null && doctorsDetails.Verified)
            {
                @ViewBag.AppliedForVerification = "Already Approved";
            }

            return View();
        }

        /// <summary>
        /// Selects the staff member with the least number of meetings for the doctor's verification meeting.
        /// </summary>
        /// <param name="doctorAndMeetingDetails">The doctor and meeting details for scheduling the meeting.</param>
        /// <returns>A tuple containing the staff ID with the least meetings and a boolean indicating availability.</returns>
        public async Task<(string, bool)> SelectStaffWithLeastMeetings(DoctorDetailsAndMeetingDetails doctorAndMeetingDetails)
        {
            // get staff with least meetings and available time slot for doctor verification meeting
            var StaffMeetings = await _context.DoctorVerificationMeetings
                .GroupBy(m => m.StaffId)
                .Select(m => new {
                    StaffId = m.Key,
                    Count = m.Count()
                })
                .OrderBy(g => g.Count)
                .ToListAsync();

            string StaffIdWithLeastMeetings = "";
            bool NoStaffAvailable = true;

            for (var i = 0; i < StaffMeetings.Count(); i++)
            {
                StaffIdWithLeastMeetings = StaffMeetings[i].StaffId;

                var duplicateMeetingSchedule = await _context.DoctorVerificationMeetings
                    .FirstOrDefaultAsync(m =>
                        m.StaffId == StaffIdWithLeastMeetings &&
                        m.Time == doctorAndMeetingDetails.DoctorVerificationMeeting.Time &&
                        m.Date == doctorAndMeetingDetails.DoctorVerificationMeeting.Date
                    );

                if (duplicateMeetingSchedule == null)
                {
                    // if no duplicate meeting of that staff is found then keep StaffIdWithLeastMeetings and consider this staff for new meeting
                    NoStaffAvailable = false;
                    return (StaffIdWithLeastMeetings, NoStaffAvailable);
                }
            }
            return (StaffIdWithLeastMeetings, NoStaffAvailable);
        }

        /// <summary>
        /// Sets the doctor's email in the provided doctor and meeting details.
        /// </summary>
        /// <param name="doctorAndMeetingDetails">The doctor and meeting details to be updated with the doctor's email.</param>
        /// <returns>A tuple containing the updated doctor and meeting details and a boolean indicating success.</returns>
        public async Task<(DoctorDetailsAndMeetingDetails, bool)> SetDoctorsEmail (DoctorDetailsAndMeetingDetails doctorAndMeetingDetails)
        {
            try
            {
                IdentityUser doctor = await _userManager.GetUserAsync(User) ?? throw new Exception("Unable to find user details");

                doctorAndMeetingDetails.DoctorsDetails.Email = doctor.Email;

                return (doctorAndMeetingDetails, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to find current doctor user");

                return (doctorAndMeetingDetails, false);
            }
        }

        /// <summary>
        /// Sends an email to the staff and doctor about a scheduled verification meeting.
        /// </summary>
        /// <param name="meeting">The verification meeting details.</param>
        /// <param name="DoctorName">The name of the doctor requesting the verification meeting.</param>
        /// <returns>A boolean indicating whether the email was successfully sent.</returns>
        public async Task<bool> sendEmailToStaffAndDoctor( DoctorVerificationMeeting meeting, string DoctorName )
        {
            // send email to staff about scheduled meeting with doctor
            var htmlMessage = @"
                    <html>
                    <body>
                        <div style='padding: 20px; border: 1px solid #ccc; border-radius: 5px; background-color: #f9f9f9;'>
                            <h2 style='color: #4A90E2;'>New Doctor Verification Request</h2>
                            <p style='font-size: 16px;'>
                                A new verification has been requested by <strong>" + DoctorName + @"</strong>.
                            </p>
                            <p style='font-size: 16px;'>
                                <strong>Date:</strong> " + meeting.Date + @"<br>
                                <strong>Time:</strong> " + meeting.Time + @"
                            </p>
                            <p style='font-size: 16px;'>
                                Please be ready to contact the doctor at the scheduled time.
                            </p>
                            <footer style='margin-top: 20px; font-size: 12px; color: #888;'>
                                Thank you for your attention!
                            </footer>
                        </div>
                    </body>
                    </html>";

            try
            {
                var staff = await _userManager.FindByIdAsync(meeting.StaffId);

                if (staff == null)
                {
                    throw new Exception("Staff member not found.");
                }

                await _emailSender.SendEmailAsync(staff.Email, "Doctor Verification Requested", htmlMessage);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed sending email to doctor and staff");

                return false;
            }
        }

        /// <summary>
        /// Handles the POST request for the doctor's dashboard, including scheduling a verification meeting.
        /// </summary>
        /// <param name="doctorAndMeetingDetails">The details of the doctor and verification meeting to be scheduled.</param>
        /// <returns>A redirect to the doctor's dashboard or a view with error messages.</returns>
        [HttpPost]
        public async Task<IActionResult> DoctorsDashboard(DoctorDetailsAndMeetingDetails doctorAndMeetingDetails)
        {
            if (!ModelState.IsValid)
            {
                @ViewBag.AppliedForVerification = "Not Applied";
                return View(doctorAndMeetingDetails);
            }

            (string staffId, bool noStaffAvailable) selectedStaffIdAndAvailability = await SelectStaffWithLeastMeetings(doctorAndMeetingDetails);

            //if StaffIdWithLeastMeetings = still 0 then logic to add error message saying that datetime slot is currently unavailable
            if (selectedStaffIdAndAvailability.noStaffAvailable)
            {
                TempData["ErrorMessage"] = "Sorry! This Time Slot Is Unavailable";

                return View(doctorAndMeetingDetails);
            }

            (DoctorDetailsAndMeetingDetails, bool) doctorAndMeetingDetailsUpdated = await SetDoctorsEmail(doctorAndMeetingDetails);

            if (doctorAndMeetingDetailsUpdated.Item2)
            {
                doctorAndMeetingDetails = doctorAndMeetingDetailsUpdated.Item1;
            }
            else
            {
                _logger.LogError("Error Submitting Doctor Verification Meeting Form, Please Try Again");

                TempData["ErrorMessage"] = "Error Submitting, Please Try Again";

                return View(doctorAndMeetingDetails);
            };

            if (doctorAndMeetingDetails.DoctorsDetails.Email != null)
            {
                DoctorVerificationMeeting meeting = new();

                using (var transaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        _context.DoctorsDetails.Add(doctorAndMeetingDetails.DoctorsDetails);
                        _context.SaveChanges();

                        var doctorId = doctorAndMeetingDetails.DoctorsDetails.Id;

                        meeting = new DoctorVerificationMeeting
                        {
                            StaffId = selectedStaffIdAndAvailability.staffId,
                            DoctorId = doctorId,
                            Time = doctorAndMeetingDetails.DoctorVerificationMeeting.Time,
                            Date = doctorAndMeetingDetails.DoctorVerificationMeeting.Date
                        };

                        _context.DoctorVerificationMeetings.Add(meeting);
                        _context.SaveChanges();

                        var emailSendSuccess = await sendEmailToStaffAndDoctor(meeting, doctorAndMeetingDetails.DoctorsDetails.Name);

                        if (!emailSendSuccess)
                        {
                            throw new Exception("Failed sending email");
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed saving doctor details and verification meeting to the database");

                        transaction.Rollback();

                        TempData["ErrorMessage"] = "Failed Scheduling Meeting";

                        return View(doctorAndMeetingDetails);
                    }
                }

                TempData["SuccessMessage"] = "Meeting Scheduled Successfully";
            }

            return RedirectToAction("DoctorsDashboard");
        }
    }
}
