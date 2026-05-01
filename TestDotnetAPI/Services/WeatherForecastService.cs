using TestDotnetAPI.Data;
using TestDotnetAPI.Models;

namespace TestDotnetAPI.Services;

public class WeatherForecastService(AppDbContext context)
{
    // public async Task<WeatherForecast?> GetByIdAsync(int id)
    // {
    //     var result = await context.WeatherForecasts.FindAsync(id);
    //     return result;
    // }   
}