using CureMe.Data;
using CureMe.Models;
using CureMe.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace CureMe.Controllers
{
    public class DoctorsListController: Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorsListController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> DoctorsList(string categories)
        {
            if (categories == null || categories == "")
            {
                List<DoctorsDetails> doctorsAll = await _context.DoctorsDetails.ToListAsync();
                return View(doctorsAll);
            }

            List<string> categoriesList = categories
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries) // Split by comma
            .Select(c => c.Trim()) // Trim whitespace from each category
            .ToList();

            List<DoctorsDetails> doctors = await _context.DoctorsDetails
                .Where(d => categoriesList.Contains(d.Category))
                .ToListAsync();

            return View(doctors);
        }

        public async Task<IActionResult> DoctorDetails(int id) {
            var doctorsDetails = await _context.DoctorsDetails.FirstOrDefaultAsync(d => d.Id == id);

            if (doctorsDetails == null)
            {
                return NotFound();
            }

            return View(doctorsDetails);
        }
    }
}
