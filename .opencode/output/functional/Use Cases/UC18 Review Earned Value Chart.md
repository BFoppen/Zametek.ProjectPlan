---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC18 Review Earned Value Chart

## Description
The Planner compares plan, progress and effort over time on the earned value chart, optionally per resource and with projections, and copies or saves it as an image.

## Actor
Planner

## Pre-condition
A scenario is open and compiled; progress and effort come from tracking (UC23, UC24).

## Post-condition
The chart shows plan, progress and effort lines for the chosen resources; image copied or saved when asked.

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
:Compile cascade publishes tracking series;
|Planner|
:Optional: pick resources in filter;
|System|
:Group series: whole project, combined, or per resource;
:Rescale % to own plan or whole project;
:Draw Plan, Progress, Effort lines;
if (Single series set and projections on?) then (yes)
:Add projections and projected finish;
else (no)
:No projections or milestones;
endif
|Planner|
:Toggle projections, today, milestones, combine, scale;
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
- Implementation: `src/Zametek.ViewModel.ProjectPlan/EarnedValueChartManagement/EarnedValueChartManagerViewModel.cs` `ResetEarnedValueChartCommand`, `SaveEarnedValueChartImageFileCommand`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Charts/ScottPlotImageExporter.cs` line 137 `WritePlotImageAsync`
- Compilation errors or an empty plan give an empty chart.
- The earned value chart always shows hidden activities and resources (hiding applies to Gantt and resource charts only).
- Filter and option changes replot only; they do not recompile.
- Progress finish = ceil(plan / slope) of a least-squares line through the origin (no finish when slope <= 0 or finish > 10x plan finish); effort = slope x the later projection end; projections only with one series group.

## Acceptance

[[AC-18 Review Earned Value Chart]] (8 scenarios, 7 with a test)
