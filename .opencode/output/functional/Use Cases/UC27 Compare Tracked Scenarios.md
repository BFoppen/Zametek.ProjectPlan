---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC27 Compare Tracked Scenarios

## Description
The Planner marks scenarios as tracked and compares them on the scenario chart: one metric on X against one or two metrics on Y, with optional curve fits, and exports the chart or its data.

## Actor
Planner

## Pre-condition
A project with several scenarios is open; at least one scenario is tracked.

## Post-condition
Scenario chart shows the tracked scenarios; display settings stored with the project; image or CSV files written when asked.

## Related Business Process
[[BP06 Compare Scenarios.bpmn|BP06 Compare Scenarios]]

## System Integration
- [[SI03.04.ChartAndGraphExport|SI03.04 ChartAndGraphExport]]
- [[SI03.05.DataCsvExport|SI03.05 DataCsvExport]]

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Mark scenarios as tracked;
|System|
:Build tracked metrics: stored metrics + live current scenario;
|Planner|
:Open Scenario Chart, choose X, Y1, Y2 and curve fits;
|System|
if (Points and axes available, no compile errors?) then (yes)
:Draw markers, fits and derivatives;
else (no)
:Show empty chart;
endif
|Planner|
if (Export?) then (yes)
|System|
:Write chart image (SI03.04) or points and fits CSV (SI03.05);
else (no)
|Planner|
endif
:Save project to keep tracked flags and chart settings;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs` line 1891 `BuildTrackedMetrics`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ManagedNodeViewModel.cs` `IsTracked`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ScenarioChartManagement/ScenarioChartManagerViewModel.cs` line 283 `BuildScenarioChartPlotModelInternal`, line 734 (CSV export)
- Doc note: the GUI recompiles only the current scenario; the other tracked scenarios use their stored, possibly stale, metrics. Only `zpp --compile-tracked` recompiles them all.
- Folders cannot be tracked. A missing metric counts as 0.
- With compilation errors the desktop still writes both scenario CSV files, with header rows only.

## Acceptance

[[AC-27 Compare Tracked Scenarios]] (10 scenarios, 8 with a test)
