using Microsoft.SemanticKernel;
using System;
using System.ComponentModel;

/// <summary>
/// System Admin Plugin for the Hands-On Exercise.
/// Demonstrates autonomous agent capabilities with auto-invoke.
/// </summary>
public class SystemAdminPlugin
{
    [KernelFunction, Description("Reads the system log file.")]
    public string ReadLog()
    {
        return @"[2026-01-09 10:15:32] INFO: System started.
[2026-01-09 10:16:01] INFO: Service 'PaymentGateway' is unresponsive.
[2026-01-09 10:16:45] WARN: High CPU usage detected (92%).";
    }

    [KernelFunction, Description("Restarts a service by name.")]
    public string RestartService([Description("Name of the service to restart")] string serviceName)
    {
        return $"[SUCCESS] Service '{serviceName}' has been restarted at {DateTime.Now:HH:mm:ss}.";
    }

    [KernelFunction, Description("Gets current CPU usage.")]
    public string GetCpuUsage()
    {
        return "Current CPU usage: 45%";
    }
}
