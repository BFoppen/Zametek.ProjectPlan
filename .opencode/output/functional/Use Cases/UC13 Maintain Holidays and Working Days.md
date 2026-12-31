---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC13 Maintain Holidays and Working Days

## Description
The Planner chooses which days are non-working (none, weekends, or a custom calendar) and maintains holidays with optional recurrence. Activity times are recounted on the working calendar.

## Actor
Planner

## Pre-condition
A project scenario is open.

## Post-condition
Calendar and holidays stored, activity times recounted, scenario marked updated and compile requested.

## Related Business Process
[[BP02 Plan Project.bpmn|BP02 Plan Project]]

## System Integration
N/A - in-process editing; saved with the project (SI03.01, UC02); default mode in app settings (SI03.08)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Choose Non-Working Days: None, Weekends or Custom;
|System|
:Store mode, rebuild calendar;
|Planner|
:Add, edit, duplicate or delete holidays;
if (Recurring holiday?) then (yes)
:Set recurrence (daily, weekly, monthly, yearly);
else (no)
endif
|System|
:Rewrite all holiday rules;
:Recount activity times, request compile;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidaySettingsManagerViewModel.cs` (holiday commands)
- Implementation: `src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayEditViewModel.cs` `ChangeRecurrenceFrequencyCommand`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs` `ChangeNonWorkingDayModeCommand`
- Doc note: every add, edit or delete rewrites all rules through the dock's limited parser, so rules can change silently (`docs/TODO.md` T081).
- The recurrence code knows hourly, minutely and secondly; the dialog offers only none, daily, weekly, monthly and yearly.
- A rule that is not allowed blocks opening or importing the file (UC01, UC03).
- Holiday dialog: start date; end never / on date / after 1-99 occurrences; frequencies with their sub-fields; two read-only rule boxes. Name and notes are edited in the grid, not in the dialog.

## Acceptance

[[AC-13 Maintain Holidays and Working Days]] (11 scenarios, 9 with a test)
