---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC30 Simulate from Command Line

## Description
A script or CI pipeline runs the Monte Carlo simulation with the settings and seed saved in the project file, and writes the simulation chart, CSV files and workbook.

## Actor
Automation Client

## Pre-condition
Valid input file with simulation settings; output directories exist.

## Post-condition
Simulation table (or JSON object) printed after the metrics; simulation files written; exit code returned.

## Related Business Process
[[BP07 Run Schedule Job from Command Line.bpmn|BP07 Run Schedule Job from Command Line]]

## System Integration
- [[SI02.05.SimulateCommand|SI02.05 SimulateCommand]]
- [[SI03.06.SimulationExport|SI03.06 SimulationExport]]

## Activity Diagram

```plantuml
@startuml
|Automation Client|
start
:Run zpp -i <file> --run-simulation;
|System|
:Validate simulation settings;
if (Settings valid?) then (yes)
else (no)
:Exit 1 (SimulationException);
stop
endif
:Compile scenario;
:Run simulation with saved seed;
if (Run succeeded?) then (yes)
:Write chart, CSV files and workbook (SI03.06);
:Print simulation metrics;
else (no)
:Report error, metrics still printed (exit 1);
endif
|Automation Client|
:Collect results and exit code;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.Engine.ProjectPlan/JobRunner.cs` line 778 `ValidateSimulation`, line 376 (run with saved seed), line 403 (held result), line 610-656 (outputs)
- Implementation: `src/Zametek.ProjectPlan.CommandLine/Console/JobConsoleHelper.cs` line 48-69 (simulation output)
- Without --run-simulation the outputs use a result already held in the file; the iterations CSV is written only after a run.
- There are no CLI flags for the simulation settings.
- A local `SimulationException` ends in `WriteFailureAsync`'s default branch: message on stderr, exit 1. On a server run too many iterations gives exit 5, other simulation failures exit 1.

## Acceptance

[[AC-30 Simulate from Command Line]] (12 scenarios, 12 with a test)
