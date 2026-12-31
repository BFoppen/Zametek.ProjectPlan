---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC23 Record Activity Progress

## Description
The Planner records per day how far each activity is complete (0-100 %). The schedule is recompiled and the Progress series of the earned value chart is updated.

## Actor
Planner

## Pre-condition
A plan with at least one activity is loaded (the grid is disabled otherwise).

## Post-condition
Activity tracker for the day stored or removed; scenario marked updated; plan recompiled; earned value and Gantt show the progress.

## Related Business Process
[[BP05 Track Progress and Effort.bpmn|BP05 Track Progress and Effort]]

## System Integration
N/A - in-process; trackers are saved with the project (SI03.01) and in the Excel tracker sheets (SI03.03)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Open Progress Tracking tab;
|System|
:Show 15-day window and last tracker per activity;
|Planner|
:Navigate window (pager, Sync Today, last tracker);
:Type % complete in day cell;
|System|
if (Value above 0?) then (yes)
:Store activity tracker for the day;
else (no)
:Remove tracker for the day;
endif
:Commit row: mark updated, activity uncompiled;
:Revise trackers, request compilation;
:Compile, build Progress series;
|Planner|
:Review earned value chart and Gantt;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/TrackingManagement/ProgressTrackingManagerViewModel.cs`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs` `SetTrackerIndexCommand`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs` `ReviseTrackers`
- No user documentation describes the tracking tabs; a "tracked scenario" (UC27) is not progress tracking.
- A day cell writes its value when the editor loses focus; the row `EndEdit` marks the scenario updated and the activity uncompiled, which starts the recompile.
- `ReviseTrackers` only raises a revision counter and writes no values; bookings for deleted activities are lost.
- Row commit (DataGrid 12.1.2 source): the activity row is committed (`IEditableObject.EndEdit`, dirty flag, recompile) when the Planner moves to another row (Enter, Up/Down, PageUp/PageDown, Tab past the last editable cell, clicking another row), presses Ctrl+Enter, or clicks the scenario tree (`DataGridCommitEditBehavior`). Tab, Shift+Tab, Left/Right/Home/End or clicking another cell in the same row only commit the cell. Focus leaving the grid does not commit the row, because every editable column is a template column (`DataGrid.cs` line 4001). Escape cancels the cell, a second Escape the row.

## Acceptance

[[AC-23 Record Activity Progress]] (10 scenarios, 6 with a test)
