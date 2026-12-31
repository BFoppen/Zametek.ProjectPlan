---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC11 Maintain Work Streams

## Description
The Planner adds, duplicates, edits, reorders, renumbers and removes work streams (also phases). The changes reach every activity and resource and the plan is recompiled.

## Actor
Planner

## Pre-condition
A project is open in the desktop app.

## Post-condition
The core holds the new work stream list; activities and resources reconciled (unknown ids pruned); scenario marked updated; compile requested.

## Related Business Process
[[BP02 Plan Project.bpmn|BP02 Plan Project]]

## System Integration
N/A - in-process editing; saved with the project (SI03.01, UC02)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Open Work Stream Settings, choose Add;
|System|
:Create work stream (next id, random colour);
|Planner|
:Edit name, phase, colour inline or drag to reorder;
if (Bulk edit?) then (yes)
:Tick fields in Edit dialog;
else (no)
endif
|System|
:Recompute display order;
if (Only hidden-from-charts changed?) then (yes)
:Rebuild charts, no compile;
else (no)
:Push settings to activities and resources;
:Mark updated, request compile;
endif
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs` line 65-89 (commands, settings)
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs` `WorkStreamSettings`
- Alternatives: duplicate (exactly one selected) and remove (one or more); renumber remaps ids 1..n in the whole scenario and reloads it.
- Removing a work stream that activities use asks no confirmation; the activities lose that target silently.
- The limit of 100 work streams is not checked when adding; it is only caught at compile (P0080).
- Adding has no limit; above 100 work streams the compile fails with P0080 and no schedule is produced.

## Acceptance

[[AC-11 Maintain Work Streams]] (9 scenarios, 7 with a test)
