using Azure;
using CureMe.Areas.Identity.Pages.Account;
using CureMe.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System.Collections.Generic;
using System.Security.Policy;
using System.Threading.Tasks;
using Xunit;

namespace CureMeTests.IdentityTests
{
    public class RegisterTests
    {
        private readonly Mock<RegisterModel> _registerModel;
        private readonly Mock<IUserStore<IdentityUser>> _mockUserStore;
        private readonly Mock<IOptions<IdentityOptions>> _mockIdentityOptions;
        private readonly Mock<ILogger<RegisterModel>> _mockLogger;
        private readonly Mock<SignInManager<IdentityUser>> _mockSignInManager;
        private readonly Mock<IEmailSender> _mockEmailSender;
        private readonly Mock<IUrlHelper> _mockUrlHelper;
        private  Mock<UserManager<IdentityUser>> _mockUserManager;

        private readonly Mock<IPasswordHasher<IdentityUser>> _mockPasswordHasher;
        private readonly List<IUserValidator<IdentityUser>> _mockUserValidators;
        private readonly List<IPasswordValidator<IdentityUser>> _mockPasswordValidators;
        private readonly Mock<ILookupNormalizer> _mockLookupNormalizer;
        private readonly Mock<IdentityErrorDescriber> _mockErrorDescriber;
        private readonly Mock<IServiceProvider> _mockServiceProvider;

        private readonly Mock<IUserEmailStore<IdentityUser>> _mockUserEmailStore;

        public RegisterTests()
        {
            // Mock objects for IUserEmailStore and IUserStore
            _mockUserEmailStore = new Mock<IUserEmailStore<IdentityUser>>();
            _mockUserEmailStore.Setup(ues => ues.SetEmailAsync(It.IsAny<IdentityUser>(), It.IsAny<string>(), It.IsAny<System.Threading.CancellationToken>()))
                               .Returns(Task.CompletedTask);
            _mockUserEmailStore.Setup(ues => ues.GetEmailAsync(It.IsAny<IdentityUser>(), CancellationToken.None))
                               .ReturnsAsync("ruturaj@gmail.com");

            _mockUserStore = new Mock<IUserStore<IdentityUser>>();

            // Mock objects for other dependencies
            _mockIdentityOptions = new Mock<IOptions<IdentityOptions>>();
            var mockSignInLogger = new Mock<ILogger<SignInManager<IdentityUser>>>();
            _mockLogger = new Mock<ILogger<RegisterModel>>();

            // Mock objects for UserManager dependencies
            _mockPasswordHasher = new Mock<IPasswordHasher<IdentityUser>>();
            _mockUserValidators = new List<IUserValidator<IdentityUser>>();
            _mockPasswordValidators = new List<IPasswordValidator<IdentityUser>>();
            _mockLookupNormalizer = new Mock<ILookupNormalizer> ();
            _mockErrorDescriber = new Mock<IdentityErrorDescriber> ();
            _mockServiceProvider = new Mock<IServiceProvider> ();

            // Set up the UserManager mock using IUserStore and IUserEmailStore
            _mockUserManager = new Mock<UserManager<IdentityUser>>(
                _mockUserStore.Object,
                _mockIdentityOptions.Object,
                _mockPasswordHasher.Object,
                _mockUserValidators,
                _mockPasswordValidators,
                _mockLookupNormalizer.Object,
                _mockErrorDescriber.Object,
                _mockServiceProvider.Object,
                null
            );

            _mockSignInManager = new Mock<SignInManager<IdentityUser>>(
                _mockUserManager.Object,
                Mock.Of<IHttpContextAccessor>(),
                Mock.Of<IUserClaimsPrincipalFactory<IdentityUser>>(),
                _mockIdentityOptions.Object,
                mockSignInLogger.Object,
                null,
                null
            );

            _mockEmailSender = new Mock<IEmailSender>();
            _mockUrlHelper = new Mock<IUrlHelper>();
            _mockUrlHelper.Setup(s => s.Content(It.IsAny<string>())).Returns((string url) => url);

            // Set up RegisterModel with the mocks
            _registerModel = new Mock<RegisterModel>(
                _mockUserManager.Object,
                _mockUserStore.Object,
                _mockSignInManager.Object,
                _mockLogger.Object,
                _mockEmailSender.Object
            );

            _registerModel
            .Setup(x => x.GetEmailStore())  // This is the method you want to mock
            .Returns(_mockUserEmailStore.Object);

            _registerModel.Object.Url = _mockUrlHelper.Object;

            _registerModel.Setup(u => u.NotTesting()).Returns(false);
            
            _mockUserManager.Object.Options.SignIn.RequireConfirmedAccount = true;
        }

        [Fact]
        public async Task OnPostAsync_WithProperInputs_UserRegistersSuccessfully()
        {
            // Arrange
            var inputEmail = "ruturaj@gmail.com"; 
            var inputPassword = "TestPassword123#";
            var inputIsDoctor = false;

            _registerModel.Object.Input = new RegisterModel.InputModel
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
            //_mockUrlHelper.Setup(uh => uh.Page(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>(), It.IsAny<string>()))
            //              .Returns("dummy-callback-url");

            

            // Set up email confirmation token generation
            _mockUserManager.Setup(um => um.GenerateEmailConfirmationTokenAsync(It.IsAny<IdentityUser>()))
                            .ReturnsAsync("dummy-token");

            // Act
            var result = _registerModel.Object.OnPostAsync();

            // Assert

            Assert.NotNull(result);

            // Check email sending
            _mockEmailSender.Verify(es => es.SendEmailAsync(inputEmail, "Confirm your email", It.IsAny<string>()), Times.Once);

        }
    }
}
