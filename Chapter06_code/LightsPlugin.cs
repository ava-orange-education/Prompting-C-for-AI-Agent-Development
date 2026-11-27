using Microsoft.SemanticKernel;
using System.ComponentModel;

/// <summary>
/// A sample plugin that controls smart home lights.
/// Demonstrates Native Functions with [KernelFunction] and [Description] attributes.
/// </summary>
public class LightsPlugin
{
    [KernelFunction]
    [Description("Turns on the lights in a specific room.")]
    public string TurnOn([Description("The room name")] string room)
    {
        return $"Lights turned on in {room}.";
    }

    [KernelFunction]
    [Description("Dims the lights to a percentage.")]
    public string Dim(
        [Description("The room name")] string room,
        [Description("Brightness level 0-100")] int level)
    {
        return $"Lights in {room} dimmed to {level}%.";
    }

    [KernelFunction]
    [Description("Turns off the lights in a specific room.")]
    public string TurnOff([Description("The room name")] string room)
    {
        return $"Lights turned off in {room}.";
    }
}
