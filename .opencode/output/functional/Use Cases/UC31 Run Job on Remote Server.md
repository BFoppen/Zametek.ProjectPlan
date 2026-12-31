---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC31 Run Job on Remote Server

## Description
A script runs a zpp job on a remote zpp serve server instead of locally. zpp sends the plan and options over HTTP, then replays the server's output and writes the files locally under its own names.

## Actor
Automation Client

## Pre-condition
A server is reachable via `--server` or `ZPP_SERVER`; API key available when the server needs one; input is not a Microsoft Project file.

## Post-condition
Console output replayed, output files written locally, exit code set from the server answer.

## Related Business Process
[[BP07 Run Schedule Job from Command Line.bpmn|BP07 Run Schedule Job from Command Line]]

## System Integration
- [[SI02.06.ClientMode|SI02.06 ClientMode]]
- [[SI02.04.OutputOptions|SI02.04 OutputOptions]]
- [[SI01.04.GetInfo|SI01.04 GetInfo]]
- [[SI01.01.CompileProject|SI01.01 CompileProject]]
- [[SI01.02.ListScenarios|SI01.02 ListScenarios]]
- [[SI01.03.GetJob|SI01.03 GetJob]]

## Activity Diagram

```plantuml
@startuml
|Automation Client|
start
:Run zpp ... --server <url|unix:path>;
|System|
:Resolve server, key and timeout;
if (Settings valid (no MS Project import, key not over plain http)?) then (yes)
else (no)
:Usage error (exit 2);
stop
endif
:Read plan, build output file names (SI02.04);
:GET v1/info for limits (SI01.04);
:POST v1/projects/compile (SI01.01) or scenarios with -l (SI01.02);
if (Server busy (503)?) then (yes)
:Retry with growing waits, max 2 minutes;
else (no)
endif
if (Verbose?) then (yes)
:Poll v1/jobs progress (SI01.03);
else (no)
endif
if (Answer valid?) then (yes)
:Replay output, write files locally;
:Set exit code from problem kind;
else (no)
:Server failure (exit 5);
stop
endif
|Automation Client|
:Collect files and exit code;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs` line 89 `RunAsync`, line 161 (file names), line 741 `ReplayAsync`
- Implementation: `src/Zametek.ProjectPlan.CommandLine/Client/ClientSettingsHelper.cs` line 21 `Resolve`
- A 401 on v1/info only goes to the debug log; the failure shows on the POST as exit 5.
- Client mode refuses MS Project import before sending anything (exit 2).
- `ReplayProblemAsync` maps the problem kind to exit 3, 4 or 1, replays the server console and writes the outputs; a console that does not match the job gives exit 5.

## Acceptance

[[AC-31 Run Job on Remote Server]] (10 scenarios, 10 with a test)
