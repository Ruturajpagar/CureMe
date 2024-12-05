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
    [Authorize(Roles = "Staff")]
    public class StaffDashboardController: Controller, IStaffDashboardController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<StaffDashboardController> _logger;

        public StaffDashboardController(ApplicationDbContext context, IEmailSender emailSender, UserManager<IdentityUser> userManager, ILogger<StaffDashboardController> logger)
        {
            _context = context;
            _emailSender = emailSender;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<ActionResult> StaffDashBoard()
        {
            List<DoctorsDetails> doctorsList = await _context.DoctorsDetails.OrderBy(d => d.Verified).ToListAsync();
            
            return View(doctorsList);
        }

        // get list of doctor verification meetings assigned to current staff user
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

        public async Task<IActionResult> VerifyDoctor(int doctorId, string origin)
        {
            DoctorsDetails doctorDetails = await _context.DoctorsDetails.FirstOrDefaultAsync(doctor => doctor.Id == doctorId);

            TempData["Origin"] = origin;
            
            return View(doctorDetails);
        }

        public async Task<DoctorsDetails?> GetDoctorById(int doctorId)
        { 
            return await _context.DoctorsDetails.FirstOrDefaultAsync(doctor => doctor.Id == doctorId);
        }

        public async Task<bool> UpdateDoctor(DoctorsDetails doctor)
        {
            _context.DoctorsDetails.Update(doctor);
            var Result = await _context.SaveChangesAsync();

            return Result > 0;
        }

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

        // verify the doctor account and notify him through email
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

        public async Task<IActionResult> RemoveDoctor(int doctorId, string origin)
        {
            DoctorsDetails doctorDetails = await _context.DoctorsDetails.FirstOrDefaultAsync(doctor => doctor.Id == doctorId);

            TempData["Origin"] = origin;

            return View(doctorDetails);
        }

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
