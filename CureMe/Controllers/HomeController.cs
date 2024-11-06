using Azure;
using CureMe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Org.BouncyCastle.Tls;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CureMe.Controllers
{
    public class HomeController : Controller
    {
        public IConfiguration Configuration { get; }
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration)
        {
            _logger = logger;
            Configuration = configuration;
            _httpClient = new HttpClient();
        }

        public IActionResult Index()
        {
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
                return View();
            }

            return View("Index", diseaseInfo); // Return the same view with the model
        }

        private static readonly string apiUrl = "https://api.groq.com/openai/v1/chat/completions";

        private async Task<DiseaseInfo> GetChatCompletionResponseAsync(string userMessage)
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
            _logger.LogInformation($"{resultMain}");
            var cutResult = JsonConvert.DeserializeObject<DiseaseInfo>(resultMain); // Deserialize into DiseaseInfo

            return cutResult;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
