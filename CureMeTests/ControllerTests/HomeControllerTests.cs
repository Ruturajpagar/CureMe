using CureMe.Controllers;
using CureMe.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using System.Net;
using System.Security.Claims;

namespace CureMeTests.ControllerTests
{
    public class HomeControllerTests
    {
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly Mock<ILogger<HomeController>> _mockLogger;
        private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
        private readonly Mock<UserManager<IdentityUser>> _mockUserManager;
        private readonly HttpClient _httpClient;
        private readonly ClaimsPrincipal _mockCurrentUserClaim;
        private readonly HomeController _mockHomeController;

        public HomeControllerTests ()
        {
            _mockConfiguration = new Mock<IConfiguration>();

            _mockLogger = new Mock<ILogger<HomeController>>();

            _mockHttpMessageHandler = new Mock<HttpMessageHandler>();

            _mockUserManager = new Mock<UserManager<IdentityUser>>(
                new Mock<IUserStore<IdentityUser>>().Object,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null
            );

            _httpClient = new HttpClient(_mockHttpMessageHandler.Object);

            _mockHomeController = new HomeController(_mockLogger.Object, _mockConfiguration.Object, _mockUserManager.Object, _httpClient);
        }

        // check when current user does not have any administrative role he will stay on home dashboard
        // and will not get redirected to admin or staff dashboard
        [Fact]
        public async Task Index_UserNotFromAnyAdministrativeRole_StayOnHomePageWithEmptyDiseaseInfo()
        {
            // Arrange
            var user = new IdentityUser { UserName = "testuser" , Id = "T1"};

            var claimsPrincipal = new ClaimsPrincipal(
                new ClaimsIdentity(
                    [
                        new Claim(ClaimTypes.Name, "testuser"),
                        new Claim(ClaimTypes.NameIdentifier, "1")
                    ],
                    "mocked"
                )
            );

            _mockUserManager.Setup(x => x.GetUserAsync(claimsPrincipal)).ReturnsAsync(user);
            _mockUserManager.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(["Patient"]);

            var controller = new HomeController(_mockLogger.Object, _mockConfiguration.Object, _mockUserManager.Object, _httpClient);

            _mockHomeController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext() { User = claimsPrincipal }
            };

            // Act
            var result = await _mockHomeController.Index();
            var resultView = result as ViewResult;

            // Assert
            Assert.NotNull(result);
            
            Assert.IsType<ViewResult>(result);

            var redirectResult = Assert.IsType<ViewResult>(result);

            Assert.Equal("Index", redirectResult.ViewName);

            Assert.IsType<DiseaseInfo>(resultView.Model);

        }

        // after login if user has admin role he will get redirected to admin dashboard
        [Fact]
        public async Task Index_UserIsAuthenticated_RedirectsToCorrectDashboard()
        {
            // Arrange

            var user = new IdentityUser { UserName = "testuser" };
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.Name, "testuser"),
                new Claim(ClaimTypes.NameIdentifier, "1")
            ], "mocked"));

            _mockUserManager.Setup(x => x.GetUserAsync(claimsPrincipal)).ReturnsAsync(user);
            _mockUserManager.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });

            var controller = new HomeController(_mockLogger.Object, _mockConfiguration.Object, _mockUserManager.Object, _httpClient);

            _mockHomeController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext() { User = claimsPrincipal }
            };

            // Act
            var result = await _mockHomeController.Index();

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("AdminDashboard", redirectResult.ActionName);
        }

        // when user is not authenticated he will get redirect back to login page
        [Fact]
        public async Task Index_UserIsNotAuthenticated_RedirectsToLoginPage()
        {
            // Arrange
            var mockUserStore = new Mock<IUserStore<IdentityUser>>();

            var mockUserManager = new Mock<UserManager<IdentityUser>>(
                mockUserStore.Object,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null
            );
            var mockLogger = new Mock<ILogger<HomeController>>();
            var mockConfig = _mockConfiguration;
            var mockHttpClient = new Mock<HttpClient>();
            var controller = new HomeController(mockLogger.Object, mockConfig.Object, mockUserManager.Object, mockHttpClient.Object);

            _mockHomeController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act
            var result = await _mockHomeController.Index();

            // Assert
            var redirectResult = Assert.IsType<RedirectResult>(result);
            Assert.Equal("~/Identity/Account/Login", redirectResult.Url);
        }

        // when proper disease info is returned by the ai , proper disease info should be returned to the view
        [Fact]
        public async Task GetChatCompletionResponseAsync_SuccessfulApiCall_ReturnsDiseaseInfo()
        {
            // Arrange
            _mockConfiguration.Setup(c => c["chatgptapiKey"]).Returns("testapikey");

            _mockHttpMessageHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(@"
                    {
                        ""id"": ""chatcmpl-573fdf4b-eb34-4b8b-95a6-b3d5eb55189b"",
                        ""object"": ""chat.completion"",
                        ""created"": 1732541078,
                        ""model"": ""llama3-8b-8192"",
                        ""choices"": [
                            {
                                ""index"": 0,
                                ""message"": {
                                    ""role"": ""assistant"",
                                    ""content"": ""{\n  \""possibleDiseaseName\"": [\""Herniated Disc\"", \""Degenerative Disc Disease\"", \""Spinal Stenosis\"", \""Scoliosis\"", \""Spondylolisthesis\"", \""Lumbago\"", \""Sciatica\""],\n  \""symptoms\"": [\""Lower back pain\"", \""Muscle stiffness\"", \""Pain radiating to the leg\"", \""Numbness or tingling in the leg\"", \""Weakness in the leg\"", \""Feeling of fatigue\""],\n  \""homeRemedies\"": [\""Warm or cold compresses for back pain\"", \""Stretching exercises\"", \""Good posture\"", \""Proper lifting techniques\"", \""Taking regular breaks to rest\"", \""Heat or cold therapy\"", \""Ergonomic adjustments at work\""],\n  \""category\"": [\""General Practitioner\"", \""Neurologist\"", \""Rheumatologist\"", \""Dermatologist\""]}""
                                },
                                ""logprobs"": null,
                                ""finish_reason"": ""stop""
                            }
                        ],
                        ""usage"": {
                            ""queue_time"": 0.0011115730000000011,
                            ""prompt_tokens"": 114,
                            ""prompt_time"": 0.014199927,
                            ""completion_tokens"": 179,
                            ""completion_time"": 0.149166667,
                            ""total_tokens"": 293,
                            ""total_time"": 0.163366594
                        },
                        ""system_fingerprint"": ""fp_a97cfe35ae"",
                        ""x_groq"": {
                            ""id"": ""req_01jdhqxqa6f938j394xzx1haa3""
                        }
                    }")
                });


            var controller = new HomeController(_mockLogger.Object, _mockConfiguration.Object, _mockUserManager.Object, _httpClient);

            // Act
            var result = await _mockHomeController.GetChatCompletionResponseAsync("test prompt");

            // Assert
            Assert.IsType<DiseaseInfo>(result);
            Assert.NotEmpty(result.PossibleDiseaseName);
            Assert.Equal("Herniated Disc", result.PossibleDiseaseName.First());
        }

        // when unstructure disease info or ai call failure
        // will the method handle its error and return empty disease info
        [Fact]
        public async Task GetChatCompletionResponseAsync_ApiError_ReturnsEmptyDiseaseInfo()
        {
            // Arrange

            _mockConfiguration.Setup(c => c["chatgptapiKey"]).Returns("testapikey");

            _mockHttpMessageHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.Unauthorized,
                    Content = new StringContent(@"
                    {
                        ""error"": {
                            ""message"": ""Invalid API Key"",
                            ""type"": ""invalid_request_error"",
                            ""code"": ""invalid_api_key""
                        }
                    }")
                });

            _mockHomeController.TempData = new Mock<ITempDataDictionary>().Object;

            // Act
            var result = await _mockHomeController.GetChatCompletionResponseAsync("test prompt");

            // Assert
            Assert.IsType<DiseaseInfo>(result);
            Assert.Empty(result.PossibleDiseaseName);
        }

    }
}