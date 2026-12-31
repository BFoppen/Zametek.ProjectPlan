---
Created: 2026-12-29
Modified: 2026-12-29
---
# UC25 Organise Scenarios

## Description
The Planner organises the scenario tree of a project: create scenarios and folders, rename, remove, cut, copy, duplicate, paste, tag and sort.

## Actor
Planner

## Pre-condition
A project is open (UC01).

## Post-condition
Scenario tree changed; project marked updated.

## Related Business Process
[[BP06 Compare Scenarios.bpmn|BP06 Compare Scenarios]]

## System Integration
N/A - in-memory scenario tree; saved with the project (SI03.01, UC02)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Select node in scenario tree;
:Create scenario or folder, rename, remove;
:Cut, copy, duplicate, paste;
|System|
if (Cut or copy?) then (yes)
:Save current scenario edits into the tree first;
else (no)
endif
|Planner|
:Add or remove tags, change sort mode and direction;
|System|
:Update tree, mark project updated;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs` line 124-243 (commands), line 1038 `CreateEmptyProjectScenarioFileAsync`, line 1270 `RemoveProjectScenarioNodeAsync`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ManagedNodeViewModel.cs`
- The inventory names create, rename, remove, copy, paste and tag; the code also has cut, duplicate, remove tag and sort mode and direction.
- Select, Rename and tags need exactly one node; Remove, Cut, Copy, Duplicate act on the top-most selected nodes; New and Paste go into the selected folder, or next to the selected scenario (same parent); to the root only when nothing is selected (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1042-1053, 1492-1503).
- Sort modes Name, CreatedOn, ModifiedOn, ascending or descending; ties by CreatedOn (Name mode) or Name; changing the sort marks the project updated.

## Acceptance

[[AC-25 Organise Scenarios]] (10 scenarios, 6 with a test)
