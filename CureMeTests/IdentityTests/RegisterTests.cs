using CureMe.Areas.Identity.Pages.Account;
using CureMe.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace CureMeTests.IdentityTests
{
    public class RegisterTests
    {
        private readonly RegisterModel _registerModel;
        private readonly Mock<IUserStore<IdentityUser>> _mockUserStore;
        private readonly Mock<IOptions<IdentityOptions>> _mockIdentityOptions;
        private readonly Mock<ILogger<RegisterModel>> _mockLogger;
        private readonly Mock<SignInManager<IdentityUser>> _mockSignInManager;
        private readonly Mock<IEmailSender> _mockEmailSender;
        private readonly Mock<IUrlHelper> _mockUrlHelper;
        private readonly Mock<UserManager<IdentityUser>> _mockUserManager;

        public RegisterTests()
        {
            _mockUserStore = new Mock<IUserStore<IdentityUser>>(); // Mock IUserStore<IdentityUser>
            var mockUserEmailStore = new Mock<IUserEmailStore<IdentityUser>>(); // Mock IUserEmailStore<IdentityUser>
            _mockIdentityOptions = new Mock<IOptions<IdentityOptions>>();
            _mockLogger = new Mock<ILogger<RegisterModel>>();

            // Create necessary mock dependencies for UserManager
            var mockPasswordHasher = new Mock<IPasswordHasher<IdentityUser>>();
            var mockUserValidators = new List<IUserValidator<IdentityUser>>();
            var mockPasswordValidators = new List<IPasswordValidator<IdentityUser>>();
            var mockLookupNormalizer = new Mock<ILookupNormalizer>();
            var mockErrorDescriber = new Mock<IdentityErrorDescriber>();
            var mockServiceProvider = new Mock<IServiceProvider>();

            // Set up the UserManager mock using IUserStore and IUserEmailStore
            _mockUserManager = new Mock<UserManager<IdentityUser>>(
                _mockUserStore.Object,
                _mockIdentityOptions.Object,
                mockPasswordHasher.Object,
                mockUserValidators,
                mockPasswordValidators,
                mockLookupNormalizer.Object,
                mockErrorDescriber.Object,
                mockServiceProvider.Object,
                _mockLogger.Object
            );

            // Set up the email store methods for IUserEmailStore mock
            mockUserEmailStore.Setup(ues => ues.SetEmailAsync(It.IsAny<IdentityUser>(), It.IsAny<string>(), It.IsAny<System.Threading.CancellationToken>()))
                .Returns(Task.CompletedTask);
            mockUserEmailStore.Setup(ues => ues.GetEmailAsync(It.IsAny<IdentityUser>(), CancellationToken.None))
                .ReturnsAsync("ruturaj@gmail.com");

            // Ensure that UserManager is using the IUserEmailStore mock by setting the Store method explicitly
            _mockUserStore.Setup(us => us as IUserEmailStore<IdentityUser>).Returns(mockUserEmailStore.Object);

            _mockSignInManager = new Mock<SignInManager<IdentityUser>>(
                _mockUserManager.Object,
                Mock.Of<IHttpContextAccessor>(),
                Mock.Of<IUserClaimsPrincipalFactory<IdentityUser>>(),
                _mockIdentityOptions.Object,
                _mockLogger.Object,
                null,
                null
            );

            _mockEmailSender = new Mock<IEmailSender>();
            _mockUrlHelper = new Mock<IUrlHelper>();
            _mockUrlHelper.Setup(s => s.Content(It.IsAny<string>())).Returns((string url) => url);

            // Set up RegisterModel with the mocks
            _registerModel = new RegisterModel(
                _mockUserManager.Object,
                _mockUserStore.Object,
                _mockSignInManager.Object,
                _mockLogger.Object,
                _mockEmailSender.Object
            )
            {
                Url = _mockUrlHelper.Object
            };
        }

        [Fact]
        public async Task OnPostAsync_WithProperInputs_UserRegistersSuccessfully()
        {
            // Arrange
            var inputEmail = "ruturaj@gmail.com"; 
            var inputPassword = "TestPassword123!";
            var inputIsDoctor = false;

            _registerModel.Input = new RegisterModel.InputModel
            {
                Email = inputEmail,
                Password = inputPassword,
                IsDoctor = inputIsDoctor
            };

            var user = new ApplicationUser { UserName = inputEmail, Email = inputEmail, IsDoctor = inputIsDoctor };
            var userCreationResult = IdentityResult.Success;

            // Set up the CreateAsync method to return success
            _mockUserManager.Setup(um => um.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                            .ReturnsAsync(userCreationResult);

            // Set up email confirmation token generation
            _mockUserManager.Setup(um => um.GenerateEmailConfirmationTokenAsync(It.IsAny<ApplicationUser>()))
                            .ReturnsAsync("dummy-token");

            // Set up getting user ID
            _mockUserManager.Setup(um => um.GetUserIdAsync(It.IsAny<ApplicationUser>()))
                            .ReturnsAsync("user-id");

            // Set up adding to role (Patient or Doctor)
            _mockUserManager.Setup(um => um.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                            .ReturnsAsync(IdentityResult.Success);

            // Set up email sending
            _mockEmailSender.Setup(es => es.SendEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                            .Returns(Task.CompletedTask);

            // Set up sign-in
            _mockSignInManager.Setup(sm => sm.SignInAsync(It.IsAny<ApplicationUser>(), false, null))
                              .Returns(Task.CompletedTask);

            // Set up URL generation for confirmation
            _mockUrlHelper.Setup(uh => uh.Page(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                          .Returns("dummy-callback-url");

            // Act
            var result = await _registerModel.OnPostAsync();

            // Assert
            var redirectResult = Assert.IsType<RedirectToPageResult>(result);
            Assert.Equal("RegisterConfirmation", redirectResult.PageName);

            // Check email sending
            _mockEmailSender.Verify(es => es.SendEmailAsync(inputEmail, "Confirm your email", It.IsAny<string>()), Times.Once);

            // Check user role assignment (Patient, since IsDoctor is false)
            _mockUserManager.Verify(um => um.AddToRoleAsync(It.Is<ApplicationUser>(u => u.UserName == inputEmail), "Patient"), Times.Once);
        }
    }
}
