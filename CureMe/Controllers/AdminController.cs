using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CureMe.Controllers
{
    public class AdminController: Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        public AdminController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> AdminDashboard()
        {
            IEnumerable<IdentityUser> usersList = await _userManager.GetUsersInRoleAsync("Staff");
            return View(usersList);
        }
    }
}
