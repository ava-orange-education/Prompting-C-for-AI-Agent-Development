using System.ComponentModel;
using System.IO;

/// <summary>
/// MCP Server Tools for System Administration.
/// Uses [McpServerTool] attribute for MCP protocol compliance.
/// </summary>
[McpServerToolType]
public class SysAdminTools
{
    [McpServerTool, Description("Reads the content of a log file.")]
    public static string ReadLogFile([Description("Path to the log file")] string path)
    {
        if (!File.Exists(path)) return "Error: File not found.";
        return File.ReadAllText(path);
    }

    [McpServerTool, Description("Restarts a Windows service.")]
    public static string RestartService([Description("Name of the service")] string serviceName)
    {
        // In production, you'd use ServiceController
        return $"Service '{serviceName}' restarted successfully.";
    }

    [McpServerTool, Description("Gets the current CPU usage.")]
    public static string GetCpuUsage()
    {
        // Simulated for demo purposes
        return "Current CPU Usage: 45%";
    }
}
