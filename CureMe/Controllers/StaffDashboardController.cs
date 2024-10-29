using CureMe.Data;
using CureMe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CureMe.Controllers
{
    public class StaffDashboardController: Controller
    {
        private readonly ApplicationDbContext _context;
        public StaffDashboardController(ApplicationDbContext context)
        { 
            _context = context;
        }

        public async Task<ActionResult> StaffDashBoard()
        {
            List<DoctorsDetails> doctorsList = await _context.DoctorsDetails.OrderBy(d => d.Verified).ToListAsync();
            return View(doctorsList);
        }

        public ActionResult VerifyDoctor(int doctorId)
        {
            DoctorsDetails doctorDetails = _context.DoctorsDetails.FirstOrDefaultAsync(doctor => doctor.Id == doctorId).Result;
            return View(doctorDetails);
        }

        [HttpPost, ActionName("VerifyDoctor")]
        public ActionResult VerifyDoctorPost(int id)
        {
            DoctorsDetails doctor = _context.DoctorsDetails.FirstOrDefaultAsync(doctor => doctor.Id == id).Result;
            if (doctor != null)
            {
                doctor.Verified = true;
                _context.DoctorsDetails.Update(doctor);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Doctor verified successfully.";
            }
            return RedirectToAction("StaffDashboard");
        }

        public async Task<IActionResult> RemoveDoctor(int doctorId)
        {
            DoctorsDetails doctorDetails = await _context.DoctorsDetails.FirstOrDefaultAsync(doctor => doctor.Id == doctorId);
            return View(doctorDetails);
        }

        [HttpPost, ActionName("RemoveDoctor")]
        public async Task<IActionResult> RemoveDoctorPost(int doctorId)
        {
            DoctorsDetails doctorDetails = await _context.DoctorsDetails.FirstOrDefaultAsync(doctor => doctor.Id == doctorId);
            _context.DoctorsDetails.Remove(doctorDetails);
            _context.SaveChanges();

            return RedirectToAction("StaffDashboard");
        }
    }
}
