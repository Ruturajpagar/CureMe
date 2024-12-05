using CureMe.Data;
using CureMe.Models;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CureMe.Controllers;
using CureMe.Services;
using Microsoft.AspNetCore.Mvc;
using Castle.Core.Logging;
using Microsoft.Extensions.Logging;

namespace CureMeTests.ControllerTests
{
    public class DoctorsListTests
    {
        private readonly DoctorsListController _controller;
        private readonly ApplicationDbContext _context;
        private readonly CalculateDistance _calculateDistance;
        private readonly Mock<ILogger<DoctorsListController>> _logger;

        public DoctorsListTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TempDatabase").Options;

            _context = new ApplicationDbContext(options);

            _context.AddRange(
                new DoctorsDetails { Id = 1, Category = "General Practitioner", Distance = 0, Email = "harry@gmail.com", GeoLocation = "27.234324, 72.234323", Name = "Harry Rajput", Qualification = "MBBS General", ShortAddress = "Chinchwad Pune", Verified = true },
                new DoctorsDetails { Id = 2, Category = "Neurologist", Distance = 0, Email = "rohan@gmail.com", GeoLocation = "14.234324, 89.234323", Name = "Rohan Rajput", Qualification = "MBBS General", ShortAddress = "Mumbai Naka Nashik", Verified = true },
                new DoctorsDetails { Id = 3, Category = "Rheumatologist", Distance = 0, Email = "garyy@gmail.com", GeoLocation = "14.234324, 89.234323", Name = "Garry Martin", Qualification = "MBBS Rheuma", ShortAddress = "Hanuman Nagar Nashik", Verified = false }
            );
            _context.SaveChanges();

            _calculateDistance = new CalculateDistance();

            _logger = new Mock<ILogger<DoctorsListController>>();

            _controller = new DoctorsListController(_context, _calculateDistance, _logger.Object);
        }

        
        [Theory]
        [InlineData("", "15.371267200395435", "73.8424587249756")]
        public async Task ReturnsDoctorsListForAllDifferentParameterValues ( string categories, string latitude, string longitude)
        {
            //Arrange
            //Act
            var result = await _controller.DoctorsList( categories, latitude, longitude );

            //Assert
            var viewResult = Assert.IsType<ViewResult>(result);

            var model = Assert.IsAssignableFrom<IEnumerable<DoctorsDetails>>(viewResult.ViewData.Model);
            Assert.IsAssignableFrom<IEnumerable<DoctorsDetails>>(viewResult.ViewData.Model);
            Assert.Equal(2, model.Count());
        }
    }
}
