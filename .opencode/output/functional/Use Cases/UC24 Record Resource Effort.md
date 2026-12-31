---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC24 Record Resource Effort

## Description
The Planner fills in a timesheet per resource: the % of the day worked on each activity. Day totals are checked against 100 % and the Effort series of the earned value chart is updated.

## Actor
Planner

## Pre-condition
A plan with at least one resource is loaded (the panel is disabled otherwise).

## Post-condition
Booking set or removed on the resource day; resource settings pushed to the core; plan recompiled; Effort series rebuilt.

## Related Business Process
[[BP05 Track Progress and Effort.bpmn|BP05 Track Progress and Effort]]

## System Integration
N/A - in-process; bookings are saved with the project (SI03.01) and in the Excel tracker sheets (SI03.03)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Open Effort Tracking tab;
|System|
:Build one timesheet section per resource;
|Planner|
:Expand resource, navigate window;
if (Activity not in the list?) then (yes)
:Add activity row;
else (no)
endif
:Type % worked in day cell;
|System|
:Set or remove booking for the day;
:Recompute day totals: under, full, over 100 %;
:Push resource settings to core, request compile;
:Compile, build Effort series;
|Planner|
:Review earned value chart;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/TrackingManagement/EffortTrackingManagerViewModel.cs`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/TrackingManagement/ResourceTimesheetViewModel.cs`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs` `SetTrackerIndexCommand`
- The Effort series exists only with finite resources.
- Muted resource edits skip the update flag; no document mentions this. `docs/ARCHITECTURE.md` describes the timesheet and matches the code.
- No resources and Disable Resources behave the same (`HasResources`): the Effort panel is disabled and no Effort series is built. Pre-condition: resources exist and are not disabled.
- Timesheet cells commit like the activity grid: the booking is pushed when the row is committed (see UC23).

## Acceptance

[[AC-24 Record Resource Effort]] (10 scenarios, 9 with a test)
