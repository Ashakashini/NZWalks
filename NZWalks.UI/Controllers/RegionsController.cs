using Microsoft.AspNetCore.Mvc;
using NZWalks.UI.Models;
using NZWalks.UI.Models;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NZWalks.UI.Controllers
{
    public class RegionsController : Controller
    {
        private readonly IHttpClientFactory httpClientFactory;
        public RegionsController(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory=httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {
            List<RegionsDto> response=new List<RegionsDto>();
            //Get all regions from Web API
            try
            {
                var client = httpClientFactory.CreateClient();

                var httpresponseMessage = await client.GetAsync("https://localhost:7111/api/Regions");

                httpresponseMessage.EnsureSuccessStatusCode();

                response.AddRange(await httpresponseMessage.Content.ReadFromJsonAsync<IEnumerable<RegionsDto>>());

                ViewBag.ResponseBody = response;
            }
            catch (Exception)
            {

                throw;
            }
            return View(response);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddRegionViewModel model)
        {
            var client=httpClientFactory.CreateClient();


            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri("https://localhost:7111/api/Regions"),
                Content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")
            };
            var httpResponseMessage = await client.SendAsync(httpRequestMessage);
            httpResponseMessage.EnsureSuccessStatusCode();
            var response = await httpResponseMessage.Content.ReadFromJsonAsync<RegionsDto>();
            if(response is not null)
            {
                return RedirectToAction("Index", "Regions");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var client=httpClientFactory.CreateClient();
            var response = await client.GetFromJsonAsync<RegionsDto>($"https://localhost:7111/api/Regions/{id.ToString()}");
            if (response is not null)
            {
                return View(response);
            }
            return View(null);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(RegionsDto request)
        {
            var client = httpClientFactory.CreateClient();
            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri($"https://localhost:7111/api/Regions/{request.Id}"),
                Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json")
            };
            var httpResponseMessage = await client.SendAsync(httpRequestMessage);
            var response = await httpResponseMessage.Content.ReadFromJsonAsync<RegionsDto>();
            if (response is not null)
            {
                return RedirectToAction("Edit", "Regions");
            }
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Delete(RegionsDto request)
        {
            try
            {
                var client = httpClientFactory.CreateClient();
                var httpResponseMessage = await client.DeleteAsync($"https://localhost:7111/api/Regions/{request.Id}");
                Console.WriteLine(httpResponseMessage.StatusCode);
                return RedirectToAction("Index", "Regions");
            }
            catch (Exception ex)
            {
                return View("Edit");
            }
           
        }




    }
}
