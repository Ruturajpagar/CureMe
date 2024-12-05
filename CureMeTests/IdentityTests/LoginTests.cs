using CureMe.Areas.Identity.Pages.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CureMeTests.IdentityTests
{
    public class LoginTests
    {
        private readonly Mock<SignInManager<IdentityUser>> _mockSignInManager;
        private readonly Mock<UserManager<IdentityUser>> _mockUserManager;
        private readonly Mock<ILogger<LoginModel>> _mockLogger;
        private readonly LoginModel _loginModel;
        private readonly Mock<IUrlHelper> _mockUrlHelper;

        public LoginTests()
        {
            // Mocking dependencies for SignInManager
            var mockUserStore = new Mock<IUserStore<IdentityUser>>();
            var mockUserClaimsPrincipalFactory = new Mock<IUserClaimsPrincipalFactory<IdentityUser>>();
            var mockOptions = new Mock<IOptions<IdentityOptions>>();
            var mockAuthenticationSchemeProvider = new Mock<IAuthenticationSchemeProvider>();
            var mockLoggerSignInManager = new Mock<ILogger<SignInManager<IdentityUser>>>();

            // Mocking UserManager
            _mockUserManager = new Mock<UserManager<IdentityUser>>(
                mockUserStore.Object,
                null, null, null, null, null, null, null, null
            );

            _mockSignInManager = new Mock<SignInManager<IdentityUser>>(
                _mockUserManager.Object,
                /* IHttpContextAccessor contextAccessor */Mock.Of<IHttpContextAccessor>(),
                /* IUserClaimsPrincipalFactory<TUser> claimsFactory */Mock.Of<IUserClaimsPrincipalFactory<IdentityUser>>(),
                /* IOptions<IdentityOptions> optionsAccessor */null,
                /* ILogger<SignInManager<TUser>> logger */null,
                /* IAuthenticationSchemeProvider schemes */null,
                /* IUserConfirmation<TUser> confirmation */null);


            // Mock the logger
            _mockLogger = new Mock<ILogger<LoginModel>>();

            // Mocking IUrlHelper to avoid NullReferenceException
            _mockUrlHelper = new Mock<IUrlHelper>();
            _mockUrlHelper.Setup(x => x.Content(It.IsAny<string>())).Returns((string url) => url);

            _loginModel = new LoginModel(_mockSignInManager.Object, _mockLogger.Object, _mockUserManager.Object)
            {
                Url = _mockUrlHelper.Object
            };
        }

        [Fact]
        public async Task OnPostAsync_ShouldRedirectToDashboard_WhenLoginIsSuccessful()
        {
            // Arrange
            var inputModel = new LoginModel.InputModel
            {
                Email = "validuser@example.com",
                Password = "ValidPassword123",
                RememberMe = false
            };
            _loginModel.Input = inputModel;

            var user = new IdentityUser { UserName = inputModel.Email, Email = inputModel.Email };
            _mockUserManager.Setup(x => x.FindByEmailAsync(inputModel.Email)).ReturnsAsync(user);
            _mockSignInManager.Setup(x => x.PasswordSignInAsync(inputModel.Email, inputModel.Password, inputModel.RememberMe, false))
                              .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
            _mockUserManager.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });

            // Act
            var result = await _loginModel.OnPostAsync();

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("AdminDashboard", redirectResult.ActionName);
            Assert.Equal("Admin", redirectResult.ControllerName);
        }

        [Fact]
        public async Task OnPostAsync_ShouldRedirectToHome_WhenNoRolesAssigned()
        {
            // Arrange
            var inputModel = new LoginModel.InputModel
            {
                Email = "userwithoutrole@example.com",
                Password = "ValidPassword123",
                RememberMe = false
            };
            _loginModel.Input = inputModel;

            var user = new IdentityUser { UserName = inputModel.Email, Email = inputModel.Email };
            _mockUserManager.Setup(x => x.FindByEmailAsync(inputModel.Email)).ReturnsAsync(user);
            _mockSignInManager.Setup(x => x.PasswordSignInAsync(inputModel.Email, inputModel.Password, inputModel.RememberMe, false))
                              .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
            _mockUserManager.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string>());

            // Act
            var result = await _loginModel.OnPostAsync();

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            Assert.Equal("Home", redirectResult.ControllerName);
        }

        [Fact]
        public async Task OnPostAsync_ShouldShowErrorMessage_WhenLoginFails()
        {
            // Arrange
            var inputModel = new LoginModel.InputModel
            {
                Email = "invaliduser@example.com",
                Password = "WrongPassword",
                RememberMe = false
            };
            _loginModel.Input = inputModel;

            // Simulate failed login attempt
            _mockSignInManager.Setup(x => x.PasswordSignInAsync(inputModel.Email, inputModel.Password, inputModel.RememberMe, false))
                              .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Failed);

            // Act
            var result = await _loginModel.OnPostAsync();

            // Assert
            var pageResult = Assert.IsType<PageResult>(result);
            Assert.True(_loginModel.ModelState.ContainsKey(""));
            Assert.Equal("Invalid login attempt.", _loginModel.ModelState[string.Empty].Errors.First().ErrorMessage);
        }

        [Fact]
        public async Task OnPostAsync_ShouldRedirectTo2fa_WhenRequiresTwoFactor()
        {
            // Arrange
            var inputModel = new LoginModel.InputModel
            {
                Email = "validuser@example.com",
                Password = "ValidPassword123",
                RememberMe = false
            };
            _loginModel.Input = inputModel;

            var user = new IdentityUser { UserName = inputModel.Email, Email = inputModel.Email };
            _mockUserManager.Setup(x => x.FindByEmailAsync(inputModel.Email)).ReturnsAsync(user);

            // Mock Two-Factor requirement
            var signInResult = Microsoft.AspNetCore.Identity.SignInResult.TwoFactorRequired;
            _mockSignInManager.Setup(x => x.PasswordSignInAsync(inputModel.Email, inputModel.Password, inputModel.RememberMe, false))
                              .ReturnsAsync(signInResult);

            // Act
            var result = await _loginModel.OnPostAsync();

            // Assert
            var redirectResult = Assert.IsType<RedirectToPageResult>(result);
            Assert.Equal("./LoginWith2fa", redirectResult.PageName);
        }

    }
}
