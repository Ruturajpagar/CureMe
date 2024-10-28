using CureMe.Data;
using CureMe.Models;
using CureMe.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SQLitePCL;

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

        public IActionResult DoctorsDashboard()
        {
            
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DoctorsDashboard(DoctorDetailsAndMeetingDetails doctorAndMeetingDetails)
        {
            var userEmail = _userManager.GetUserAsync(User).Result.Email;

            doctorAndMeetingDetails.DoctorsDetails.Email = userEmail;

            if (doctorAndMeetingDetails.DoctorsDetails.Email != null)
            { 
                _context.DoctorsDetails.Add(doctorAndMeetingDetails.DoctorsDetails);
                _context.SaveChanges();

                var doctorId = doctorAndMeetingDetails.DoctorsDetails.Id;

                //change the staffId later on
                var meeting = new DoctorVerificationMeeting
                {
                    StaffId = 123,
                    DoctorId = doctorId,
                    Time = doctorAndMeetingDetails.DoctorVerificationMeeting.Time,
                    Date = doctorAndMeetingDetails.DoctorVerificationMeeting.Date
                };
                _context.DoctorVerificationMeetings.Add(meeting);
                _context.SaveChanges();
            }

            return View();
        }
    }
}
