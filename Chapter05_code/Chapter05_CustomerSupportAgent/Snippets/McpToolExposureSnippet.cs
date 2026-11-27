// REFERENCE SNIPPET — excluded from compilation in the .csproj.
//
// This mirrors the "Exposing Tools Through the Model Context Protocol" section.
// To run it, add the MCP server packages:
//
//   dotnet add package ModelContextProtocol --prerelease
//   dotnet add package ModelContextProtocol.AspNetCore --prerelease
//
// and remove the <Compile Remove="Snippets\McpToolExposureSnippet.cs" /> line
// from the .csproj. It is kept out of the default build so the core sample
// restores without prerelease/network-only packages.

using System.ComponentModel;
using CustomerSupportAgent.Data;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

namespace CustomerSupportAgent.Snippets;

// The same order logic, annotated so an MCP host can advertise it as a tool.
// The business rules stay identical; only the way it is exposed changes.
[McpServerToolType]
public class OrderTools(SupportDbContext db)
{
    [McpServerTool, Description("Gets the current status of an order by its numeric id.")]
    public async Task<string> GetOrderStatus(int orderId)
    {
        var order = await db.Orders.FindAsync(orderId);
        return order is null
            ? $"No order was found with id {orderId}."
            : $"Order {orderId} is '{order.Status}'.";
    }
}
