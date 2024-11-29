using Castle.Core.Logging;
using CureMe.Controllers;
using CureMe.Data;
using CureMe.Models;
using CureMe.Models.ViewModels;
using CureMe.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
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
        private readonly DoctorsDashboardController _mockController;
        private readonly ApplicationDbContext _testContext;
        private readonly Mock<UserManager<IdentityUser>> _mockUserManager;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly Mock<EmailSender> _mockEmailSender;
        private readonly Mock<ILogger<DoctorsDashboardController>> _mockLogger;

        public DoctorDashboardControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("TestDatabase") // Use InMemory Database for testing
            .Options;

            _testContext = new ApplicationDbContext(options);

            _mockUserManager = new Mock<UserManager<IdentityUser>>(
                new Mock<IUserStore<IdentityUser>>().Object,
                null,null,null,null,null,null,null,null
            );

            _mockConfiguration = new Mock<IConfiguration>();
            _mockConfiguration.Setup(c => c["emailPassword"]).Returns("fake-email-password");

            // Pass the mocked IConfiguration to EmailSender
            _mockEmailSender = new Mock<EmailSender>(_mockConfiguration.Object);

            //_mockEmailSender = new Mock<EmailSender>();
            
            _mockLogger = new Mock<ILogger<DoctorsDashboardController>>();

            _mockController = new DoctorsDashboardController(_testContext, _mockUserManager.Object, _mockEmailSender.Object, _mockLogger.Object);
        }

        [Theory]
        [MemberData(nameof(DoctorVerificationMeetingsSampleData))]
        public async Task SelectStaffWithLeastMeetings_ForDifferentInputs_ReturnProperStaffId(List<DoctorVerificationMeeting> meetings)
        {
            //Arrange
            //var mockSet = new Mock<DbSet<DoctorVerificationMeeting>>();

            //mockSet.As<IQueryable<DoctorVerificationMeeting>>().Setup(m => m.Provider).Returns(meetings.AsQueryable().Provider);
            //mockSet.As<IQueryable<DoctorVerificationMeeting>>().Setup(m => m.Expression).Returns(meetings.AsQueryable().Expression);
            //mockSet.As<IQueryable<DoctorVerificationMeeting>>().Setup(m => m.ElementType).Returns(meetings.AsQueryable().ElementType);
            //mockSet.As<IQueryable<DoctorVerificationMeeting>>().Setup(m => m.GetEnumerator()).Returns(meetings.AsQueryable().GetEnumerator());

            //_mockContext.Setup(x => x.DoctorVerificationMeetings).Returns(mockSet.Object);

            _testContext.DoctorVerificationMeetings.RemoveRange(_testContext.DoctorVerificationMeetings);
            _testContext.SaveChanges();

            _testContext.DoctorVerificationMeetings.AddRange(meetings);
            await _testContext.SaveChangesAsync();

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
                    ShortAddress = "Mumbai Naka Nashik",
                    Verified = false
                }
            };

            //Act
            (string staffId, bool noStaffAvailable) result = await _mockController.SelectStaffWithLeastMeetings(doctorAndMeetingDetails);

            //Assert
            Assert.False(result.noStaffAvailable);
            Assert.NotNull(result.staffId);
            Assert.NotEmpty(result.staffId);
        }
        
        [Theory]
        [MemberData(nameof(DoctorVerificationMeetingsFailingSampleData))]
        public async Task SelectStaffWithLeastMeetings_ForImproperMeetingsStructure_ReturnNoStaffAvailable(List<DoctorVerificationMeeting> meetings)
        {
            //Arrange
            //var mockSet = new Mock<DbSet<DoctorVerificationMeeting>>();

            //mockSet.As<IQueryable<DoctorVerificationMeeting>>().Setup(m => m.Provider).Returns(meetings.AsQueryable().Provider);
            //mockSet.As<IQueryable<DoctorVerificationMeeting>>().Setup(m => m.Expression).Returns(meetings.AsQueryable().Expression);
            //mockSet.As<IQueryable<DoctorVerificationMeeting>>().Setup(m => m.ElementType).Returns(meetings.AsQueryable().ElementType);
            //mockSet.As<IQueryable<DoctorVerificationMeeting>>().Setup(m => m.GetEnumerator()).Returns(meetings.AsQueryable().GetEnumerator());

            //_mockContext.Setup(x => x.DoctorVerificationMeetings).Returns(mockSet.Object);

            _testContext.DoctorVerificationMeetings.RemoveRange(_testContext.DoctorVerificationMeetings);
            _testContext.SaveChanges();

            _testContext.DoctorVerificationMeetings.AddRange(meetings);
            await _testContext.SaveChangesAsync();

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
                    ShortAddress = "Mumbai Naka Nashik",
                    Verified = false
                }
            };

            //Act
            (string staffId, bool noStaffAvailable) result = await _mockController.SelectStaffWithLeastMeetings(doctorAndMeetingDetails);

            //Assert
            Assert.True(result.noStaffAvailable);
        }

        public static IEnumerable<object[]> DoctorVerificationMeetingsFailingSampleData()
        {
            yield return new object[] {
                new List<DoctorVerificationMeeting>
                {
                    new DoctorVerificationMeeting { Id = 1, DoctorId = 0, StaffId = "1", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 2, DoctorId = 0, StaffId = "2", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 3, DoctorId = 0, StaffId = "3", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 4, DoctorId = 1, StaffId = "1", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 5, DoctorId = 2, StaffId = "2", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 6, DoctorId = 2, StaffId = "3", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)}
                }
            };

            yield return new object[] {
                new List<DoctorVerificationMeeting>
                {
                }
            };
        }

        public static IEnumerable<object []> DoctorVerificationMeetingsSampleData ()
        {
            yield return new object[] {
                new List<DoctorVerificationMeeting>
                {
                    new DoctorVerificationMeeting { Id = 1, DoctorId = 0, StaffId = "1", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 2, DoctorId = 0, StaffId = "2", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 3, DoctorId = 0, StaffId = "3", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 4, DoctorId = 1, StaffId = "1", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 5, DoctorId = 2, StaffId = "2", Date = new DateOnly(2024, 11, 29), Time = new TimeOnly(2, 30, 00)}
                }
            };
            
            yield return new object[] {
                new List<DoctorVerificationMeeting>
                {
                    new DoctorVerificationMeeting { Id = 1, DoctorId = 0, StaffId = "1", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 2, DoctorId = 0, StaffId = "2", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 3, DoctorId = 0, StaffId = "3", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 4, DoctorId = 1, StaffId = "1", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 5, DoctorId = 2, StaffId = "1", Date = new DateOnly(2024, 11, 29), Time = new TimeOnly(2, 30, 00)}
                }
            };
            
            yield return new object[] {
                new List<DoctorVerificationMeeting>
                {
                    new DoctorVerificationMeeting { Id = 1, DoctorId = 0, StaffId = "1", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 2, DoctorId = 0, StaffId = "2", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 3, DoctorId = 0, StaffId = "3", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 4, DoctorId = 1, StaffId = "2", Date = new DateOnly(2024, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 5, DoctorId = 2, StaffId = "2", Date = new DateOnly(2024, 11, 29), Time = new TimeOnly(2, 30, 00)}
                }
            };
            
            yield return new object[] {
                new List<DoctorVerificationMeeting>
                {
                    new DoctorVerificationMeeting { Id = 1, DoctorId = 0, StaffId = "1", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 2, DoctorId = 0, StaffId = "2", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 3, DoctorId = 0, StaffId = "3", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 4, DoctorId = 1, StaffId = "3", Date = new DateOnly(2024, 11, 30), Time = new TimeOnly(2, 30, 00)},
                    new DoctorVerificationMeeting { Id = 5, DoctorId = 2, StaffId = "3", Date = new DateOnly(2024, 11, 29), Time = new TimeOnly(2, 30, 00)}
                }
            };

            yield return new object[] {
                new List<DoctorVerificationMeeting>
                {
                    new DoctorVerificationMeeting { Id = 1, DoctorId = 0, StaffId = "1", Date = new DateOnly(2001, 11, 28), Time = new TimeOnly(2, 30, 00)}
                }
            };
        } 
    }
}
