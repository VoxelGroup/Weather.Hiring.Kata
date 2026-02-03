﻿namespace Hiring.Kata.Api.Domain;

public interface IWeatherForecastRepository
{
    IEnumerable<WeatherForecast> GetWeatherForecasts();
    CityWeatherForecast GetWeatherForecastsByCity(string city);
}
