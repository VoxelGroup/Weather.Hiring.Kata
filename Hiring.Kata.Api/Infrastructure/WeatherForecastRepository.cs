using Hiring.Kata.Api.Domain;

namespace Hiring.Kata.Api.Infrastructure;

public class WeatherForecastRepository : IWeatherForecastRepository
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    public IEnumerable<WeatherForecast> GetWeatherForecasts()
    {
        return GenerateForecasts();
    }

    public CityWeatherForecast GetWeatherForecastsByCity(string city)
    {
        return new CityWeatherForecast(city, GenerateForecasts());
    }

    private static WeatherForecast[] GenerateForecasts(int days = 5)
    {
        return Enumerable.Range(1, days).Select(index => new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            Summaries[Random.Shared.Next(Summaries.Length)]
        )).ToArray();
    }
}
