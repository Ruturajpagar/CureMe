using CureMe.Data;
using CureMe.Models;
using CureMe.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace CureMe.Controllers
{
    public class DoctorsDashboardController: Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        public DoctorsDashboardController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> DoctorsDashboard()
        { 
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

        [HttpPost]
        public async Task<IActionResult> DoctorsDashboard(DoctorDetailsAndMeetingDetails doctorAndMeetingDetails)
        {
            var StaffMeetings = await _context.DoctorVerificationMeetings
                .GroupBy(m => m.StaffId)
                .Select(m => new {
                    StaffId = m.Key,
                    Count = m.Count()
                })
                .OrderBy(g => g.Count)
                .ToListAsync();

            var StaffIdWithLeastMeetings = "";
            for ( var i = 0; i < StaffMeetings.Count(); i++)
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
                    break;
                }
            }

            //if StaffIdWithLeastMeetings = still 0 then logic to add error message saying that datetime slot is currently unavailable
            
            var userEmail = _userManager.GetUserAsync(User).Result.Email;

            doctorAndMeetingDetails.DoctorsDetails.Email = userEmail;

            if (doctorAndMeetingDetails.DoctorsDetails.Email != null)
            { 
                _context.DoctorsDetails.Add(doctorAndMeetingDetails.DoctorsDetails);
                _context.SaveChanges();

                var doctorId = doctorAndMeetingDetails.DoctorsDetails.Id;

                //await _userManager.GetUsersInRoleAsync("Staff");
                //var StaffMeetings = await _context.DoctorVerificationMeetings.GroupBy(m=>m.StaffId).ToListAsync();

                //var LowestMeetingsStaff = StaffMeetings.FirstOrDefault();

                //var StaffToScheduleMeeting = LowestMeetingsStaff.StaffId;

                //change the staffId later on
                var meeting = new DoctorVerificationMeeting
                {
                    StaffId = StaffIdWithLeastMeetings,
                    DoctorId = doctorId,
                    Time = doctorAndMeetingDetails.DoctorVerificationMeeting.Time,
                    Date = doctorAndMeetingDetails.DoctorVerificationMeeting.Date
                };
                _context.DoctorVerificationMeetings.Add(meeting);
                _context.SaveChanges();
            }

            //ensure logic if saveChanges failed
            return RedirectToAction("DoctorsDashboard");
        }
    }
}
