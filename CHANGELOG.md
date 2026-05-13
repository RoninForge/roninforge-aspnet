# Changelog

## [1.0.0] - 2026-05-13

### Added

- 5 rule files: `aspnet-core` (always-on, .NET 9 fundamentals), `aspnet-anti-patterns` (always-on, 20 legacy regressions), `aspnet-efcore` (`.cs`), `aspnet-observability` (`.cs`), `aspnet-testing` (agent-requested)
- `/aspnet-new-minimal-api` skill: scaffold endpoint group + record DTOs + TypedResults
- `/aspnet-migrate-to-9` skill: migrate older projects to .NET 9 in ordered steps
- `/aspnet-validate` skill: grep audit for the 20 tracked anti-patterns
- `/aspnet-testing-setup` skill: WebApplicationFactory + Testcontainers + FluentAssertions
- `aspnet-reviewer` subagent: severity-grouped review
- Test fixtures: Startup.cs + Newtonsoft + sync-over-async anti-pattern sample, top-level Program.cs + Minimal API + STJ correct sample
- Plugin validation script and CI workflow
