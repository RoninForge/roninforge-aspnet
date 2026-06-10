# roninforge-aspnet

[![Validate Plugin](https://github.com/RoninForge/roninforge-aspnet/actions/workflows/validate.yml/badge.svg)](https://github.com/RoninForge/roninforge-aspnet/actions/workflows/validate.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://opensource.org/licenses/MIT)
[![GitHub release](https://img.shields.io/github/v/release/RoninForge/roninforge-aspnet)](https://github.com/RoninForge/roninforge-aspnet/releases)

Cursor plugin for ASP.NET Core 9 / .NET 9 (C# 13). Teaches the AI to write modern .NET: top-level `Program.cs`, Minimal APIs with `TypedResults`, `IHttpClientFactory`, `IOptions`, System.Text.Json source-gen, EF Core 9 `AsNoTracking` + projection, `HybridCache`, built-in OpenAPI, `MapIdentityApi`. Catches 20 legacy regressions LLMs still produce.

## The Problem

LLMs trained on .NET 6 / .NET 7 / Core 3.1 default to outdated patterns. They ship:

- `class Startup` + `UseStartup<>` (obsolete since .NET 6 templates)
- `.Result` and `.Wait()` for sync-over-async (deadlock risk, thread starvation)
- `new HttpClient()` per call (socket exhaustion under load)
- `JsonConvert.SerializeObject` / `AddNewtonsoftJson()` (System.Text.Json is the default)
- `IActionResult` everywhere (kills OpenAPI typing - prefer `ActionResult<T>` or `TypedResults`)
- Tracking queries on read paths (no `AsNoTracking()`)
- `IEnumerable<T>` returned from EF queries (deferred execution after `DbContext` disposes)
- N+1 with `Include` chains missing `AsSplitQuery`
- DI lifetime mismatches (`Singleton` capturing `Scoped` `DbContext`)
- `AllowAnyOrigin()` combined with `AllowCredentials(true)` (browser-rejected)
- Static mutable state in controllers (shared across all requests)
- Hand-rolled JWT signing instead of `AddJwtBearer` / `MapIdentityApi`
- Hardcoded secrets in code or `appsettings.json`
- Missing `CancellationToken` propagation on async endpoints
- String-interpolated log messages (`$"..."`)
- `ConfigureAwait(false)` randomly applied or absent where required
- `Swashbuckle.AspNetCore` in fresh .NET 9 projects (template uses `Microsoft.AspNetCore.OpenApi`)
- `await using` missing on `IAsyncDisposable` resources
- `Task.Run(() => SomeAsyncMethod())` (unnecessary thread-pool hop)
- Leftover `Newtonsoft.Json` package references after migration

## Install

```bash
git clone https://github.com/RoninForge/roninforge-aspnet.git ~/.cursor/plugins/local/roninforge-aspnet
```

Or copy into your project:

```bash
git clone https://github.com/RoninForge/roninforge-aspnet.git
cp -r roninforge-aspnet/rules/* your-project/.cursor/rules/
cp -r roninforge-aspnet/skills/* your-project/.cursor/skills/
cp -r roninforge-aspnet/agents/* your-project/.cursor/agents/
```

## What's Included

### Rules (5 files)

| Rule | Scope | What it does |
|------|-------|-------------|
| `aspnet-core` | Always active | Top-level Program.cs, Minimal APIs with TypedResults, records as DTOs, primary constructors, IHttpClientFactory, IOptions, System.Text.Json, ProblemDetails, OpenAPI, MapIdentityApi |
| `aspnet-anti-patterns` | Always active | 20 legacy regressions: Startup.cs, sync-over-async, new HttpClient, Newtonsoft, IActionResult overuse, tracking queries, IEnumerable from EF, captive DI deps, hand-rolled JWT, CORS landmines, hardcoded secrets |
| `aspnet-efcore` | `**/*.cs` | EF Core 9: DbContext scoping, AsNoTracking + projection, AsSplitQuery, ExecuteUpdateAsync, compiled queries, migrations |
| `aspnet-observability` | `**/*.cs` | LoggerMessage source-gen, OpenTelemetry, HealthChecks, HybridCache, output caching, BackgroundService + Channel<T>, resilience pipelines |
| `aspnet-testing` | Agent-requested | WebApplicationFactory, Testcontainers, MockHttpMessageHandler, xUnit + FluentAssertions conventions |

### Skills (4 commands)

| Skill | Command | What it does |
|-------|---------|-------------|
| New Minimal API | `/aspnet-new-minimal-api` | Scaffold endpoint group + record DTOs + TypedResults + projection + CancellationToken |
| Migrate to 9 | `/aspnet-migrate-to-9` | Migrate older project: Startup.cs to top-level, Newtonsoft to STJ, new HttpClient to IHttpClientFactory, sync to async, Swashbuckle to AddOpenApi |
| Validate | `/aspnet-validate` | Scan codebase for the 20 tracked anti-patterns, report by severity |
| Testing setup | `/aspnet-testing-setup` | Wire up xUnit + WebApplicationFactory + Testcontainers + FluentAssertions |

### Agent (1 subagent)

| Agent | What it does |
|-------|-------------|
| `aspnet-reviewer` | Reviews code by severity: critical (will crash or leak), warnings (regressions vs .NET 9), suggestions (records, primary ctors, source-gen) |

## What Makes This Different

The existing .cursorrules files for .NET cover style (`use C# naming, prefer var`) but miss the architectural shift since .NET 6. None of them:

- Force top-level `Program.cs` (still the #1 regression)
- Catch `new HttpClient()` (the #1 production bug)
- Teach `TypedResults` over `IActionResult` for Minimal APIs (the OpenAPI-typing win)
- Push EF Core 9's `AsNoTracking` + projection on read paths
- Teach `HybridCache` (new in .NET 9)
- Teach `MapIdentityApi` instead of hand-rolled auth

## Fixtures

`tests/fixtures/anti-pattern-sample/` is a deliberate Startup.cs + Newtonsoft + sync-over-async controller. `tests/fixtures/correct-sample/` is the modern Program.cs + Minimal API + typed HttpClient + STJ equivalent.

## License

MIT - see [LICENSE](LICENSE)

## Links

- [What's new in .NET 9](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-9/overview)
- [What's new in ASP.NET Core 9](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0)
- [OpenAPI document generation in .NET 9](https://devblogs.microsoft.com/dotnet/dotnet9-openapi/)
- [HybridCache library](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid)
- [What's New in EF Core 9](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-9.0/whatsnew)
- [Cursor Plugin Documentation](https://docs.cursor.com/plugins)
- [RoninForge](https://roninforge.org)


## More from RoninForge

[RoninForge](https://roninforge.org) builds free tools for developers working with AI coding assistants:

- [LLM API pricing comparison](https://roninforge.org/llm-pricing) - Claude, GPT, Gemini, DeepSeek, Mistral, and Grok token prices side by side, verified against official pricing pages
- [GitHub Copilot AI Credits calculator](https://roninforge.org/copilot-credits-calculator) - estimate your monthly credit burn under usage-based billing
- [All Cursor plugins](https://roninforge.org/#plugins)
