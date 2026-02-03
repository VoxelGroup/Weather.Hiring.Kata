using Hiring.Kata.Api.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Hiring.Kata.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly ILogger<WeatherForecastController> _logger;
    private readonly IWeatherForecastRepository _repository;

    public WeatherForecastController(ILogger<WeatherForecastController> logger, IWeatherForecastRepository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return _repository.GetWeatherForecasts();
    }

    [HttpGet("{city}", Name = "GetWeatherForecastByCity")]
    public CityWeatherForecast GetByCity(string city)
    {
        return _repository.GetWeatherForecastsByCity(city);
    }
}