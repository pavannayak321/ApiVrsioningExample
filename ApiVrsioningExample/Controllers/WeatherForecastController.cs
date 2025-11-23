using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ApiVrsioningExample.Controllers
{
    [ApiController]

    // Controller supports both versions
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]

    // URL pattern: /api/v{version}/weatherforecast
    [Route("api/v{version:apiVersion}/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        // ************** VERSION 1 ************** //
        [HttpGet("weather")]
        [MapToApiVersion("1.0")]
        public string GetV1()
        {
            return "Weather API Version 1 – Basic Response";
        }

        // ************** VERSION 2 ************** //
        [HttpGet("details")]
        [MapToApiVersion("2.0")]
        public IEnumerable<WeatherForecast> GetV2()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}
