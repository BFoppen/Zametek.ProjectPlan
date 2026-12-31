---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC07 Maintain Activities

## Description
The Planner builds the activity list: add, insert, duplicate, bulk edit, remove, renumber, add a milestone, edit cells inline and drag rows to reorder.

## Actor
Planner

## Pre-condition
A project scenario is open and the Activities view is shown. Insert and duplicate need exactly one selected row; remove, edit and add milestone need one or more.

## Post-condition
Activity list changed, display order reset, scenario marked updated, trackers revised and auto-compile run (when on).

## Related Business Process
[[BP02 Plan Project.bpmn|BP02 Plan Project]]

## System Integration
N/A - in-process editing; saved with the project (SI03.01, UC02)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Select rows in the Activities grid;
|System|
:Enable commands for the selection;
|Planner|
:Add, insert, duplicate, remove, renumber or add milestone;
if (Bulk edit?) then (yes)
:Tick fields to apply in Edit dialog;
|System|
:Apply fields to every selected activity;
else (no)
|Planner|
endif
:Edit cells inline or drag rows to reorder;
|System|
:Commit row: mark updated, note inputs changed;
if (Only chart visibility changed?) then (yes)
:Update hidden flags, no compile;
else (no)
:Revise trackers, run auto-compile (BP03);
endif
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivitiesManagerViewModel.cs` line 40-80 (commands), line 343 (bulk edit)
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs` line 1968 `AddManagedActivities`, line 2011 `UpdateManagedActivities`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs` line 1451 `EndEdit`
- Add milestone is disabled while there are compilation errors.
- Bulk edit never changes name or notes. Duplicate does not copy progress trackers. Remove (menu label "Delete") asks no confirmation.
- Drag reorder allows Move only; Copy (Ctrl) and Link (Alt) are refused.
- A drop moves the row in `OrderableActivities` (Move only); `DisplayOrder` is set from the row position at compile, at save and before renumber.
- Row commit (DataGrid 12.1.2 source): the activity row is committed (`IEditableObject.EndEdit`, dirty flag, recompile) when the Planner moves to another row (Enter, Up/Down, PageUp/PageDown, Tab past the last editable cell, clicking another row), presses Ctrl+Enter, or clicks the scenario tree (`DataGridCommitEditBehavior`). Tab, Shift+Tab, Left/Right/Home/End or clicking another cell in the same row only commit the cell. Focus leaving the grid does not commit the row, because every editable column is a template column (`DataGrid.cs` line 4001). Escape cancels the cell, a second Escape the row.
- Toggle columns (HasNoCost, HasNoBilling, HasNoEffort, HasNoRisk, OverrideColor, ColorFormat) call BeginEdit and EndEdit in their own setters and take effect at once; name, notes, durations and day values wait for the row commit.

## Acceptance

[[AC-07 Maintain Activities]] (10 scenarios, 9 with a test)
