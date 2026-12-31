# AC-19 Inspect Arrow and Vertex Graphs

Acceptance criteria of [[UC19 Inspect Arrow and Vertex Graphs|UC19]]. Overview: [[ACCEPTANCE]].

## AC-19.01 Drag a node

| Field | Value |
|---|---|
| Kind | main |
| Given | node at (10, 10), 40 x 40 |
| When | mouse down at (20, 20), move to (50, 60), release |
| Then | node at (40, 50) |
| Rules | - |
| Evidence | test/Zametek.Graphs.Avalonia.Tests/Controls/GraphNodeDragBehaviorTests.cs:52:A_drag_that_ends_with_a_release_keeps_the_new_place |
| Channel | UI |

## AC-19.02 Drag cancelled by lost capture

| Field | Value |
|---|---|
| Kind | error |
| Given | node drag in progress (node X 40 after move) |
| When | pointer capture lost, no release, mouse moves on |
| Then | node back at (10, 10), does not follow the pointer |
| Rules | - |
| Evidence | test/Zametek.Graphs.Avalonia.Tests/Controls/GraphNodeDragBehaviorTests.cs:26:A_drag_that_loses_the_pointer_capture_stops_and_puts_the_node_back |
| Channel | UI |

## AC-19.03 Layout stored in the scenario

| Field | Value |
|---|---|
| Kind | main |
| Given | arrow layout nodes (-1: 12.5, -34), (-2: 100, 200); vertex node (1: 5, 6) |
| When | project saved and loaded |
| Then | same node ids and positions |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Files/SerializationRoundTripTests.cs:382:RoundTrip_Preserves_ArrowGraphLayout; test/Zametek.ViewModel.ProjectPlan.Tests/Files/SerializationRoundTripTests.cs:399:RoundTrip_Preserves_VertexGraphLayout |
| Channel | UI |

## AC-19.04 Change edge routing

| Field | Value |
|---|---|
| Kind | alternative |
| Given | arrow or vertex graph loaded with Rectilinear |
| When | ChangeEdgeRoutingModeCommand(StraightLine) |
| Then | scenario setting StraightLine, scenario marked updated; each scenario keeps its own mode |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/GraphManagement/GraphManagerEdgeRoutingModeTests.cs:84:ChangeEdgeRoutingModeCommand_Then_TheSettingHasTheModeAndTheScenarioIsUpdated; test/Zametek.View.ProjectPlan.Tests/GraphManagement/GraphRoutingModeTests.cs:65:Load_Given_AChoiceOfTheUserOnOneScenario_Then_EachScenarioKeepsItsOwnModes; test/Zametek.Graphs.Avalonia.Tests/Interactive/InteractiveGraphDispatchTests.cs:339:ChangeEdgeRoutingModeCommand_Then_TheEdgesHaveTheModeAndTheEventIsRaisedOnce |
| Channel | UI |

## AC-19.05 Compilation errors give empty graphs

| Field | Value |
|---|---|
| Kind | error |
| Given | activities 1 and 2 depend on each other (cycle) |
| When | scenario processed / graphs built; fixed-layout export asked |
| Then | arrow and vertex graphs empty; fixed-layout write fails with Message_GraphHasCompilationErrors, nothing written |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelOutputTests.cs:33:ProcessProjectScenario_Given_APlanWithCompilationErrors_Then_ItsGraphsAreEmpty; test/Zametek.Graphs.Avalonia.Tests/Export/EmptyGraphExportTests.cs:90:WriteImageAsync_Given_AFixedLayoutOfAHostWithCompilationErrors_Then_FailsAndWritesNothing |
| Channel | UI |

## AC-19.06 Vertex graph draws resource dependencies

| Field | Value |
|---|---|
| Kind | alternative |
| Given | plan with a resource dependency |
| When | vertex graph built |
| Then | the resource dependency drawn as a link; node times = compiled times |
| Rules | [[Calculations#BR-071 Display Graph And Complexity Use Reduced Links\|BR-071]], [[Calculations#BR-051 Slack And Critical Path\|BR-051]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/GraphCompilationServiceTests.cs:223:BuildVertexGraph_Given_AResourceDependency_Then_TheGraphDrawsItAsALink; test/Zametek.ViewModel.ProjectPlan.Tests/Services/GraphCompilationServiceTests.cs:184:BuildVertexGraph_Given_APlanThatASecondScheduleMakesLonger_Then_TheNodesHaveTheTimesOfTheCompilation |
| Channel | UI |

## AC-19.07 Save graph in a format

| Field | Value |
|---|---|
| Kind | alternative |
| Given | graph with nodes |
| When | Save As .jpg / .png / .pdf / .svg / .graphml; or .gif |
| Then | file starts with the format signature (JPEG FF D8 FF, PNG 89 50 4E 47, PDF 25 50 44 46, SVG "<svg"); GraphML by extension; .gif refused with Message_UnableToSaveFile |
| Rules | - |
| Evidence | test/Zametek.Graphs.Avalonia.Tests/Export/GraphFileExportTests.cs:40:A_picture_is_written_in_the_format_asked_for_and_the_stream_left_open; test/Zametek.Graphs.Avalonia.Tests/Export/GraphFileExportTests.cs:48:A_picture_is_written_as_SVG_and_the_stream_left_open; test/Zametek.Graphs.Avalonia.Tests/Export/GraphFileExportTests.cs:22:A_file_extension_names_its_format; test/Zametek.Graphs.Avalonia.Tests/Export/GraphFileExportTests.cs:28:An_unknown_file_extension_is_refused |
| Channel | UI |

## AC-19.08 Empty graph cannot be saved or copied

| Field | Value |
|---|---|
| Kind | edge |
| Given | graph with no nodes |
| When | Save As or Copy Image |
| Then | save commands disabled, context menu hides Copy Image / Save As; write fails with Message_GraphHasNoImage, nothing written; empty image not put on clipboard; copy-failed message says "Use Save As instead" |
| Rules | - |
| Evidence | test/Zametek.Graphs.Avalonia.Tests/Export/EmptyGraphExportTests.cs:137:HasNodes_Given_AGraphWithNoNodes_Then_IsFalseAndTheSaveCommandsCannotRun; test/Zametek.Graphs.Avalonia.Tests/Export/EmptyGraphExportTests.cs:200:ContextMenu_Given_AGraph_Then_OffersCopyImageAndSaveAsOnlyWhileItHasNodes; test/Zametek.Graphs.Avalonia.Tests/Export/EmptyGraphExportTests.cs:54:WriteImageAsync_Given_AGraphWithNoNodes_Then_FailsAndWritesNothing; test/Zametek.Graphs.Avalonia.Tests/Controls/InteractiveGraphViewClipboardTests.cs:21:An_empty_image_is_not_put_on_the_clipboard; test/Zametek.Graphs.Avalonia.Tests/Export/EmptyGraphExportTests.cs:41:Message_ClipboardCopyFailed_Then_NamesTheMenuItemThatSavesTheImage |
| Channel | UI |

## AC-19.09 Large image scaled down

| Field | Value |
|---|---|
| Kind | edge |
| Given | picture over the image size limit |
| When | image written at scale 2 |
| Then | drawn at a smaller scale that fits; a picture that fits keeps scale 2 |
| Rules | - |
| Evidence | test/Zametek.Graphs.Avalonia.Tests/Export/ImageSizeLimitTests.cs:34:A_picture_over_the_limit_is_drawn_at_a_scale_that_fits; test/Zametek.Graphs.Avalonia.Tests/Export/ImageSizeLimitTests.cs:20:A_picture_that_fits_keeps_the_scale_of_2 |
| Channel | UI |
