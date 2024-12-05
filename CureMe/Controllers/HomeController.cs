using CureMe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using CureMe.Controllers.Interfaces;
using System.Net.Http.Headers;
using System.Text;

namespace CureMe.Controllers
{
    public class HomeController : Controller, IHomeController
    {
        private IConfiguration _configuration { get; }
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;
        private readonly UserManager<IdentityUser> _userManager;

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration, UserManager<IdentityUser> userManager, HttpClient httpClient)
        {
            _logger = logger;
            _configuration = configuration;
            _httpClient = httpClient;
            _userManager = userManager;

            _logger.LogDebug("Nlogger is integrated to Home Controller");
        }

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

        // get disease info from chat gpt regarding the patient issue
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
