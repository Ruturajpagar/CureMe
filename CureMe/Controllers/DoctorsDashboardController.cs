using CureMe.Controllers.Interfaces;
using CureMe.Data;
using CureMe.Models;
using CureMe.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CureMe.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class DoctorsDashboardController: Controller, IDoctorsDashboardController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;
        public DoctorsDashboardController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;
        }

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

        [HttpPost]
        public async Task<IActionResult> DoctorsDashboard(DoctorDetailsAndMeetingDetails doctorAndMeetingDetails)
        {
            if (!ModelState.IsValid)
            {
                @ViewBag.AppliedForVerification = "Not Applied";
                return View(doctorAndMeetingDetails);
            }

            // start func block input doctorAndMeetingDetails
            (string, bool) selectedStaffIdAndAvailability = await SelectStaffWithLeastMeetings(doctorAndMeetingDetails);

            //end function block output staffIdWithLeastMeeting

            //if StaffIdWithLeastMeetings = still 0 then logic to add error message saying that datetime slot is currently unavailable
            if (selectedStaffIdAndAvailability.Item2)
            {
                TempData["ErrorMessage"] = "Sorry! This Time Slot Is Unavailable";

                return View(doctorAndMeetingDetails);
            }
            
            var userEmail = _userManager.GetUserAsync(User).Result.Email;

            doctorAndMeetingDetails.DoctorsDetails.Email = userEmail;

            if (doctorAndMeetingDetails.DoctorsDetails.Email != null)
            { 
                _context.DoctorsDetails.Add(doctorAndMeetingDetails.DoctorsDetails);
                _context.SaveChanges();

                var doctorId = doctorAndMeetingDetails.DoctorsDetails.Id;

                var meeting = new DoctorVerificationMeeting
                {
                    StaffId = selectedStaffIdAndAvailability.Item1,
                    DoctorId = doctorId,
                    Time = doctorAndMeetingDetails.DoctorVerificationMeeting.Time,
                    Date = doctorAndMeetingDetails.DoctorVerificationMeeting.Date
                };
                _context.DoctorVerificationMeetings.Add(meeting);
                _context.SaveChanges();

                var doctor = await _userManager.FindByEmailAsync(userEmail);
                var staff = await _userManager.FindByIdAsync(selectedStaffIdAndAvailability.Item1);

                // send email to staff about scheduled meeting with doctor
                var htmlMessage = @"
                    <html>
                    <body>
                        <div style='padding: 20px; border: 1px solid #ccc; border-radius: 5px; background-color: #f9f9f9;'>
                            <h2 style='color: #4A90E2;'>New Doctor Verification Request</h2>
                            <p style='font-size: 16px;'>
                                A new verification has been requested by <strong>" + doctor.UserName + @"</strong>.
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

                // remove this try catch after unit testing the staff selection logic and seeing why the staff email gets empty
                try
                {
                    await _emailSender.SendEmailAsync(staff.Email, "Doctor Verification Requested", htmlMessage);
                }
                catch (Exception ex)
                {
                    await _emailSender.SendEmailAsync("staff1@gmail.com", "Doctor Verification Requested", htmlMessage);
                }

                TempData["SuccessMessage"] = "Meeting Scheduled Successfully";
            }

            return RedirectToAction("DoctorsDashboard");
        }
    }
}
