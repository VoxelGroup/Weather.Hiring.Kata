namespace Hiring.Kata.Api.Domain;

public sealed record CityWeatherForecast(
    string City,
    IEnumerable<WeatherForecast> Forecasts
);
