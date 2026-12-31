---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC16 Review Gantt Chart

## Description
The Planner reviews the Gantt chart (bars, slack, non-working days, today, milestones), groups and annotates it, can change a duration by dragging a bar, and copies or saves it as an image.

## Actor
Planner

## Pre-condition
A scenario is open and compiled.

## Post-condition
Chart shows the chosen grouping and options; a dragged duration is stored and recompiled; image copied or saved when asked.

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
:Rebuild chart on new compile or setting change;
|Planner|
:Pick activities for Show Connections;
:Toggle labels, slack, non-working days, today, milestones, hidden;
:Choose Group By and Annotation Style;
|System|
:Store display settings, rebuild chart;
|Planner|
if (Shift+drag bar end?) then (yes)
|System|
:Set duration, shift estimates, recompile (UC15);
else (no)
|Planner|
endif
if (Copy or save image?) then (yes)
|System|
:Copy PNG or write image file (SI03.04);
else (no)
|Planner|
endif
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/GanttChartManagement/GanttChartManagerViewModel.cs` `ChangeGroupByModeCommand`, `ChangeAnnotationStyleCommand`, `SaveGanttChartImageFileCommand`, line 1694 `CalculatedExportHeight`
- Implementation: `src/Zametek.View.ProjectPlan/GanttChartManagement/GanttChartManagerView.axaml.cs` line 65-203 (bar drag)
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs` line 2204 `SetActivityDuration`
- Not in the inventory: Shift+drag on a bar's right edge sets the activity duration and recompiles.
- Save As on a chart never shown gives "chart has no size"; a cancelled drag restores the bar.
- `SetActivityDuration` and its view handler have no try/catch.
- The Gantt chart has no own error marker and rebuilds without an error check; the red border around the main window and the Output view is the marker.

## Acceptance

[[AC-16 Review Gantt Chart]] (8 scenarios, 7 with a test)
