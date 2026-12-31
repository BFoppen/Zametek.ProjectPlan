---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC17 Review Resource Chart

## Description
The Planner reviews the resource chart: allocation per resource over time (resource, cost, billing, effort or activity), and copies or saves it as an image.

## Actor
Planner

## Pre-condition
A scenario is open and compiled.

## Post-condition
The chart shows the chosen allocation and schedule mode; chosen display settings stored; image copied or saved when asked.

## Related Business Process
[[BP03 Compile and Analyse Schedule.bpmn|BP03 Compile and Analyse Schedule]]

## System Integration
- [[SI03.04.ChartAndGraphExport|SI03.04 ChartAndGraphExport]]

## Activity Diagram

```plantuml
@startuml
|Planner|
start
|System|
:Compile cascade publishes resource series;
if (Compiled without errors and series present?) then (yes)
:Build stacked chart per resource;
:Drop hidden resources unless Show Hidden;
:Add today and milestone lines;
else (no)
:Show empty chart;
stop
endif
|Planner|
:Choose allocation, schedule mode, display style;
|System|
:Store display settings, rebuild chart;
|Planner|
:Toggle today, milestones, hidden; reset zoom;
if (Copy or save image?) then (yes)
|System|
:Copy PNG to clipboard or write image file (SI03.04);
else (no)
|Planner|
endif
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ResourceChartManagement/ResourceChartManagerViewModel.cs` `ChangeAllocationModeCommand`, `ChangeScheduleModeCommand`, `ChangeDisplayStyleCommand`, `SaveResourceChartImageFileCommand`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Charts/ScottPlotImageExporter.cs` line 137 `WritePlotImageAsync`
- A chart without on-screen size gives a "chart has no size" error; old code comments say it writes nothing silently.
- The resource CSV export is CLI only (SI03.05).
- "Combined" is the per-day OR of the scheduled and unscheduled flags of a resource; the chart stacks a running 0/1 headcount per series.

## Acceptance

[[AC-17 Review Resource Chart]] (7 scenarios, 6 with a test)
