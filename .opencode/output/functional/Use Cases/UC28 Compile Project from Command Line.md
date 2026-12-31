---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC28 Compile Project from Command Line

## Description
A script or CI pipeline compiles a project file (or imports an MS Project / Excel file) with zpp, optionally picks a scenario, and reads the metrics and exit code.

## Actor
Automation Client

## Pre-condition
zpp installed; input file readable.

## Post-condition
Metrics printed (Markdown, table or JSON); exit code 0 on success, 1-4 on failure.

## Related Business Process
[[BP07 Run Schedule Job from Command Line.bpmn|BP07 Run Schedule Job from Command Line]]

## System Integration
- [[SI02.01.CompileCommand|SI02.01 CompileCommand]]
- [[SI02.02.ImportCommand|SI02.02 ImportCommand]]
- [[SI02.03.ListScenariosCommand|SI02.03 ListScenariosCommand]]
- [[SI03.01.ProjectFileZpp|SI03.01 ProjectFileZpp]]
- [[SI03.02.MicrosoftProjectImport|SI03.02 MicrosoftProjectImport]]
- [[SI03.03.ExcelScenarioWorkbook|SI03.03 ExcelScenarioWorkbook]]

## Activity Diagram

```plantuml
@startuml
|Automation Client|
start
:Run zpp -i <file.zpp> or -m <file>;
|System|
:Check arguments strictly;
if (Arguments valid?) then (yes)
else (no)
:Usage error (exit 2);
stop
endif
:Read .zpp (SI03.01) or import file (SI03.02 / SI03.03);
if (-l given?) then (yes)
:Print scenario table, exit 0 (SI02.03);
else (no)
:Select scenario with -s;
:Compile scenario with timeout;
if (Compiled?) then (yes)
:Print metrics, exit 0;
else (no)
:Compiler errors (exit 3) or timeout (exit 4);
endif
endif
|Automation Client|
:Read output and exit code;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ProjectPlan.CommandLine/Program.cs` line 42 `MainAsync`, line 198 `RunAsync`, line 275 `ValidateOptions`
- Implementation: `src/Zametek.ProjectPlan.CommandLine/Console/JobConsoleHelper.cs` line 19 `WriteResultAsync`, line 94 `WriteFailureAsync`
- Doc note: compiler errors (exit 3) go to stdout; `docs/COMMAND-LINE.md` says diagnostics never go to stdout.
- An unsupported import extension gives exit 1, not 2.
- MS Project import works with the local zpp too, not only in the desktop app (SI03.02).
- An unknown -s scenario gives exit 1 with "No scenario matches" on stderr (tested).
- zpp handles only the first Ctrl+C (cancel, exit 130); a second signal ends the process at once (exit code set by the OS).

## Acceptance

[[AC-28 Compile Project from Command Line]] (14 scenarios, 14 with a test)
