using Microsoft.SemanticKernel;
using Microsoft.Extensions.Logging;
using System.ComponentModel;
using System.Net.Http;
using System.Threading.Tasks;

/// <summary>
/// Demonstrates Dependency Injection in Semantic Kernel plugins.
/// HttpClient and ILogger are injected via constructor.
/// </summary>
public class WeatherPlugin
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WeatherPlugin> _logger;

    // Constructor injection
    public WeatherPlugin(HttpClient httpClient, ILogger<WeatherPlugin> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    [KernelFunction, Description("Gets current weather for a city.")]
    public async Task<string> GetWeather([Description("City name")] string city)
    {
        _logger.LogInformation("Fetching weather for {City}", city);
        
        // In production, use a real weather API
        // var response = await _httpClient.GetStringAsync($"https://api.weather.com/{city}");
        
        // Simulated response for demo
        return $"Weather in {city}: Partly cloudy, 22°C";
    }
}
