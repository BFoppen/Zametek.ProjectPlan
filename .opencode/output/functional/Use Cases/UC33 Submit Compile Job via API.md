---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC33 Submit Compile Job via API

## Description
A calling system uploads a project (or workbook) with options to the job server, optionally polls the job progress, and receives the metrics and requested outputs as JSON or zip.

## Actor
API Client

## Pre-condition
Server running (UC32); API key when the server has one; upload within the server limits (UC34).

## Post-condition
200 with metrics and outputs, or a problem+json answer with a problem kind.

## Related Business Process
[[BP08 Serve Schedule Jobs over HTTP.bpmn|BP08 Serve Schedule Jobs over HTTP]]

## System Integration
- [[SI01.01.CompileProject|SI01.01 CompileProject]]
- [[SI01.02.ListScenarios|SI01.02 ListScenarios]]
- [[SI01.03.GetJob|SI01.03 GetJob]]

## Activity Diagram

```plantuml
@startuml
|API Client|
start
:Optional: list scenarios (SI01.02);
:POST /v1/projects/compile with project or import + options (SI01.01);
|System|
:Check API key or local-only rules;
if (Allowed and job slot or queue place free?) then (yes)
else (no)
:401 / 403, or 503 busy with Retry-After;
stop
endif
:Validate Accept, parts and options;
if (Request valid?) then (yes)
else (no)
:400 / 406 / 413 / 415 / 422 problem;
stop
endif
:Register job, run compile and outputs;
|API Client|
if (Poll progress?) then (yes)
|System|
:GET /v1/jobs/{requestId} status (SI01.03);
else (no)
|API Client|
endif
|System|
if (Job succeeded?) then (yes)
:200 JSON or zip with result.json;
else (no)
:422 compile errors or 500 output failed;
endif
|API Client|
:Process result;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs` line 143 `CompileAsync`, line 445 `CompileAnswerAsync`, line 153 `ListScenariosAsync`, line 167 `GetJobAsync`
- Implementation: `src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs` line 316-335 (routes, rate limiter)
- Doc note: the scenarios endpoint is queued like compile; `docs/API.md` does not say so.
- Polling a job that is still queued, or still uploading, gives 404.
- Workbook uploads are checked by the `.xlsx` extension only.
- Failure cases with problem kind, HTTP status and error code are listed in `.opencode/.tmp/research/oq-9-answers.md` (Q53). Too many iterations -> `validation-failed`; other simulation failures -> `simulation-not-possible`.

## Acceptance

[[AC-33 Submit Compile Job via API]] (10 scenarios, 10 with a test)
