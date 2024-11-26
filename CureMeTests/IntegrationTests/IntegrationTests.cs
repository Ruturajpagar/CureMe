using CureMe.Controllers;
using CureMe.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using System.Net;
using System.Security.Claims;

namespace CureMeTests.HomeControllerTests
{
    public class HomeControllerTests
    {
        [Fact]
        public async Task Index_UserIsAuthenticated_RedirectsToCorrectDashboard()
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
            );
            var mockLogger = new Mock<ILogger<HomeController>>();
            var mockConfig = new Mock<IConfiguration>();
            mockConfig.Setup(c => c["AppSettings:Key"]).Returns("SomeValue");
            var mockHttpClient = new Mock<HttpClient>();
            var controller = new HomeController(mockLogger.Object, mockConfig.Object, mockUserManager.Object, mockHttpClient.Object);

            var user = new IdentityUser { UserName = "testuser" };
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "testuser") }));
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext() { User = claimsPrincipal }
            };

            // Mock the GetUserAsync and GetRolesAsync methods
            mockUserManager.Setup(x => x.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(user);
            mockUserManager.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });

            // Act
            var result = await controller.Index();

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
            var mockConfig = new Mock<IConfiguration>();
            var mockHttpClient = new Mock<HttpClient>();
            var controller = new HomeController(mockLogger.Object, mockConfig.Object, mockUserManager.Object, mockHttpClient.Object);

            // Simulate an unauthenticated user
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act
            var result = await controller.Index();

            // Assert
            var redirectResult = Assert.IsType<RedirectResult>(result);
            Assert.Equal("~/Identity/Account/Login", redirectResult.Url);
        }

        [Fact]
        public async Task GetChatCompletionResponseAsync_SuccessfulApiCall_ReturnsDiseaseInfo()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<HomeController>>();
            var mockConfig = new Mock<IConfiguration>();
            mockConfig.Setup(c => c["chatgptapiKey"]).Returns("testapikey");


            var mockUserStore = new Mock<IUserStore<IdentityUser>>();

            // Mock UserManager<IdentityUser> dependency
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

            // Create a mock HttpMessageHandler
            var mockHttpMessageHandler = new Mock<HttpMessageHandler>();

            // Mock the successful response with all fields (including id, object, created, model, etc.)
            mockHttpMessageHandler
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

            // Create an HttpClient using the mock HttpMessageHandler
            var mockHttpClient = new HttpClient(mockHttpMessageHandler.Object);

            // Instantiate the controller with the mocked dependencies
            var controller = new HomeController(mockLogger.Object, mockConfig.Object, mockUserManager.Object, mockHttpClient);

            // Act
            var result = await controller.GetChatCompletionResponseAsync("test prompt");

            // Assert
            Assert.IsType<DiseaseInfo>(result);  // Ensure the result is of type DiseaseInfo
            Assert.NotEmpty(result.PossibleDiseaseName);  // Ensure the result contains possible disease names
            Assert.Equal("Herniated Disc", result.PossibleDiseaseName.First());  // Verify the disease name
        }

        [Fact]
        public async Task GetChatCompletionResponseAsync_ApiError_ReturnsEmptyDiseaseInfo()
        {
            //// Mock the error response for an invalid API key with the error structure
            //mockHttpMessageHandler
            //    .Protected()  // Protected method, so we need to use .Protected()
            //    .Setup<Task<HttpResponseMessage>>(
            //        "SendAsync",
            //        ItExpr.IsAny<HttpRequestMessage>(), // Use ItExpr.IsAny for HttpRequestMessage
            //        ItExpr.IsAny<CancellationToken>() // Use ItExpr.IsAny for CancellationToken
            //    )
            //    .ReturnsAsync(new HttpResponseMessage
            //    {
            //        StatusCode = HttpStatusCode.Unauthorized, // 401 Unauthorized for invalid API key
            //        Content = new StringContent(@"
            //        {
            //            ""error"": {
            //                ""message"": ""Invalid API Key"",
            //                ""type"": ""invalid_request_error"",
            //                ""code"": ""invalid_api_key""
            //            }
            //        }")
            //    });
            // Arrange
            var mockLogger = new Mock<ILogger<HomeController>>();
            var mockConfig = new Mock<IConfiguration>();
            var mockUserStore = new Mock<IUserStore<IdentityUser>>();
            mockConfig.Setup(c => c["AppSettings:Key"]).Returns("SomeValue");
            // Mocking UserManager<IdentityUser> dependency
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

            // Mock HttpClient (instead of using Setup on controller)
            var mockHttpClient = new Mock<HttpClient>();
            mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>()))
                          .ThrowsAsync(new HttpRequestException("API call failed"));

            // Instantiate the controller with the mocked dependencies
            var controller = new HomeController(mockLogger.Object, mockConfig.Object, mockUserManager.Object, mockHttpClient.Object);

            // Act
            var result = await controller.GetChatCompletionResponseAsync("test prompt");

            // Assert
            Assert.IsType<DiseaseInfo>(result);  // Ensure the result is of type DiseaseInfo
            Assert.Empty(result.PossibleDiseaseName);  // Assuming the result is empty due to API failure
        }

    }
}