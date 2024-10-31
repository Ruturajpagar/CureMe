using CureMe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Text.Encodings.Web;
using System.Text;
using CureMe.Data;
using Microsoft.EntityFrameworkCore;

namespace CureMe.Controllers
{
    public class AdminController: Controller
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

            // Combine both lists and filter out the current user
            IEnumerable<IdentityUser> allStaffList = staffUsers.Concat(adminUsers)
                                      .Where(user => user.Id != currentUserId)
                                      .ToList();

            return View(allStaffList);
        }

        public async Task<IActionResult> CreateStaff()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateStaff(StaffRegistration staffDetails)
        {
            var user = new ApplicationUser
            {
                UserName = staffDetails.Email,
                Email = staffDetails.Email,
            };

            var result = await _userManager.CreateAsync(user, staffDetails.Password);

            if (result.Succeeded)
            {
                // Assign the role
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

                // Generate email confirmation token
                var userId = await _userManager.GetUserIdAsync(user);
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                //decode and confirm the token

                code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
                var result2 = await _userManager.ConfirmEmailAsync(user, code);


                //var callbackUrl = Url.Action(
                //    "ConfirmEmail", // Action name in AccountController
                //    "Account", // Controller name
                //    new { area = "Identity", userId = userId, code = code },
                //    protocol: Request.Scheme);

                //// Send confirmation email
                //await _emailSender.SendEmailAsync(user.Email, "Confirm your email",
                //    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                //// Optionally, redirect to a confirmation page or show a success message
                return RedirectToAction("AdminDashboard");
            }

            // If we got this far, something failed, redisplay form
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View();
        }

        public async Task<IActionResult> DeleteStaff(string id)
        {
            IdentityUser user = await _userManager.FindByIdAsync(id);
            return View(user);
        }

        [HttpPost, ActionName("DeleteStaff")]
        public async Task<IActionResult> ConfirmDeleteStaff(string id)
        {
            IdentityUser user = await _userManager.FindByIdAsync(id);
            await _userManager.DeleteAsync(user);

            if (await _userManager.IsInRoleAsync(user, "Staff"))
            {
                await _context.DoctorVerificationMeetings
                    .Where(m => m.StaffId == user.Id)
                    .ExecuteDeleteAsync();
            }
            return RedirectToAction("AdminDashboard");
        }
    }
}
