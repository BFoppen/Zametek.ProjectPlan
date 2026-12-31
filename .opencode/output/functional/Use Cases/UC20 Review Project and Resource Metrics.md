---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC20 Review Project and Resource Metrics

## Description
The Planner reviews the project metrics (risk, network, effort, headcount, finish, cost, billing, margin) and the metrics per resource, and copies them as a table.

## Actor
Planner

## Pre-condition
A scenario is open and compiled.

## Post-condition
Metrics shown; hidden cost or billing left out; table copied to the clipboard when asked.

## Related Business Process
[[BP03 Compile and Analyse Schedule.bpmn|BP03 Compile and Analyse Schedule]]

## System Integration
N/A - display only; copy goes to the clipboard

## Activity Diagram

```plantuml
@startuml
|Planner|
start
|System|
:Compile cascade sets network, risk, cost, effort and resource metrics;
|Planner|
:Open Metrics or Resource Metrics dock;
|System|
:Show risk, network, headcount, effort, cost, billing, margin, finish;
if (Hide cost or billing set?) then (yes)
:Hide those blocks and margin;
else (no)
endif
|Planner|
if (Copy table?) then (yes)
|System|
:Copy rows to clipboard;
else (no)
|Planner|
endif
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricManagerViewModel.cs`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ResourceMetricManagement/ResourceMetricManagerViewModel.cs`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs` `RunBuildCascade`
- Metrics stored in a project file are shown as-is on open; they can differ from a fresh compile until the next compile.
- A project or scenario reset clears the metrics.
- `MetricManagerViewModel` exposes `ShowDates`, but the Metrics view does not bind it.
- Copy Table copies the visible columns in order (Id, Name, cost, billing, effort, activity effort, efficiency), raw tab-separated values; hidden cost / billing groups are left out.

## Acceptance

[[AC-20 Review Project and Resource Metrics]] (10 scenarios, 9 with a test)
