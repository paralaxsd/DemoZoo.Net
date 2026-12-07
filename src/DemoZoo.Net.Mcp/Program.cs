using DemoZoo.Net;
using DemoZoo.Net.Mcp.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.ClearProviders();

builder.Services.AddSingleton(DemozooClient.Create(Environment.GetEnvironmentVariable("DEMOZOO_API_KEY")));
builder.Services
    .AddMcpServer(options =>
    {
        options.ServerInfo = new()
        {
            Name = "DemoZoo - Demoscene Database",
            Version = ThisAssembly.AssemblyInformationalVersion
        };
    })
    .WithStdioServerTransport()
    .WithToolsFromAssembly(typeof(DemozooTools).Assembly);

await builder.Build().RunAsync();
