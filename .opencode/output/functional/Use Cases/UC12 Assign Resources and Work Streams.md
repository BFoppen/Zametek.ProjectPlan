---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC12 Assign Resources and Work Streams

## Description
The Planner sets the target resources, target work streams and the resource operator of an activity in the grid, or of many activities through the Edit Activities dialog.

## Actor
Planner

## Pre-condition
At least one activity exists. The work stream picker needs a work stream, the resource picker needs resources.

## Post-condition
The activity target sets hold only existing ids; scenario marked updated; auto-compile runs and allocated resources are shown.

## Related Business Process
[[BP02 Plan Project.bpmn|BP02 Plan Project]]

## System Integration
N/A - in-process editing; saved with the project (SI03.01, UC02)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
|System|
:Build selectors, pre-select saved ids (unknown ids dropped);
|Planner|
:Tick target work streams;
:Tick target resources, set resource operator;
if (Bulk edit of selected activities?) then (yes)
|System|
:Replace target lists of all selected;
else (no)
|Planner|
endif
:Move to another row (commits the row);
|System|
:Write ids to activity, mark updated;
:Compile, show allocated resources;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs` line 1451 `EndEdit`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivitiesManagerViewModel.cs` line 309 (bulk edit)
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ResourceSelectorViewModel.cs`, `WorkStreamSelectorViewModel.cs`
- The bulk edit replaces the target lists; it does not add to them.
- Doc note: unknown target ids are dropped silently in the desktop app; the documented warning exists only in zpp and the server.
- Target work streams do not decide who or when: they set the phase span of indirect resources and feed the charts. OR takes the first free target resource; AND waits until all targets are free (P0060 if one is missing); ACTIVE_AND ("AND (Enabled)") is AND over active targets only.
- Row commit (DataGrid 12.1.2 source): the activity row is committed (`IEditableObject.EndEdit`, dirty flag, recompile) when the Planner moves to another row (Enter, Up/Down, PageUp/PageDown, Tab past the last editable cell, clicking another row), presses Ctrl+Enter, or clicks the scenario tree (`DataGridCommitEditBehavior`). Tab, Shift+Tab, Left/Right/Home/End or clicking another cell in the same row only commit the cell. Focus leaving the grid does not commit the row, because every editable column is a template column (`DataGrid.cs` line 4001). Escape cancels the cell, a second Escape the row.
- Scheduling (Zametek.Maths.Graphs 4.2.0 source): target work streams set the phase span of indirect resources and which work streams the compilation reports as used (`VertexGraphCompiler.cs` line 379-386); they do not decide who or when. OR takes the first free target and may move to another free target in the same time step so a waiting activity can start. AND waits for all targets (P0060 if one is missing); ACTIVE_AND is AND over the active targets and gives P0060 only when none is active. P0040 / P0060 come from `VertexGraphBuilder.AddPreCompilationErrors` and stop the compile.

## Acceptance

[[AC-12 Assign Resources and Work Streams]] (10 scenarios, 6 with a test)
