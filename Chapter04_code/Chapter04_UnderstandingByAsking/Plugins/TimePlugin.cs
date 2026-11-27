using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace Chapter04_Understanding.Plugins;

// A tiny native plugin used to demonstrate how the Kernel routes a request to
// registered C# code. The [Description] text is what the model reads when it
// decides whether to call the function, so it is written for the model, not us.
public class TimePlugin
{
    [KernelFunction, Description("Gets the current four-digit year.")]
    public int GetCurrentYear() => DateTime.Now.Year;

    [KernelFunction, Description("Gets today's date in ISO 8601 (yyyy-MM-dd) format.")]
    public string GetToday() => DateTime.Now.ToString("yyyy-MM-dd");
}
