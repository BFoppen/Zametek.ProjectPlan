---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC10 Maintain Resources

## Description
The Planner adds, duplicates, edits, removes and renumbers resources and sets the default unit cost and billing. The changes reach every activity and the schedule is recompiled.

## Actor
Planner

## Pre-condition
A scenario is open. Remove and edit need one or more selected resources, duplicate exactly one; resources are not disabled.

## Post-condition
New resource settings on the core, pushed into every activity, scenario marked updated and compile requested.

## Related Business Process
[[BP02 Plan Project.bpmn|BP02 Plan Project]]

## System Integration
N/A - in-process editing; saved with the project (SI03.01, UC02)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Select resources;
:Add, duplicate, edit or remove resources;
|System|
:Create or copy resource (next id, defaults, colour);
if (Edit dialog used?) then (yes)
|Planner|
:Change fields of selected resources;
|System|
:Apply only edited fields;
else (no)
endif
|Planner|
:Optional: renumber resources;
|System|
:Map ids, revise trackers;
|Planner|
:Set default cost, billing, disable resources;
|System|
if (Value valid (not negative)?) then (yes)
if (Only chart visibility changed?) then (yes)
:Update hidden flags, no compile;
else (no)
:Publish settings, push to activities, request compile;
endif
else (no)
:Show validation error;
endif
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs` line 178 (add), line 252 (duplicate), line 316 (edit), line 367 (renumber), line 469 `UpdateResourceSettingsToCore`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs` line 1016 `ResourceSettings`
- Doc note: the schema allows negative cost and billing values; the UI rejects them.
- `AreDisabled`, `IsExplicitTarget` and `IsInactive` have no description in the schema.
- Disable Resources sends no resources to the compiler; an inactive resource is left out before scheduling; an explicit-target resource only takes activities that name it (P0040 / P0060).
- Every activity silently drops a removed resource id from its targets, then the plan recompiles; no warning is shown.
- Scheduling (Zametek.Maths.Graphs 4.2.0 source): inactive resources are filtered out before scheduling (`VertexGraphCompiler.cs` line 245), but the infinite-resources check runs on the full list first, so a list with only inactive resources is scheduled with zero resources. An activity without targets skips explicit-target resources; an activity with targets uses only the resources it names (also non-explicit ones). P0040 (all active resources are explicit targets and an activity has no targets) and P0060 are raised before compiling in `VertexGraphBuilder.AddPreCompilationErrors`; then no schedule is produced.

## Acceptance

[[AC-10 Maintain Resources]] (11 scenarios, 7 with a test)
