using Microsoft.AspNetCore.Mvc;

namespace CureMe.Controllers
{
    public class AdminController: Controller
    {
        public async Task<IActionResult> AdminDashboard()
        {
            return View();
        }
    }
}
