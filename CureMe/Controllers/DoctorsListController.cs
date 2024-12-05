using CureMe.Data;
using CureMe.Models;
using CureMe.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CureMe.Controllers
{
    /// <summary>
    /// Controller for managing the doctor's list, including filtering doctors by category and location.
    /// It handles the display of doctors list to users with proper sortings base on categories and nearest locations
    /// </summary>
    [Authorize(Roles = "Patient")]
    public class DoctorsListController: Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CalculateDistance _calculateDistance;
        private readonly ILogger<DoctorsListController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="DoctorsListController"/> class.
        /// </summary>
        /// <param name="context">The database context for accessing doctor data.</param>
        /// <param name="calculateDistance">The service for calculating the distance between locations.</param>
        public DoctorsListController(ApplicationDbContext context, CalculateDistance calculateDistance, ILogger<DoctorsListController> logger)
        {
            _context = context;
            _calculateDistance = calculateDistance;
            _logger = logger;
        }

        /// <summary>
        /// Displays a list of doctors based on selected categories or sorted by proximity to the provided location.
        /// </summary>
        /// <param name="categories">A comma-separated list of doctor categories to filter the results.</param>
        /// <param name="latitude">The latitude of the patient's location to sort doctors by proximity.</param>
        /// <param name="longitude">The longitude of the patient's location to sort doctors by proximity.</param>
        /// <returns>A view displaying the filtered list of doctors.</returns>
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

        /// <summary>
        /// Displays the details of a specific doctor.
        /// </summary>
        /// <param name="id">The ID of the doctor whose details are to be displayed.</param>
        /// <returns>A view displaying the doctor's details.</returns>
        public async Task<IActionResult> DoctorDetails(int id) {
            var doctorsDetails = await _context.DoctorsDetails.FirstOrDefaultAsync(d => d.Id == id);

            if (doctorsDetails == null)
            {
                _logger.LogError("Failed to get doctor details");

                TempData["ErrorMessage"] = "Failed to get doctor details";
                
                return NotFound();
            }

            return View(doctorsDetails);
        }
    }
}
