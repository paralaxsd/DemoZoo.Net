# DemoZoo.Net

[![DemoZoo.Net](https://img.shields.io/nuget/v/DemoZoo.Net?label=DemoZoo.Net)](https://www.nuget.org/packages/DemoZoo.Net)
[![DemoZoo.Net.Mcp](https://img.shields.io/nuget/v/DemoZoo.Net.Mcp?label=DemoZoo.Net.Mcp)](https://www.nuget.org/packages/DemoZoo.Net.Mcp)

A typed .NET client for the [Demozoo](https://demozoo.org) API, and an MCP stdio server on top of it.

| Package | What |
|---|---|
| `DemoZoo.Net` | Library: productions, releasers, parties, party series, platforms, production types, live search |
| `DemoZoo.Net.Mcp` | `dotnet tool` (`demozoo-mcp`): MCP server exposing the library to AI assistants |

## API key

The Demozoo API requires a key; it must be sent as `Authorization: Api-Key <token>` (other schemes
are rejected with 403). The live search (`/search/live/`) works without one.

## Library

```csharp
using DemoZoo.Net;

var client = DemozooClient.Create(Environment.GetEnvironmentVariable("DEMOZOO_API_KEY"));

var prod = await client.GetProductionAsync(401699);
var hits = await client.LiveSearchAsync("second reality");
var page = await client.SearchProductionsAsync(new() { Title = "Second Reality" });
```

In long-running apps pass a factory-managed `HttpClient` (with automatic decompression) to
`new DemozooClient(httpClient, apiKey)` instead.

Notes on the data:
- Dates (`ReleaseDate`, `StartDate`, ...) are strings because Demozoo stores partial dates ("1993", "1993-10").
- In competition results, `Position` is the numeric sort key; `Ranking` and `Score` are display text and often empty.
- `Get*Async` returns `null` for an unknown ID; other API errors throw `DemozooApiException`.

## MCP server

```powershell
dotnet tool install -g DemoZoo.Net.Mcp
```

Configure it in your MCP client, e.g. Claude Code:

```powershell
claude mcp add demozoo -e DEMOZOO_API_KEY=<token> -- demozoo-mcp
```

Tools: `search` (live search, no key needed), `search_prod`, `get_prod`, `search_releaser`,
`get_releaser`, `get_releaser_productions`, `search_party`, `get_party`, `search_party_series`,
`get_party_series`, `get_platforms`, `get_production_types`. All return compact JSON.

## Build

```powershell
./build.cmd Test
./build.cmd Pack
```

The build uses Fallout; versions come from Nerdbank.GitVersioning (`version.json`).
