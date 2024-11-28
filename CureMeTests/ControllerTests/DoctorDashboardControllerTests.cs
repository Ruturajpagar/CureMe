using Castle.Core.Logging;
using CureMe.Controllers;
using CureMe.Data;
using CureMe.Models;
using CureMe.Models.ViewModels;
using CureMe.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CureMeTests.ControllerTests
{
    public class DoctorDashboardControllerTests
    {
        private readonly Mock<DoctorsDashboardController> _mockController;
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly Mock<UserManager<IdentityUser>> _mockUserManager;
        private readonly Mock<EmailSender> _mockEmailSender;
        private readonly Mock<ILogger> _mockLogger;

        public DoctorDashboardControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("TestDatabase") // Use InMemory Database for testing
            .Options;

            _mockContext = new Mock<ApplicationDbContext>(options);

            _mockUserManager = new Mock<UserManager<IdentityUser>>(
                new Mock<IUserStore<IdentityUser>>().Object,
                null,null,null,null,null,null,null,null
            );

            _mockEmailSender = new Mock<EmailSender>();
            
            _mockLogger = new Mock<ILogger>();

            _mockController = new Mock<DoctorsDashboardController>(_mockContext, _mockUserManager, _mockEmailSender, _mockLogger);
        }

        [Theory]
        [MemberData(nameof(DoctorVerificationMeetingsSampleData))]
        public async Task SelectStaffWithLeastMeetings_ForDifferentInputs_ReturnProperStaffId(List<DoctorVerificationMeeting> meetings)
        { 
            //Arrange
            var mockSet = new Mock<DbSet<DoctorVerificationMeeting>>();

            mockSet.As<IQueryable<DoctorVerificationMeeting>>().Setup(m => m.Provider).Returns(meetings.AsQueryable().Provider);
            mockSet.As<IQueryable<DoctorVerificationMeeting>>().Setup(m => m.Expression).Returns(meetings.AsQueryable().Expression);
            mockSet.As<IQueryable<DoctorVerificationMeeting>>().Setup(m => m.ElementType).Returns(meetings.AsQueryable().ElementType);
            mockSet.As<IQueryable<DoctorVerificationMeeting>>().Setup(m => m.GetEnumerator()).Returns(meetings.AsQueryable().GetEnumerator());

            _mockContext.Setup(x => x.DoctorVerificationMeetings).Returns(mockSet.Object);

            var doctorAndMeetingDetails = new DoctorDetailsAndMeetingDetails
            {
                DoctorVerificationMeeting = new DoctorVerificationMeeting
                {
                    Date = new DateOnly(2024, 11, 28),
                    DoctorId = 0,
                    Id = 0,
                    StaffId =  null,
                    Time = new TimeOnly(2, 30, 00)
                },
                DoctorsDetails = new DoctorsDetails
                {
                    Category = "Dermatologist",
                    Distance = 0,
                    Email = null,
                    GeoLocation = "20.016984189743823,73.83117198944093",
                    Id = 0,
                    Name = "Harry Prasad",
                    Qualification = "MBBS",
                    ShortAddress = "Mumbai Naka Nahshik",
                    Verified = false
                }
            };


            //Act
            //Assert
        }

        public static IEnumerable<object []> DoctorVerificationMeetingsSampleData ()
        {
            yield return new object[] {
                new List<DoctorVerificationMeeting>
                {
                    new DoctorVerificationMeeting { Id = 1, DoctorId = 0, StaffId = "1", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 2, DoctorId = 0, StaffId = "2", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 3, DoctorId = 0, StaffId = "3", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 4, DoctorId = 1, StaffId = "1", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 5, DoctorId = 2, StaffId = "2", Date = new DateOnly(2024, 11, 29), Time = new TimeOnly(2, 30, 00)}
                }
            };
            
            yield return new object[] {
                new List<DoctorVerificationMeeting>
                {
                    new DoctorVerificationMeeting { Id = 1, DoctorId = 0, StaffId = "1", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 2, DoctorId = 0, StaffId = "2", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 3, DoctorId = 0, StaffId = "3", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 4, DoctorId = 1, StaffId = "1", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 5, DoctorId = 2, StaffId = "2", Date = new DateOnly(2024, 11, 29), Time = new TimeOnly(2, 30, 00)}
                }
            };
            
            yield return new object[] {
                new List<DoctorVerificationMeeting>
                {
                    new DoctorVerificationMeeting { Id = 1, DoctorId = 0, StaffId = "1", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 2, DoctorId = 0, StaffId = "2", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 3, DoctorId = 0, StaffId = "3", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 4, DoctorId = 1, StaffId = "1", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 5, DoctorId = 2, StaffId = "2", Date = new DateOnly(2024, 11, 29), Time = new TimeOnly(2, 30, 00)}
                }
            };
            
            yield return new object[] {
                new List<DoctorVerificationMeeting>
                {
                    new DoctorVerificationMeeting { Id = 1, DoctorId = 0, StaffId = "1", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 2, DoctorId = 0, StaffId = "2", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 3, DoctorId = 0, StaffId = "3", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 4, DoctorId = 1, StaffId = "1", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 5, DoctorId = 2, StaffId = "2", Date = new DateOnly(2024, 11, 29), Time = new TimeOnly(2, 30, 00)}
                }
            };
        } 
    }
}
