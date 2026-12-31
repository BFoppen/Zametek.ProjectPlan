---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC32 Start and Configure Job Server

## Description
The Operator starts `zpp serve` with listen addresses, API key, certificate and limits, waits until the server is ready, and stops it when done.

## Actor
Operator

## Pre-condition
zpp installed; ports or socket path free; certificate and key file present when needed.

## Post-condition
Server listening and ready (`/health/ready` 200), or stopped with exit code 0.

## Related Business Process
[[BP08 Serve Schedule Jobs over HTTP.bpmn|BP08 Serve Schedule Jobs over HTTP]]

## System Integration
- [[SI02.07.ServeCommand|SI02.07 ServeCommand]]
- [[SI01.07.HealthChecks|SI01.07 HealthChecks]]
- [[SI01.08.ServerTransportAndSecurity|SI01.08 ServerTransportAndSecurity]]

## Activity Diagram

```plantuml
@startuml
|Operator|
start
:Run zpp serve with options, zpp-serve.json, ZPP_* env;
|System|
:Parse options, resolve settings (SI02.07);
if (Settings valid?) then (yes)
else (no)
:Usage error (exit 2);
stop
endif
:Warn for plain http reachable from other machines;
:Prepare sockets, open listeners (SI01.08);
if (Listeners opened?) then (yes)
else (no)
:Start failure (exit 1);
stop
endif
:/health/live answers 200 (SI01.07);
:Warm up with sample plan;
if (Warm-up succeeded?) then (yes)
:/health/ready answers 200;
else (no)
:Stay not ready (503), keep serving;
endif
|Operator|
:Stop server (Ctrl+C / SIGTERM);
|System|
:Let jobs finish within job timeout, exit 0;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs` line 84 `RunAsync`, line 246 (shutdown timeout)
- Implementation: `src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs` `Resolve`; `Server/WarmUpService.cs` line 114 `ExecuteAsync`
- Doc note: when warm-up fails the server keeps running but is never ready; `docs/API.md` does not say this.
- The `--max-connections` help text does not match the real default `max(100, 2 x jobs + queue + 10)`.
- zpp logs the plain-http warning, "Removed {Socket}", "Warmed up in {ms} ms: ready for jobs" and warm-up failures; "Now listening on:" is written by ASP.NET Core.
- Host lines (ASP.NET Core 10, logger `Microsoft.Hosting.Lifetime`, Information, kept with and without -v): `Now listening on: {address}` (one per address), `Application started. Press Ctrl+C to shut down.`, `Hosting environment: Production`, `Content root path: {zpp folder}`, and on stop `Application is shutting down...`; on stderr as `[HH:mm:ss INF] <message>`. `Hosting environment` is always `Production`: `CreateEmptyBuilder` ignores `ASPNETCORE_ENVIRONMENT` / `DOTNET_ENVIRONMENT` (tested on .NET 10).
- Doc note: `docs/CLIENT-SERVER-QUICK-START.md` line 87-88, 281-282 and 351-352 show these lines without the `[HH:mm:ss INF]` prefix and leave out `Hosting environment:` and `Content root path:`.

## Acceptance

[[AC-32 Start and Configure Job Server]] (10 scenarios, 9 with a test)
