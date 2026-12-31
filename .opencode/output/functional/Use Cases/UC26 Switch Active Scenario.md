---
Created: 2026-12-29
Modified: 2026-12-29
---
# UC26 Switch Active Scenario

## Description
The Planner makes another scenario of the project the active one. The edits of the current scenario are kept in the tree and the selected scenario is loaded and compiled.

## Actor
Planner

## Pre-condition
A project with more than one scenario is open; the selected node is a scenario, not a folder.

## Post-condition
Selected scenario loaded and shown; previous scenario's edits kept in the project; project marked updated.

## Related Business Process
[[BP06 Compare Scenarios.bpmn|BP06 Compare Scenarios]]

## System Integration
N/A - switches between scenarios held in memory; no file read or written

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Select scenario, choose Select or double-click;
|System|
:Keep current scenario edits in the tree;
:Load selected scenario into the core;
if (Loaded?) then (yes)
:Mark node loaded, set scenario title;
:Revise tracked metrics;
else (no)
if (Compile timed out?) then (yes)
:Scenario loaded without outputs, show error;
else (no)
:Restore previous scenario, show error;
endif
endif
|Planner|
:Work on selected scenario;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs` line 954 `LoadProjectScenarioFileInternal`, line 968 (process scenario), line 1007 `RestoreProjectScenario`, line 2513 `BuildProject`
- Doc note: the inventory lists SI03.01 for this use case, but switching reads and writes no file.
- The "unsaved changes" question on switch is commented out; edits are kept without asking.
- `ProcessProjectScenario` always compiles and ignores AutoCompile; a compile timeout switches AutoCompile off.

## Acceptance

[[AC-26 Switch Active Scenario]] (9 scenarios, 7 with a test)
