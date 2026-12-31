---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC15 Compile Schedule

## Description
The Planner compiles the plan manually or lets auto-compile run after each edit. The system computes the schedule, checks the calendar and builds all outputs (graphs, series, metrics).

## Actor
Planner

## Pre-condition
A scenario is open.

## Post-condition
Compilation published, outputs built, output dock shows the schedule or the compilation errors.

## Related Business Process
[[BP03 Compile and Analyse Schedule.bpmn|BP03 Compile and Analyse Schedule]]

## System Integration
N/A - in-memory compile; no external integration

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Choose Compile > Compile, or edit with Auto Compile on;
|System|
:Revise trackers, request compilation;
:Snapshot plan under lock;
:Compile snapshot with timeout, check calendar;
if (Timed out?) then (yes)
:Keep previous results, mark stale, auto-compile off;
else (no)
if (Snapshot still current?) then (yes)
:Publish compilation, set error and stale flags;
:Build graphs, series and metrics;
else (no)
:Drop stale result;
endif
endif
:Show schedule or error list in Output;
|Planner|
:Review output and status;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs` `CompileCommand`, `ToggleAutoCompileCommand`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs` `RunCompile`, `DrainAutoCompiles`, `RunBuildCascade`, `HasUnabsorbedInputs`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/OutputManagement/OutputManagerViewModel.cs` `CompilationOutput`
- If the plan changed during the compile and auto-compile is on, it compiles again.
- Doc note: `docs/ARCHITECTURE.md` line 32 says the edit handler checks for uncompiled activities; the code checks `HasUnabsorbedInputs()`.
- A manual Compile also revises trackers; `docs/ARCHITECTURE.md` names that step only for auto-compile.
- There is no compile shortcut key: Compile and Auto Compile are only in the main menu.

## Acceptance

[[AC-15 Compile Schedule]] (10 scenarios, 10 with a test)
