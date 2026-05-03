using Microsoft.AspNetCore.Mvc;
using ProyectoMVC.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;

namespace ProyectoMVC.Controllers
{
    public class WeatherController : Controller
    {
        public async Task<IActionResult> Index()
        {
            string url = "https://wttr.in/Barcelona?format=j1";

            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetStringAsync(url);

                dynamic data = JsonConvert.DeserializeObject(response);

                var model = new WeatherModel
                {
                    Name = "Barcelona",
                    Temp = Convert.ToDouble(data.current_condition[0].temp_C),
                    Description = (string)data.current_condition[0].weatherDesc[0].value
                };

                return View(model);
            }
        }
    }
}