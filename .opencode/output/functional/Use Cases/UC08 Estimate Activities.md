---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC08 Estimate Activities

## Description
The Planner enters three-point estimates (optimistic, most likely, pessimistic). The system derives the expected PERT duration and the standard deviation, or resets activities to follow the most likely value.

## Actor
Planner

## Pre-condition
A scenario with activities is open (UC07). Reset needs one or more selected rows.

## Post-condition
Most likely, own optimistic, own pessimistic and duration stored together; scenario updated; compile requested.

## Related Business Process
[[BP02 Plan Project.bpmn|BP02 Plan Project]]

## System Integration
N/A - in-process editing; saved with the project (SI03.01, UC02)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Edit Most Likely cell;
|System|
:Clamp to >= 0, pull crossed O/P to ML;
|Planner|
:Edit Optimistic and Pessimistic cells;
|System|
if (Value out of range?) then (yes)
:Clamp and show field error;
else (no)
endif
:Compute duration (O + 4ML + P + 3) / 6 and std dev (P - O) / 6;
:Commit row: mark updated, request compile;
|Planner|
if (Reset estimates?) then (yes)
|System|
:Clear own O/P of selected, run auto-compile;
else (no)
|Planner|
endif
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs` line 846-917 (duration setters), line 306 `ApplyEstimates`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Miscellaneous/EstimateHelper.cs` line 30 `ExpectedDuration`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs` line 2231 `ResetActivityEstimates`
- Alternative: dragging a Gantt bar end shifts all three estimates by the same number of days (`CoreViewModel.SetActivityDuration`).
- Doc note: the inventory names `ActivityEditViewModel` as entry point, but that dialog has no estimate fields; estimates are edited only in the grid.
- PERT rule and clamping match `docs/PROJECT-FILE.md` and `docs/GLOSSARY.md`.
- An O or P equal to ML still counts as own estimate: the check only asks whether a value exists (`ManagedActivityViewModel.cs` line 929).
- Estimate cells are committed with the row: moving to another row or Ctrl+Enter (see UC07).

## Acceptance

[[AC-08 Estimate Activities]] (10 scenarios, 10 with a test)
