using CureMe.Data;
using CureMe.Models;
using CureMe.Models.ViewModels;
using CureMe.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace CureMe.Controllers
{
    public class DoctorsListController: Controller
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

            if (string.IsNullOrEmpty(categories))
            {
                if (string.IsNullOrEmpty(latitude) || string.IsNullOrEmpty(longitude))
                {
                    
                    //make ascending to doctor names and make one search input by location
                    List<DoctorsDetails> doctorsDetails = await _context.DoctorsDetails.OrderBy(d => d.Name).ToListAsync();
                    return View(doctorsDetails);
                }

                List<DoctorsDetails> doctorsSorted = await _context.DoctorsDetails
                .ToListAsync(); // Get data from the database first

                // Now perform the calculation on the client-side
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
                    .Where(d => d.Distance > 0)  // Optionally filter out invalid distances
                    .OrderBy(d => d.Distance)    // Sort by the calculated distance
                    .ToList();                  // Final list of sorted doctors

                return View(doctorsSorted);


            }

            List<string> categoriesList = categories
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries) // Split by comma
            .Select(c => c.Trim()) // Trim whitespace from each category
            .ToList();

            List<DoctorsDetails> doctors = await _context.DoctorsDetails
                .Where(d => categoriesList.Contains(d.Category))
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
                    .Where(d => d.Distance > 0)  // Optionally filter out invalid distances
                    .OrderBy(d => d.Distance)    // Sort by the calculated distance
                    .ToList();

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
