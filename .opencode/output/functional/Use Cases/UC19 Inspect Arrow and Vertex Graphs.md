---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC19 Inspect Arrow and Vertex Graphs

## Description
The Planner inspects the dependency network as an arrow graph (activity-on-arrow) and a vertex graph (activity-on-node): zoom, pan, drag nodes, change edge routing, and save or copy the graph.

## Actor
Planner

## Pre-condition
A scenario is open and compiled.

## Post-condition
Graphs shown with the saved node layout; layout and routing stored in the scenario; file written or image copied when asked.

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
:Compile cascade publishes arrow and vertex graphs;
:Build diagram and layout, seed saved node positions;
|Planner|
:Open Arrow Graph or Vertex Graph dock;
:Zoom, pan, fit to view;
:Drag nodes;
|System|
:Reroute edges, store layout in scenario;
|Planner|
:Optional: reset layout, show names, choose edge routing;
if (Save or copy graph?) then (yes)
|System|
:Write image, GraphML or Dot file (SI03.04), or copy to clipboard;
else (no)
|Planner|
endif
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/GraphManagement/ArrowGraphManagerViewModel.cs`, `VertexGraphManagerViewModel.cs`
- Implementation: `src/Zametek.Graphs.Avalonia/ViewModels/InteractiveGraphViewModel.cs` `SaveGraphImageWithModeCommand`, `ChangeEdgeRoutingModeCommand`
- Implementation: `src/Zametek.Graphs.Avalonia/Export/ImageExporter.cs` line 88 `WriteImageAsync`
- Doc note: SI03.04 names `SaveArrowGraphImageFileCommand` / `SaveVertexGraphImageFileCommand`; no view binds them. The context menu uses `SaveGraphImageWithModeCommand` (Vector or High-Fidelity).
- Export from zpp ignores the saved node positions; the desktop keeps them (`docs/TODO.md` line 847).
- Holding the mouse button on a node rings it, keeps its neighbours visible, dims the rest and highlights its edges; releasing clears it.
- A graph copy is a PNG (Vector at 2x or High Fidelity), put on the clipboard as native bitmap and as raw `image/png`; on failure an error suggests Save As.

## Acceptance

[[AC-19 Inspect Arrow and Vertex Graphs]] (9 scenarios, 9 with a test)
