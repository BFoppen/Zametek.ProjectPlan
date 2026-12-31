---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC21 Run Monte Carlo Simulation

## Description
The Planner sets the simulation (iterations, distribution, shape, seed, target finish) and runs a Monte Carlo simulation of the compiled schedule, with progress and cancel.

## Actor
Planner

## Pre-condition
Scenario open and compiled without errors; no simulation running.

## Post-condition
Simulation summary stored in the scenario and shown as tables and histogram, status "done in". Cancel or error: no result stored.

## Related Business Process
[[BP04 Simulate Schedule.bpmn|BP04 Simulate Schedule]]

## System Integration
N/A - in-process; the summary is saved with the project (SI03.01)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Open Simulation dock;
:Set iterations, distribution, seed, target finish;
|System|
:Store settings in scenario;
|Planner|
:Click Run;
|System|
:Ignore when a run is in progress;
if (Settings valid, compiled, activities present?) then (yes)
:Pick seed, bind run to scenario revision;
:Copy plan, build simulator;
:Run iterations, report progress;
|Planner|
if (Cancel clicked?) then (yes)
|System|
:Status cancelled, discard result;
else (no)
|Planner|
|System|
:Analyse result, store if scenario unchanged;
:Build tables and histogram;
endif
|Planner|
else (no)
|System|
:Show error, no run;
stop
endif
|Planner|
:Read simulation results;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs` line 217 (run command), line 300 `FindInvalidSetting`, line 407 `CaptureSimulationInput`, line 1116 (store result)
- Implementation: `src/Zametek.ViewModel.ProjectPlan/SimulationManagement/SimulationManagerViewModel.cs` line 58-139 (settings, run, cancel)
- Loading, resetting or closing the scenario during a run also cancels it.
- A target finish date entered in the dock is stored as days (`docs/TODO.md` T037).
- The thread count has no UI control.
- Labels, buttons, status lines and error texts of the Simulation dock are listed in `.opencode/.tmp/research/oq-7-answers.md` (Q38), from the `.resx` resources.

## Acceptance

[[AC-21 Run Monte Carlo Simulation]] (13 scenarios, 13 with a test)
