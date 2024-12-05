using CureMe.Data;
using CureMe.Models;
using CureMe.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CureMe.Controllers.Interfaces;

namespace CureMe.Controllers
{
    [Authorize(Roles = "Patient")]
    public class DoctorsListController: Controller, IDoctorsListController
    {
        private readonly ApplicationDbContext _context;
        private readonly CalculateDistance _calculateDistance;

        public DoctorsListController(ApplicationDbContext context, CalculateDistance calculateDistance)
        {
            _context = context;
            _calculateDistance = calculateDistance;
        }

        public async Task<IActionResult> DoctorsList(string categories, string latitude, string longitude)
        {
            double lat = Convert.ToDouble(latitude);
            double lon = Convert.ToDouble(longitude);

            // depending on data in url show doctors of that categories or 
            // if user latitude and longitude is present sort doctors based on location nearest first
            if (string.IsNullOrEmpty(categories))
            {
                if (string.IsNullOrEmpty(latitude) || string.IsNullOrEmpty(longitude))
                {
                    IEnumerable<DoctorsDetails> doctorsDetails = await _context.DoctorsDetails
                        .Where(d => d.Verified == true)
                        .OrderBy(d => d.Name)
                        .ToListAsync();

                    return View(doctorsDetails);
                }

                IEnumerable<DoctorsDetails> doctorsSorted = await _context.DoctorsDetails
                .ToListAsync();

                doctorsSorted = doctorsSorted
                    .Select(doctor => new DoctorsDetails
                    {
                        Id = doctor.Id,
                        Name = doctor.Name,
                        Email = doctor.Email,
                        Qualification = doctor.Qualification,
                        ShortAddress = doctor.ShortAddress,
                        GeoLocation = doctor.GeoLocation,
                        Category = doctor.Category,
                        Verified = doctor.Verified,
                        Distance = _calculateDistance.CalculateGeoDistance(lat, lon, doctor.GeoLocation)
                    })
                    .Where(d => d.Distance > -1 && d.Verified == true)
                    .OrderBy(d => d.Distance)
                    .ToList();
                    // in above where remove distance > -1 as it will always be more than 0
                    
                return View(doctorsSorted);
            }

            IEnumerable<string> categoriesList = categories
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(c => c.Trim())
            .ToList();

            IEnumerable<DoctorsDetails> doctors = await _context.DoctorsDetails
                .Where(d => categoriesList.Contains(d.Category) && d.Verified == true)
                .OrderBy(d => d.Name)
                .ToListAsync();

            if (string.IsNullOrEmpty(latitude) || string.IsNullOrEmpty(longitude))
            {
                return View(doctors);
            }

            doctors = doctors
                    .Select(doctor => new DoctorsDetails
                    {
                        Id = doctor.Id,
                        Name = doctor.Name,
                        Email = doctor.Email,
                        Qualification = doctor.Qualification,
                        ShortAddress = doctor.ShortAddress,
                        GeoLocation = doctor.GeoLocation,
                        Category = doctor.Category,
                        Verified = doctor.Verified,
                        Distance = _calculateDistance.CalculateGeoDistance(lat, lon, doctor.GeoLocation)
                    })
                    .Where(d => d.Distance > 0 && d.Verified == true) 
                    .OrderBy(d => d.Distance) 
                    .ToList();

            return View(doctors);
        }

        public async Task<IActionResult> DoctorDetails(int id)
        {
            var doctorsDetails = await _context.DoctorsDetails.FirstOrDefaultAsync(d => d.Id == id);

            if (doctorsDetails == null)
            {
                TempData["ErrorMessage"] = "Failed to get doctor details";
                return NotFound();
            }

            return View(doctorsDetails);
        }
    }
}
