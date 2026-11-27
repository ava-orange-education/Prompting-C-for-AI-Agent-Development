// REFERENCE SNIPPET — excluded from compilation in the .csproj.
//
// This mirrors the "Model Context Protocol Under the Hood" section. To run it,
// add the ModelContextProtocol client package to the project:
//
//   dotnet add package ModelContextProtocol --prerelease
//
// and remove the <Compile Remove="Snippets\McpClientSnippet.cs" /> line from
// Chapter04_Understanding.csproj. It is kept out of the default build so the
// core sample restores without prerelease/network-only packages.

using ModelContextProtocol.Client;

namespace Chapter04_Understanding.Snippets;

public static class McpClientSnippet
{
    public static async Task ListToolsAsync()
    {
        // Start a local MCP server process and connect a client to it over stdio.
        await using var mcpClient = await McpClientFactory.CreateAsync(
            new StdioClientTransport(new()
            {
                Command = "dotnet",
                Arguments = ["run", "--project", "./WeatherMcpServer"],
                Name = "weather-server"
            }));

        // Discover the tools the server exposes; these can be offered to the model.
        var tools = await mcpClient.ListToolsAsync();
        foreach (var tool in tools)
        {
            Console.WriteLine($"{tool.Name}: {tool.Description}");
        }
    }
}
