using CureMe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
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
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetChatGptResponse(string prompt)
        {
            var response = await GetChatCompletionResponseAsync(prompt);
            return Json(response);
        }

        private static readonly string apiUrl = "https://api.groq.com/openai/v1/chat/completions";

        private async Task<string> GetChatCompletionResponseAsync(string userMessage)
        {
            var apiKey = Configuration["chatgptapiKey"].ToString();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var prompt = $"Respond in JSON format only: {{ 'possibleDiseaseName': '[]', 'symptoms': '[]', 'homeRemedies': '[]' }}. Question: {userMessage}";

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

            //string jsonArray = result;

            //// Deserialize the JSON array into a list of DiseaseInfo objects
            //var diseases = JsonConvert.DeserializeObject<List<DiseaseInfo>>(jsonArray);

            //// Extract and display symptoms
            //foreach (var disease in diseases)
            //{
            //}

            var resultMain = result.choices[0].message.content.ToString();

            var cutResult = JsonConvert.DeserializeObject(resultMain);

            var symptoms = cutResult.symptoms;
            //var testSymptoms = JsonConvert.DeserializeObject(result.choices[0].message.content);
            _logger.LogInformation($"{symptoms}");

            DiseaseInfo diseaseInfo = new DiseaseInfo();
            diseaseInfo.PossibleDiseaseName = cutResult.possibleDiseaseName;
            diseaseInfo.Symptoms = cutResult.symptoms;
            diseaseInfo.HomeRemedies = cutResult.homeRemedies;


            return resultMain;
        }
        public class DiseaseInfo
        {
            public string PossibleDiseaseName { get; set; }
            public string Symptoms { get; set; }
            public string HomeRemedies { get; set; }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
