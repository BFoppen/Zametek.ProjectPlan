---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC09 Define Dependencies and Constraints

## Description
The Planner links activities with dependencies and limits them with constraints (minimum earliest start, maximum latest finish, minimum free slack). Optionally the Planner removes redundant dependencies.

## Actor
Planner

## Pre-condition
A scenario with activities is open (UC07).

## Post-condition
Dependencies set on the plan graph, constraints stored on the activity, scenario marked updated and compile requested.

## Related Business Process
[[BP02 Plan Project.bpmn|BP02 Plan Project]]

## System Integration
N/A - in-process editing; saved with the project (SI03.01, UC02)

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Type dependency ids (comma separated);
|System|
:Validate text: digits and commas, no self id;
if (Text valid?) then (yes)
:Write dependencies to plan graph;
else (no)
:Ignore text (no message);
endif
|Planner|
:Enter constraints (days or date);
|System|
:Convert days and dates on the working calendar;
:Clamp negative free slack to 0;
if (Constraints consistent?) then (yes)
else (no)
:Show field errors (compile gives P0030);
endif
:Commit row: mark updated, request compile;
|Planner|
:Optional: run Transitive Reduction;
|System|
if (Plan compiled and unchanged?) then (yes)
:Apply reduction, compile;
else (no)
:Show error;
endif
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs` line 615-663 `DependenciesString`, line 386 `Validate`, line 1451 `EndEdit`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ActivityManagement/DependenciesStringValidationRule.cs` line 45 `Validate`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs` line 2403 `RunTransitiveReduction`; `MainViewModel.cs` line 219 `TransitiveReductionCommand`
- Doc note: bad dependency text is ignored silently; the code that shows the error is commented out.
- A constraint date before the project start shows a warning and counts as day 0 (`docs/PROJECT-FILE.md`).
- Planning dependencies are edited like dependencies; their meaning is not documented in the schema.
- Planning dependencies wait like normal links and transitive reduction can remove them. A dependency on an id that does not exist gives compile error P0010 (tested).
- Scheduling (Zametek.Maths.Graphs 4.2.0 source): planning dependencies are normal links in the graph and are waited for; `VertexGraphCompiler.TransitiveReduction` drops them when other links already imply them.

## Acceptance

[[AC-09 Define Dependencies and Constraints]] (10 scenarios, 8 with a test)
