using CureMe.Controllers;
using CureMe.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using Org.BouncyCastle.Ocsp;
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
            
            //_mockHomeController.TempData = new Mock<ITempDataDictionary>().Object;

            var tempData = new TempDataDictionary(new DefaultHttpContext(), new Mock<ITempDataProvider>().Object);

            // Set TempData for the controller (this simulates the actual TempData behavior)
            _mockHomeController.TempData = tempData;

        }

        [Fact]
        public async Task GetChatGptResponce_NonEmptyDiseaseInfoIsReturned_ReturnIndexViewWithDiseaseInfo()
        {
            // Arrange
            _mockConfiguration.Setup(c => c["chatgptapiKey"]).Returns("testapikey");

            // Mock the response for the GetChatCompletionResponseAsync method via HttpClient
            _mockHttpMessageHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK, // Mock a successful response
                    Content = new StringContent(@"
                    {
                        ""id"": ""chatcmpl-573fdf4b-eb34-4b8b-95a6-b3d5eb55189b"",
                        ""choices"": [
                            {
                                ""message"": {
                                    ""content"": ""{
                                      \""possibleDiseaseName\"": [\""Herniated Disc\"", \""Sciatica\""],
                                      \""symptoms\"": [\""Lower back pain\"", \""Numbness in legs\""],
                                      \""homeRemedies\"": [\""Stretching\"", \""Heat therapy\""],
                                      \""category\"": [\""Neurologist\""]
                                    }""
                                }
                            }
                        ]
                    }")
                });

            // Act
            var result = await _mockHomeController.GetChatGptResponse("test issue back pain") as ViewResult;

            // Assert
            Assert.NotNull(result);  // Ensure the result is not null

            Assert.Equal(true, result.ViewData["IsResponceEmptyOrNull"]);

            var redirectResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("Index", redirectResult.ViewName);

            Assert.IsType<DiseaseInfo>(result.Model);
        }

        [Fact]
        public async Task GetChatGptResponce_EmptyDiseaseIsReturnedByAi_ReturnsViewWithEmptyDiseaseInfo()
        {
            //Arrange
            _mockConfiguration.Setup(c => c["chatgptapiKey"]).Returns("testapikey");

            // Mock the response for the GetChatCompletionResponseAsync method via HttpClient
            _mockHttpMessageHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK, // Mock a successful response
                    Content = new StringContent(@"
                    {
                        ""id"": ""chatcmpl-573fdf4b-eb34-4b8b-95a6-b3d5eb55189b"",
                        ""choices"": [
                            {
                                ""message"": {
                                    ""content"": ""{
                                      \""possibleDiseaseName\"": [],
                                      \""symptoms\"": [],
                                      \""homeRemedies\"": [],
                                      \""category\"": []
                                    }""
                                }
                            }
                        ]
                    }")
                });

            //Act
            var result = await _mockHomeController.GetChatGptResponse("test back pain") as ViewResult;

            //Assert
            Assert.NotNull(result);

            Assert.True(_mockHomeController.TempData.ContainsKey("ErrorMessage"));

            Assert.Equal("Please type your Issue again", _mockHomeController.TempData["ErrorMessage"]);

            Assert.IsType<ViewResult>(result);
            
            Assert.Equal("Index", result.ViewName);

            Assert.IsType<DiseaseInfo>(result.Model);

        }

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

            _mockHomeController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext() { User = claimsPrincipal }
            };

            // Act
            var result = await _mockHomeController.Index();
            var resultView = result as ViewResult;

            // Assert
            Assert.NotNull(result);  // Ensure the result is not null
            
            Assert.IsType<ViewResult>(result);  // Ensure the result is a ViewResult

            var redirectResult = Assert.IsType<ViewResult>(result);

            Assert.Equal("Index", redirectResult.ViewName);

            Assert.IsType<DiseaseInfo>(resultView.Model);

        }

        [Fact]
        public async Task Index_UserIsAuthenticated_RedirectsToCorrectDashboard()
        {
            // Arrange

            // Create a mock user and ClaimsPrincipal (representing an authenticated user)
            var user = new IdentityUser { UserName = "testuser" };
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.Name, "testuser"),
                new Claim(ClaimTypes.NameIdentifier, "1")
            ], "mocked"));

            // Mock the GetUserAsync and GetRolesAsync methods
            _mockUserManager.Setup(x => x.GetUserAsync(claimsPrincipal)).ReturnsAsync(user);
            _mockUserManager.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });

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

        [Fact]
        public async Task Index_UserIsNotAuthenticated_RedirectsToLoginPage()
        {
            // Arrange
            var mockUserStore = new Mock<IUserStore<IdentityUser>>();

            // Mocking the UserManager<IdentityUser> dependency
            var mockUserManager = new Mock<UserManager<IdentityUser>>(
                mockUserStore.Object,
                null, // You can pass null for other parameters if they are not needed
                null,
                null,
                null,
                null,
                null,
                null,
                null
            ); // Mock dependencies as needed
            var mockLogger = new Mock<ILogger<HomeController>>();
            var mockConfig = _mockConfiguration;
            var mockHttpClient = new Mock<HttpClient>();

            // Simulate an unauthenticated user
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

        [Fact]
        public async Task GetChatGptResponce_ProperDiseaseInfoIsReturned_ReturnViewWithDiseaseInfo()
        {
            //Arrange
            //Act
            //Assert
        }

        [Fact]
        public async Task GetChatCompletionResponseAsync_SuccessfulApiCall_ReturnsDiseaseInfo()
        {
            // Arrange
            _mockConfiguration.Setup(c => c["chatgptapiKey"]).Returns("testapikey");

            // Mock the successful response with all fields (including id, object, created, model, etc.)
            _mockHttpMessageHandler
                .Protected()  // Protected method, so we need to use .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(), // Use ItExpr.IsAny for HttpRequestMessage
                    ItExpr.IsAny<CancellationToken>() // Use ItExpr.IsAny for CancellationToken
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK, // 200 OK for a successful response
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

            // Act
            var result = await _mockHomeController.GetChatCompletionResponseAsync("test prompt");

            // Assert
            Assert.IsType<DiseaseInfo>(result);  // Ensure the result is of type DiseaseInfo
            Assert.NotEmpty(result.PossibleDiseaseName);  // Ensure the result contains possible disease names
            Assert.Equal("Herniated Disc", result.PossibleDiseaseName.First());  // Verify the disease name
        }

        [Fact]
        public async Task GetChatCompletionResponseAsync_ApiError_ReturnsEmptyDiseaseInfo()
        {
            // Arrange

            _mockConfiguration.Setup(c => c["chatgptapiKey"]).Returns("testapikey");

            // Mock the error response for an invalid API key with the error structure
            _mockHttpMessageHandler
                .Protected()  // Protected method, so we need to use .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(), // Use ItExpr.IsAny for HttpRequestMessage
                    ItExpr.IsAny<CancellationToken>() // Use ItExpr.IsAny for CancellationToken
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.Unauthorized, // 401 Unauthorized for invalid API key
                    Content = new StringContent(@"
                    {
                        ""error"": {
                            ""message"": ""Invalid API Key"",
                            ""type"": ""invalid_request_error"",
                            ""code"": ""invalid_api_key""
                        }
                    }")
                });

            // Act
            var result = await _mockHomeController.GetChatCompletionResponseAsync("test prompt");

            // Assert
            Assert.IsType<DiseaseInfo>(result);  // Ensure the result is of type DiseaseInfo
            Assert.Empty(result.PossibleDiseaseName);  // Assuming the result is empty due to API failure
        }

    }
}