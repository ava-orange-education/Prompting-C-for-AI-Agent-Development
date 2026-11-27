using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace Chapter04_Understanding.Plugins;

// A deterministic stand-in for a real weather service. In the book this is what
// the model chooses to call during automatic function calling; a production
// version would query a real API, but the calling mechanics are identical.
public class WeatherPlugin
{
    [KernelFunction, Description("Gets today's weather forecast for a given city.")]
    public string GetForecast(
        [Description("The city to get the forecast for, e.g. 'Verona'.")] string city)
    {
        // A fixed reply keeps the sample reproducible and offline-friendly.
        // The point is to show the model requesting the call, not real weather.
        return $"The forecast for {city} today is light rain with a high of 14 C.";
    }
}
