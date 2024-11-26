using CureMe.Controllers;
using CureMe.Data;
using CureMe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace CureMeTests.ControllerTests
{
    public class MyAppointmentsTests
    {
        private readonly Mock<UserManager<IdentityUser>> _mockUserManager;
        private readonly MyAppointmentsController _controller;
        private readonly ApplicationDbContext _context;

        public MyAppointmentsTests()
        {
            // 1. Create a mock UserManager
            var mockUser = new Mock<IdentityUser>();
            mockUser.Setup(u => u.Id).Returns("U1"); // Set up a mock user ID.

            _mockUserManager = new Mock<UserManager<IdentityUser>>(
                new Mock<IUserStore<IdentityUser>>().Object, null, null, null, null, null, null, null, null
            );

            // Mock GetUserAsync to return the mocked IdentityUser
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(mockUser.Object);

            // 2. Set up the InMemory DbContext
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TestDatabase") // Use InMemory Database for testing
                .Options;

            _context = new ApplicationDbContext(options);

            // 3. Seed the in-memory database with sample data
            _context.Appointment.AddRange(
                new Appointment { Id = 1, UserId = "U1", UserName = "Hairsh Varma", DoctorId = 1, DoctorName = "Hariom Prasad", Date = new DateOnly(2024, 11, 14), Status = "Pending", Time = new TimeOnly(7, 30) },
                new Appointment { Id = 2, UserId = "U2", UserName = "Ramesh Sharma", DoctorId = 2, DoctorName = "Girish More", Date = new DateOnly(2024, 11, 15), Status = "Approved", Time = new TimeOnly(10, 00) }
            );
            _context.SaveChanges();

            _controller = new MyAppointmentsController(_context, _mockUserManager.Object);
        }

        [Fact]
        public async Task Index_ReturnsAViewResult_WithAListOfAppointments()
        {
            // Act
            var result = await _controller.UserAppointments();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result); // Check for ViewResult

            // Ensure model is of type IEnumerable<Appointment>
            var model = Assert.IsAssignableFrom<IEnumerable<Appointment>>(viewResult.ViewData.Model);

            Assert.Single(model); // Assert that only one appointment is returned
        }
    }
}
