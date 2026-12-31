---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC14 Configure Activity Severities

## Description
The Planner defines slack bands (slack limit, criticality weight, Fibonacci weight, colour). They colour the graphs and feed the risk metrics.

## Actor
Planner

## Pre-condition
A project scenario is open.

## Post-condition
Graph settings stored; compile requested; risk metrics rebuilt.

## Related Business Process
[[BP02 Plan Project.bpmn|BP02 Plan Project]]

## System Integration
N/A - in-process editing; saved with the project (SI03.01, UC02)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Add, duplicate or remove severity bands;
:Edit slack limit, weights and colour;
|System|
if (Value negative?) then (yes)
:Reject value;
else (no)
:Store graph settings, keep Max band;
:Request compile, rebuild risk metrics;
endif
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/GraphSettingsManagement/GraphSettingsManagerViewModel.cs` (activity severity commands)
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs` `GraphSettings`
- Doc note: `docs/ARCHITECTURE.md` says the risk metrics rebuild without a compile; the code also requests a compile on every severity change.
- Two bands can have the same slack limit; nothing checks this.
- User docs do not describe severities. The same settings hold the graph edge and node formats.
- The Max band is not read-only: its slack cell shows "Max" and cannot be typed into, but weights and colour can be edited; deleting it adds a default Max row back.

## Acceptance

[[AC-14 Configure Activity Severities]] (8 scenarios, 4 with a test)
