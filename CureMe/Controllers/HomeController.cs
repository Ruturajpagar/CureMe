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
        public IConfiguration Configuration { get; }
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;
        private readonly UserManager<IdentityUser> _userManager;

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration, UserManager<IdentityUser> userManager)
        {
            _logger = logger;
            Configuration = configuration;
            _httpClient = new HttpClient();
            _userManager = userManager;

            _logger.LogDebug("Nlogger is integrated to Home Controller");
        }

        public async Task<IActionResult> Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Redirect($"~/Identity/Account/Login");
            }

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

            return View(new DiseaseInfo());
        }

        [HttpPost]
        public async Task<IActionResult> GetChatGptResponse(string prompt)
        {
            DiseaseInfo diseaseInfo = null;
            try
            {

                diseaseInfo = await GetChatCompletionResponseAsync(prompt);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Please type your Issue again";
                return View();
            }

            return View("Index", diseaseInfo);
        }
        
        private static readonly string apiUrl = "https://api.groq.com/openai/v1/chat/completions";

        // get diseas info from chat gpt regarding the patient issue
        private async Task<DiseaseInfo> GetChatCompletionResponseAsync(string userMessage)
        {
            try
            {
                var apiKey = Configuration["chatgptapiKey"].ToString();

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

                var EmptyResult = "{\n\"possibleDiseaseName\": [],\n\"symptoms\": [],\n\"homeRemedies\": [],\n\"category\": []\n}";

                return JsonConvert.DeserializeObject<DiseaseInfo>(EmptyResult);

                // try this return new DiseaseInfo()
            }
        }
    }
}
