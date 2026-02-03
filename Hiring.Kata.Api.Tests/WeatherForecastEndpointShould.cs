using System.Net;
using System.Net.Http.Json;
using Hiring.Kata.Api.Domain;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Hiring.Kata.Api.Tests;

public class WeatherForecastEndpointShould : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient client;

    public WeatherForecastEndpointShould(WebApplicationFactory<Program> factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsSuccessStatusCode()
    {
        var response = await client.GetAsync("/WeatherForecast");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsJsonContentType()
    {
        var response = await client.GetAsync("/WeatherForecast");

        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsFiveForecasts()
    {
        var forecasts = await client.GetFromJsonAsync<WeatherForecast[]>("/WeatherForecast");

        Assert.NotNull(forecasts);
        Assert.Equal(5, forecasts.Length);
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsForecastsWithValidDates()
    {
        var forecasts = await client.GetFromJsonAsync<WeatherForecast[]>("/WeatherForecast");

        Assert.NotNull(forecasts);
        Assert.All(forecasts, forecast =>
            Assert.True(forecast.Date > DateOnly.FromDateTime(DateTime.Now)));
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsForecastsWithTemperatureInValidRange()
    {
        var forecasts = await client.GetFromJsonAsync<WeatherForecast[]>("/WeatherForecast");

        Assert.NotNull(forecasts);
        Assert.All(forecasts, forecast =>
            Assert.InRange(forecast.TemperatureC, -20, 54));
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsForecastsWithNonNullSummary()
    {
        var forecasts = await client.GetFromJsonAsync<WeatherForecast[]>("/WeatherForecast");

        Assert.NotNull(forecasts);
        Assert.All(forecasts, forecast =>
            Assert.False(string.IsNullOrEmpty(forecast.Summary)));
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsForecastsWithValidSummaries()
    {
        var validSummaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        var forecasts = await client.GetFromJsonAsync<WeatherForecast[]>("/WeatherForecast");

        Assert.NotNull(forecasts);
        Assert.All(forecasts, forecast =>
            Assert.Contains(forecast.Summary, validSummaries));
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsForecastsWithConsecutiveDates()
    {
        var forecasts = await client.GetFromJsonAsync<WeatherForecast[]>("/WeatherForecast");

        Assert.NotNull(forecasts);
        var sortedForecasts = forecasts.OrderBy(f => f.Date).ToArray();
        for (int i = 1; i < sortedForecasts.Length; i++)
        {
            var expectedDate = sortedForecasts[i - 1].Date.AddDays(1);
            Assert.Equal(expectedDate, sortedForecasts[i].Date);
        }
    }

    [Fact]
    public async Task GetWeatherForecast_TemperatureFahrenheitIsCorrectlyCalculated()
    {
        var forecasts = await client.GetFromJsonAsync<WeatherForecast[]>("/WeatherForecast");

        Assert.NotNull(forecasts);
        Assert.All(forecasts, forecast =>
        {
            var expectedFahrenheit = 32 + (int)(forecast.TemperatureC / 0.5556);
            Assert.Equal(expectedFahrenheit, forecast.TemperatureF);
        });
    }

    [Fact]
    public async Task NonExistentEndpoint_ReturnsNotFound()
    {
        var response = await client.GetAsync("/NonExistent");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
