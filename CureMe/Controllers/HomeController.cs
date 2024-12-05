using CureMe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;

namespace CureMe.Controllers
{
    /// <summary>
    /// Controller for handling the home page and interaction with ChatGPT for disease-related queries.
    /// </summary>
    public class HomeController : Controller
    {
        private IConfiguration _configuration { get; }
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;
        private readonly UserManager<IdentityUser> _userManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="HomeController"/> class.
        /// </summary>
        /// <param name="logger">The logger to be used in the controller.</param>
        /// <param name="configuration">The configuration for application settings.</param>
        /// <param name="userManager">The user manager for handling user-related tasks.</param>
        /// <param name="httpClient">The HTTP client for making external API requests.</param>
        public HomeController(ILogger<HomeController> logger, IConfiguration configuration, UserManager<IdentityUser> userManager, HttpClient httpClient)
        {
            _logger = logger;
            _configuration = configuration;
            _httpClient = httpClient;
            _userManager = userManager;

            _logger.LogDebug("Nlogger is integrated to Home Controller");
        }

        /// <summary>
        /// The default action that returns the home page with disease information if the user is authenticated.
        /// Redirects to the appropriate dashboard based on the user's role.
        /// </summary>
        /// <returns>A view displaying the home page or redirects to a dashboard based on user role.</returns>
        public async Task<IActionResult> Index()
        {
            if (User != null && User.Identity.IsAuthenticated)
            {
                // get user role and redirect to their respective landing page
                var user = await _userManager.GetUserAsync(User);

                var roles = await _userManager.GetRolesAsync(user);

                if (roles.Contains("Admin"))
                {
                    return RedirectToAction("AdminDashboard", "Admin");
                }
                else if (roles.Contains("Doctor"))
                {
                    return RedirectToAction("DoctorsDashboard", "DoctorsDashboard");
                }
                else if (roles.Contains("Staff"))
                {
                    return RedirectToAction("StaffDashBoard", "StaffDashBoard");
                }
                else
                {
                    return View("Index", new DiseaseInfo());
                }
            }

            return Redirect($"~/Identity/Account/Login");
        }

        /// <summary>
        /// Handles the submission of a chat prompt to get a response from ChatGPT.
        /// </summary>
        /// <param name="prompt">The query or issue the user wants to ask about.</param>
        /// <returns>A view displaying the response from ChatGPT or an error message if the request fails.</returns>
        [HttpPost]
        public async Task<IActionResult> GetChatGptResponse(string prompt)
        {
            DiseaseInfo diseaseInfo = null;
            try
            {
                diseaseInfo = await GetChatCompletionResponseAsync(prompt);

                bool ListNotEmpty = new List<List<string>> { diseaseInfo.PossibleDiseaseName, diseaseInfo.Symptoms, diseaseInfo.HomeRemedies, diseaseInfo.Category }
                    .All(list => list != null && list.Any());

                ViewBag.IsResponceEmptyOrNull = ListNotEmpty;

                if (!ListNotEmpty)
                {
                    throw new Exception("list is empty");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Please type your Issue again";
                return View("Index", diseaseInfo);
            }

            return View("Index", diseaseInfo);
        }
        
        private static readonly string apiUrl = "https://api.groq.com/openai/v1/chat/completions";

        /// <summary>
        /// Makes a request to the ChatGPT API to get possible disease names, symptoms, home remedies, and the relevant medical category.
        /// </summary>
        /// <param name="userMessage">The user's input message about their health issue.</param>
        /// <returns>A <see cref="DiseaseInfo"/> object containing the information returned from the API.</returns>
        public async Task<DiseaseInfo> GetChatCompletionResponseAsync(string userMessage)
        {
            var apiKey = _configuration["chatgptapiKey"].ToString();

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var prompt = $"Respond in JSON format only: {{ 'possibleDiseaseName': '[]', 'symptoms': '[]', 'homeRemedies': '[]', 'category': '[]' }} in which the category should be list of the following which relate to the possibleDiseasesNames [General Practitioner, ENT Specialist, Dermatologist, Neurologist, Psychiatrist / Psychologist, Endocrinologist, Rheumatologist, Hematologist, Oncologist, Gastroenterologist]. Question: {userMessage}";
            
            var requestBody = new
            {
                model = "llama3-8b-8192",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                }
            };

            var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(apiUrl, content);
                response.EnsureSuccessStatusCode();

                var responseBody = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(responseBody);

                var resultMain = result.choices[0].message.content.ToString();
                var cutResult = JsonConvert.DeserializeObject<DiseaseInfo>(resultMain);


                return cutResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);

                TempData["ErrorMessage"] = "Failed getting possible diseases, please enter issue again";

                return new DiseaseInfo
                {
                    PossibleDiseaseName = [],
                    Symptoms = [],
                    HomeRemedies = [],
                    Category = []
                };
            }
        }
    }
}
