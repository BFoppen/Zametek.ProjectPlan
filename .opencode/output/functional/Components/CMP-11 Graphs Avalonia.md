---
id: CMP-11
name: Graphs Avalonia
kind: library
path: src/Zametek.Graphs.Avalonia
---
# CMP-11 Graphs Avalonia

Overview: [[COMPONENTS]].

## Responsibility
Reusable Avalonia control library for interactive directed graphs (activity-on-arrow and activity-on-vertex): drag, select/highlight, tooltips, pan/zoom, MSAGL auto-layout and edge routing. Exports PNG, JPEG, PDF, SVG images and GraphML / GraphViz data. The app plugs in its domain graph, settings and dialogs through `IGraphHost`; the library owns view-model, layout and UI.

## Parts
| Part | Responsibility | Serves |
|---|---|---|
| Abstractions/ | Seams: host, interactive graph, layout engine, serializer, dispatcher, edge router, image provider | [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] |
| Configuration/ | Graph configuration presets, appearance, routing mode, export mode/style, font style | [[UC19 Inspect Arrow and Vertex Graphs\|UC19]], [[SI03.04.ChartAndGraphExport\|SI03.04]] |
| Controls/ | InteractiveGraphView control, node drag behaviour, converters | [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] |
| Export/ | Image export PNG/JPEG/PDF/SVG, file extensions, raster size limit | [[SI03.04.ChartAndGraphExport\|SI03.04]], [[SI02.04.OutputOptions\|SI02.04]], [[UC29 Generate Reports from Command Line\|UC29]] |
| Internal/ | Color, file stream, newline helpers | [[SI03.04.ChartAndGraphExport\|SI03.04]] |
| Models/ | Library-neutral diagram, layout, format, theme, dash style models | [[UC19 Inspect Arrow and Vertex Graphs\|UC19]], [[ENT-04 Activity\|ENT-04]], [[ENT-10 Activity Severity\|ENT-10]] |
| Rendering/ | Fonts (bundled Cascadia Mono), raster/vector renderers, MSAGL layout + SVG writer | [[UC19 Inspect Arrow and Vertex Graphs\|UC19]], [[SI03.04.ChartAndGraphExport\|SI03.04]] |
| Routing/ | Edge routing geometry, clash/port resolution, MSAGL interactive router | [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] |
| Serialization/ | GraphML (yEd schema) and GraphViz builders, GraphSerializer | [[SI03.04.ChartAndGraphExport\|SI03.04]], [[SI02.04.OutputOptions\|SI02.04]], [[UC29 Generate Reports from Command Line\|UC29]] |
| Threading/ | Avalonia UI-thread and inline dispatchers | [[UC19 Inspect Arrow and Vertex Graphs\|UC19]], [[UC29 Generate Reports from Command Line\|UC29]] |
| ViewModels/ | InteractiveGraphViewModel, node/edge view-models, node positions | [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] |
| Assets/Fonts/ | Cascadia Mono TTF + OFL licence (AvaloniaResource) | [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] |
| *.resx | Enum, menu, message texts | [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] |

## Dependencies
- Components: -
- External: AutomaticGraphLayout.Drawing 1.1.12; Avalonia 12.1.6; ReactiveUI.Avalonia 12.1.2; SkiaSharp.NativeAssets.Linux.NoDependencies 3.119.4; Svg.Skia 5.1.1 (held: 5.2+ needs SkiaSharp 4); System.Reactive 7.0.0; Xaml.Behaviors.Avalonia 12.0.7; Zametek.Utility 3.0.1

## Public interface
- IGraphHost: app services (theme, show-names setting, domain graph, save/error dialogs) the view-model needs
- IInteractiveGraph: contract the view draws against (implemented by InteractiveGraphViewModel)
- InteractiveGraphViewModel: commands `SaveGraphImageFileCommand`, `SaveGraphImageWithModeCommand`, `ChangeEdgeRoutingModeCommand`
- InteractiveGraphView: control, also `IGraphImageProvider` (neutral picture for save/clipboard)
- IGraphLayoutEngine / MsaglGraphLayoutEngine: `DiagramGraphModel` -> `GraphLayoutModel` or fixed-layout SVG
- IGraphSerializer / GraphSerializer: `BuildGraphMLData`, `BuildGraphVizData`
- IGraphDispatcher: AvaloniaGraphDispatcher (UI thread) / InlineGraphDispatcher (headless, CLI/server)
- IInteractiveEdgeRouter: async MSAGL edge routing
- models DiagramGraphModel, DiagramNodeModel, DiagramEdgeModel, GraphLayoutModel, GraphFileFormat, GraphTheme, GraphDashStyle
- config GraphConfiguration(s), GraphAppearance, GraphEdgeRoutingMode, GraphExportMode, GraphVectorExportStyle
- resx Graphs_Enums, Graphs_Menus, Graphs_Messages

## Serves
- Use cases: [[UC19 Inspect Arrow and Vertex Graphs|UC19]], [[UC29 Generate Reports from Command Line|UC29]]
- Integrations: [[SI03.04.ChartAndGraphExport|SI03.04]], [[SI02.04.OutputOptions|SI02.04]]
- Entities: [[ENT-04 Activity|ENT-04]], [[ENT-10 Activity Severity|ENT-10]]

## Tests
- test/Zametek.Graphs.Avalonia.Tests: headless tests of node drag, clipboard, empty/file export, raster size limits, file stream helper, clash resolver, port offsets, edge geometry, dispatch, color format, fonts, raster/vector renderers, MSAGL layout engine, GraphML/GraphViz serializer, XML text escaping
- test/Zametek.Graphs.Avalonia.TestApp: WinExe demo app with default and bespoke arrow/vertex graph tabs (DemoGraphHost, SampleGraphs)

## Source
- `src/Zametek.Graphs.Avalonia/Zametek.Graphs.Avalonia.csproj:12-36`
- `src/Zametek.Graphs.Avalonia/README.md:3-12`
- `src/Zametek.Graphs.Avalonia/Abstractions/IGraphHost.cs:11`
- `src/Zametek.Graphs.Avalonia/Abstractions/IInteractiveGraph.cs:10`
- `src/Zametek.Graphs.Avalonia/Abstractions/IGraphLayoutEngine.cs:10`
- `src/Zametek.Graphs.Avalonia/Abstractions/IGraphSerializer.cs:7-9`
- `src/Zametek.Graphs.Avalonia/Abstractions/IGraphDispatcher.cs:9`
- `src/Zametek.Graphs.Avalonia/Abstractions/IInteractiveEdgeRouter.cs:12`
- `src/Zametek.Graphs.Avalonia/Abstractions/IGraphImageProvider.cs:11`
- `src/Zametek.Graphs.Avalonia/ViewModels/InteractiveGraphViewModel.cs:19-20,216-222`
- `src/Zametek.Graphs.Avalonia/Controls/InteractiveGraphView.axaml.cs:20-21:InteractiveGraphView`
- `src/Zametek.Graphs.Avalonia/Export/ImageExporter.cs:88:WriteImageAsync`
- `src/Zametek.Graphs.Avalonia/Serialization/GraphSerializer.cs:15,31`
- `src/Zametek.Graphs.Avalonia/Rendering/Msagl/MsaglGraphLayoutEngine.cs:33,40`
- `src/Zametek.Shell.ProjectPlan/CompositionRoot.cs:84-94`
- `src/Zametek.Engine.ProjectPlan/ServiceCollectionExtensions.cs:29-30`
- `src/Zametek.ViewModel.ProjectPlan/Zametek.ViewModel.ProjectPlan.csproj (ProjectReference Graphs.Avalonia)`

## Notes
- Doc note: UC19 Inspect Arrow and Vertex Graphs.md:56 says SI03.04 names `SaveArrowGraphImageFileCommand`/`SaveVertexGraphImageFileCommand`; view binds `SaveGraphImageWithModeCommand` (already noted there).
