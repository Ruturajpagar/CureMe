using CureMe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using CureMe.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CureMe.Controllers
{
    /// <summary>
    /// Admin Controller is only accessible to Admin role users.
    /// It handles AdminDashboard, CreateStaff and DeleteStaff Actions
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class AdminController: Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<AdminController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminController"/> class.
        /// </summary>
        /// <param name="context">The <see cref="ApplicationDbContext"/> to connect with the database.</param>
        /// <param name="userManager">The <see cref="UserManager{IdentityUser}"/> for user management operations.</param>
        /// <param name="emailSender">The <see cref="IEmailSender"/> for sending emails.</param>
        public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IEmailSender emailSender, ILogger<AdminController> logger)
        {
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;
            _logger = logger;
        }

        /// <summary>
        /// Gets all staff and admin users, excluding the current logged-in user, and returns them to the Admin Dashboard.
        /// </summary>
        /// <returns>
        /// A <see cref="Task{IActionResult}"/> representing the asynchronous operation. The result contains the Admin Dashboard view with the list of all staff and admin users, excluding the current user.
        /// </returns>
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

        /// <summary>
        /// Displays the "Create Staff" page where new staff members can be created.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> representing the "CreateStaff" view.
        /// </returns>
        public IActionResult CreateStaff()
        {
            return View();
        }

        /// <summary>
        /// Creates a new staff member based on the provided details.
        /// </summary>
        /// <param name="staffDetails">The <see cref="StaffRegistration"/> object containing the details for the new staff member, including email, password, and role.</param>
        /// <returns>
        /// A <see cref="Task{IActionResult}"/> representing the asynchronous operation. The result can either redirect to the Admin Dashboard if successful or return to the view with validation errors if failed.
        /// </returns>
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

        /// <summary>
        /// Displays the "Delete Staff" page for confirming the deletion of a staff member.
        /// </summary>
        /// <param name="id">The ID of the staff member to delete.</param>
        /// <returns>
        /// A <see cref="Task{IActionResult}"/> representing the asynchronous operation. The result contains the DeleteStaff view.
        /// </returns>
        public async Task<IActionResult> DeleteStaff(string id)
        {
            IdentityUser user = await _userManager.FindByIdAsync(id);

            return View(user);
        }

        /// <summary>
        /// Confirms the deletion of a staff member and removes them from the system.
        /// </summary>
        /// <param name="id">The ID of the staff member to delete.</param>
        /// <returns>
        /// A <see cref="Task{IActionResult}"/> representing the asynchronous operation. The result can either redirect to the Admin Dashboard or display an error message if the deletion fails.
        /// </returns>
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
                _logger.LogError(ex.Message);

                TempData["ErrorMessage"] = "Error Deleting Staff";

                return RedirectToAction("AdminDashboard");
            }
        }
    }
}
