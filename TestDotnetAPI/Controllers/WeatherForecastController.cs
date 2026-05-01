using Microsoft.AspNetCore.Mvc;
using TestDotnetAPI.Models;
using TestDotnetAPI.Services;

namespace TestDotnetAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherForecastController(WeatherForecastService service) : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
    }

    [HttpPost]
    public async Task<ActionResult<WeatherForecast>> POST()
    {
        // Allows the stream to be read multiple times if needed
        Request.EnableBuffering();

        using (var reader = new StreamReader(Request.Body, leaveOpen: true))
        {
            var body = await reader.ReadToEndAsync();
        
            // Reset the position so other middleware or formatters can read it
            Request.Body.Position = 0;

            return Ok($"Received raw body: {body}");
        } 
        
        // var result = await service.GetByIdAsync(id);
        
        // if (result is null)
        // {
        //     return NotFound("Character with the given id not found");
        // } 
        //
        // return Ok(result);
    }
}