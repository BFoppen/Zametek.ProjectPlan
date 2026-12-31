---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC22 Review and Export Simulation Results

## Description
The Planner reviews the simulation histogram, statistics, paths and activity criticality, and saves the chart image or exports the results as CSV files or a workbook.

## Actor
Planner

## Pre-condition
The scenario has a simulation result, from a run (UC21) or loaded from the project file.

## Post-condition
Chosen files written (image, 4-5 CSV files or `.xlsx`); info dialog after CSV and workbook export.

## Related Business Process
[[BP04 Simulate Schedule.bpmn|BP04 Simulate Schedule]]

## System Integration
- [[SI03.04.ChartAndGraphExport|SI03.04 ChartAndGraphExport]]
- [[SI03.06.SimulationExport|SI03.06 SimulationExport]]

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Open Simulation Chart and Simulation Metrics;
|System|
if (Plan recompiled since the run?) then (yes)
:Show stale flag;
else (no)
endif
|Planner|
:Save chart image, export CSV files or workbook;
if (File name chosen?) then (yes)
|System|
:Write image (SI03.04) or CSV / workbook (SI03.06);
if (Run in this session?) then (yes)
:Include iterations CSV and sheet;
else (no)
:Omit iterations;
endif
:Show info dialog;
else (no)
|Planner|
|System|
:Write nothing;
stop
endif
|Planner|
:Receive files;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs` line 597 `SaveSimulationChartImageFileAsync`, line 636 `ExportCsvFilesAsync`, line 711 `ExportWorkbookAsync`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Simulation/SimulationCsvWriter.cs` line 14 `WriteStatistics`; `Simulation/SimulationWorkbook.cs` line 25 `Write`
- CSV and workbook export are disabled without a result; Save chart image is always enabled and then saves the empty chart (error "chart has no size" when never shown).
- Write fails (too many iterations for a sheet, chart has no size) show an error dialog.
- Doc note: `docs/API.md` line 177 misses the Percentiles sheet and calls the activities sheet differently (Criticalities).
- Browser host: every simulation export shows a `NotSupportedException` error dialog and writes no file.

## Acceptance

[[AC-22 Review and Export Simulation Results]] (13 scenarios, 12 with a test)
