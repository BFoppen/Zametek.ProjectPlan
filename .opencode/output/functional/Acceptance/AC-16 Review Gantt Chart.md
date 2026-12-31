# AC-16 Review Gantt Chart

Acceptance criteria of [[UC16 Review Gantt Chart|UC16]]. Overview: [[ACCEPTANCE]].

## AC-16.01 Hidden activities get no bar

| Field | Value |
|---|---|
| Kind | main |
| Given | compiled plan, activities 2, 4, 5 hidden from charts, Group By None |
| When | the Gantt chart is built |
| Then | bars only for activities 1, 3, 6; with Show Hidden on, bars for 1-6 in every Group By mode |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/HiddenFromChartsChartTests.cs:47:Gantt_Given_NoGroups_Then_EachHiddenActivityHasNoBar; test/Zametek.ViewModel.ProjectPlan.Tests/Charts/HiddenFromChartsChartTests.cs:87:Gantt_Given_ShowHidden_Then_EachActivityHasABar |
| Channel | UI |

## AC-16.02 Group by resource or work stream

| Field | Value |
|---|---|
| Kind | alternative |
| Given | compiled plan with resource 1 shown and one resource hidden; work stream AA shown, one hidden |
| When | Group By = Resource, or Group By = WorkStream |
| Then | Resource: one group "Resource 1", its mark runs from the first start to the last finish of its shown activities; WorkStream: groups "AA" and the default work stream; the hidden group is gone |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/HiddenFromChartsChartTests.cs:55:Gantt_Given_GroupsOfResources_Then_TheGroupOfTheHiddenResourceGoesAndItsMarkIsOfTheShownActivities; test/Zametek.ViewModel.ProjectPlan.Tests/Charts/HiddenFromChartsChartTests.cs:73:Gantt_Given_GroupsOfWorkStreams_Then_TheGroupOfTheHiddenWorkStreamGoesAndAnActivityAlsoInAShownOneStays |
| Channel | UI |

## AC-16.03 Milestone arrow

| Field | Value |
|---|---|
| Kind | alternative |
| Given | Show Milestones on, milestone 8 shown, another milestone hidden |
| When | the Gantt chart is built |
| Then | one milestone arrow, annotated "Milestone 8 (8)"; the hidden milestone has none |
| Rules | [[Derivations#BR-085 Milestone Is Zero Duration\|BR-085]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/HiddenFromChartsChartTests.cs:96:Gantt_Given_AHiddenMilestone_Then_ItHasNoArrow |
| Channel | UI |

## AC-16.04 Shift+drag sets the duration

| Field | Value |
|---|---|
| Kind | main |
| Given | activity with O=4, ML=10, P=16 (duration 10), scenario not updated |
| When | Shift+drag of the bar end asks for 13 days (SetActivityDuration(id, 13)) |
| Then | duration 13, O/ML/P = 7/13/19, scenario marked updated (a recompile follows) |
| Rules | [[Calculations#BR-082 Gantt Drag Shifts All Estimates\|BR-082]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:458:SetActivityDuration_Given_AnActivityWithEstimates_Then_MovesThemAllAndTheDurationIsTheOneAskedFor; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:346:SetActivityDuration_Given_AnActivityWithNoEstimates_Then_IsTheDurationOfTheActivity |
| Channel | UI |

## AC-16.05 Drag stops at the shortest duration

| Field | Value |
|---|---|
| Kind | edge |
| Given | activity with O=4, ML=10, P=16; an activity with no own estimates |
| When | the bar is built, and a drag asks for 2 days |
| Then | bar MinimumDuration = 6 (where O reaches 0), with no own estimates MinimumDuration = 1; asking 2 gives duration 6 and O/ML/P = 0/6/12 |
| Rules | [[Limits#BR-083 Shortest Drag Duration\|BR-083]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/GanttChartManagement/GanttChartDragTests.cs:20:BuildGanttChartPlotModel_Given_AnActivityWithEstimates_Then_ItsBarSaysWhereTheShortestDragEnds; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:480:SetActivityDuration_Given_ADurationShorterThanTheEstimatesAllow_Then_TheActivityHasTheShortest |
| Channel | UI |

## AC-16.06 Drag cancelled by lost capture

| Field | Value |
|---|---|
| Kind | error |
| Given | Shift+drag in progress, bar end moved 40 px |
| When | the window loses pointer capture (as Alt+Tab), no release |
| Then | bar back at its start value, activity duration unchanged, axis limits unchanged |
| Rules | [[State#BR-084 Gantt Drag Cancel\|BR-084]] |
| Evidence | test/Zametek.View.ProjectPlan.Tests/GanttChartManagement/GanttChartManagerViewTests.cs:32:ShiftDrag_Given_TheCaptureGoesDuringTheDrag_Then_TheBarGoesBackAndThePlanAndTheChartDoNotChange |
| Channel | UI |

## AC-16.07 Save image of a chart never shown

| Field | Value |
|---|---|
| Kind | error |
| Given | Gantt chart with no on-screen size |
| When | Save As with a .png file name |
| Then | error "The chart has no size yet, because the screen has not shown it. Show the chart, and then save its image again."; no file written |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/ChartImageWithNoSizeTests.cs:36:SaveImage_Given_AChartWithNoSize_Then_AnErrorAndNoFile |
| Channel | UI |

## AC-16.08 Annotation style

| Field | Value |
|---|---|
| Kind | alternative |
| Given | compiled plan |
| When | Annotation Style = None, Plain or Color (`src/Zametek.Common.ProjectPlan/Other/AnnotationStyle.cs`) |
| Then | setting stored, chart rebuilt; error dialog on exception (`GanttChartManagerViewModel.cs:1500:ChangeAnnotationStyleAsync`) |
| Rules | - |
| Evidence | no test |
| Channel | UI |
