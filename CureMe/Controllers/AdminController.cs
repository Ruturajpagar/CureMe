using CureMe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using CureMe.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using CureMe.Controllers.Interfaces;

namespace CureMe.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController: Controller, IAdminController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;

        public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;
        }

        public async Task<IActionResult> AdminDashboard()
        {
            var staffUsers = await _userManager.GetUsersInRoleAsync("Staff");
            var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
            var currentUserId = _userManager.GetUserId(User);

            // Combine staff and admin lists and filter out the current user
            IEnumerable<IdentityUser> allStaffList = staffUsers.Concat(adminUsers)
                                      .Where(user => user.Id != currentUserId)
                                      .ToList();

            var applicationUsers = allStaffList.Cast<ApplicationUser>().ToList();

            return View(applicationUsers);
        }

        public IActionResult CreateStaff()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateStaff(StaffRegistration staffDetails)
        {
            if (!ModelState.IsValid)
            {
                return View(staffDetails);
            }

            var user = new ApplicationUser
            {
                FullName = staffDetails.Name,
                UserName = staffDetails.Email,
                Email = staffDetails.Email,
                EmailConfirmed = true
            };

            // create new user with autoconfirmed email
            var result = await _userManager.CreateAsync(user, staffDetails.Password);

            if (result.Succeeded)
            {
                // give new user admin or staff role
                if (staffDetails.IsAdmin)
                {
                    await _userManager.AddToRoleAsync(user, "Admin");
                }
                else
                {
                    await _userManager.AddToRoleAsync(user, "Staff");

                    DoctorVerificationMeeting meetingPreparation = new DoctorVerificationMeeting
                    {
                        StaffId = user.Id,
                        DoctorId = 0,
                        Date = DateOnly.Parse("2000-01-01"),
                        Time = TimeOnly.Parse("04:00:00.1000000")
                    };

                    await _context.DoctorVerificationMeetings.AddAsync(meetingPreparation);
                }

                // send email to newly created user with login details
                var htmlMessage = @"
                    <html>
                    <body>
                        <div style='padding: 20px; border: 1px solid #ccc; border-radius: 5px; background-color: #f9f9f9;'>
                            <h2 style='color: #4A90E2;'>Account Created Successfully</h2>
                            <p style='font-size: 16px;'>
                                Admin has created an account for you with the following details:
                            </p>
                            <ul style='font-size: 16px;'>
                                <li><strong>Email:</strong> " + user.Email + @"</li>
                                <li><strong>Password:</strong> " + staffDetails.Password + @"</li>
                                <li><strong>Role:</strong> " + (staffDetails.IsAdmin ? "Admin" : "Staff") + @"</li>
                            </ul>
                            <p style='font-size: 16px;'>
                                Please keep your login details secure. You can log in to the application using your email and password.
                            </p>
                            <footer style='margin-top: 20px; font-size: 12px; color: #888;'>
                                Thank you!
                            </footer>
                        </div>
                    </body>
                    </html>";

                await _emailSender.SendEmailAsync(user.Email, "Your Account Created Successfully", htmlMessage);

                TempData["SuccessMessage"] = "User Created Successfully";

                return RedirectToAction("AdminDashboard");
            }
            // show errors on form if any
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(staffDetails);
        }

        public async Task<IActionResult> DeleteStaff(string id)
        {
            IdentityUser user = await _userManager.FindByIdAsync(id);

            return View(user);
        }

        [HttpPost, ActionName("DeleteStaff")]
        public async Task<IActionResult> ConfirmDeleteStaff(string id)
        {
            try
            {
                IdentityUser user = await _userManager.FindByIdAsync(id);

                // delete user
                await _userManager.DeleteAsync(user);

                if (await _userManager.IsInRoleAsync(user, "Staff"))
                {
                    // if deleted user is staff, cancel its all verification meetings with doctors
                    await _context.DoctorVerificationMeetings
                        .Where(m => m.StaffId == user.Id)
                        .ExecuteDeleteAsync();
                }

                TempData["SuccessMessage"] = "Staff Deleted Successfully";

                return RedirectToAction("AdminDashboard");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error Deleting Staff";

                return RedirectToAction("AdminDashboard");
            }
        }
    }
}
