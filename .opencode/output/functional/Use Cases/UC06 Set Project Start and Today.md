---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC06 Set Project Start and Today

## Description
The Planner sets the project start date and the date that counts as today. The schedule moves to the first working day on or after the start.

## Actor
Planner

## Pre-condition
A project scenario is open (new or loaded).

## Post-condition
Requested and effective project start stored and pushed to the activities, compile requested; Today stored as a local date; scenario marked updated.

## Related Business Process
[[BP02 Plan Project.bpmn|BP02 Plan Project]]

## System Integration
N/A - in-process; the dates are saved with the project (SI03.01, UC02)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Pick project start date;
|System|
:Store requested start;
:Compute effective start (first working day);
:Request compile (BP03);
if (Effective start differs?) then (yes)
:Show 'work starts on <date>';
else (no)
endif
|Planner|
:Pick Today, or press Sync Today;
|System|
:Store Today as local date;
:Mark scenario updated;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs` line 888 `ProjectStart`, line 903 `Today`, line 524 `SyncToday`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs` line 793 `RequestedProjectStart`, line 851 `UpdateProjectStart`, line 870 `Today`
- Changing Today requests no compile; changing the start does.
- Doc note: `docs/ARCHITECTURE.md` line 534 says the app never uses `DateTime.Today`; `SyncToday` uses it directly.
- The tracking panels have their own `SyncTodayCommand` (tracker day), which is not this one.
- A Today change redraws the Gantt, resource and earned value charts without a recompile. The tracking Sync button only moves the tracker to today.

## Acceptance

[[AC-06 Set Project Start and Today]] (10 scenarios, 9 with a test)
