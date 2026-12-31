# AC-17 Review Resource Chart

Acceptance criteria of [[UC17 Review Resource Chart|UC17]]. Overview: [[ACCEPTANCE]].

## AC-17.01 Hidden resource dropped per schedule mode

| Field | Value |
|---|---|
| Kind | main |
| Given | compiled plan, resource hidden from charts |
| When | Schedule Mode = Combined / Scheduled / Unscheduled |
| Then | series Combined = "Resource 1", "Resource 4"; Scheduled = "Resource 1"; Unscheduled = "Resource 4"; Show Hidden on adds the hidden series |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/HiddenFromChartsChartTests.cs:130:ResourceChart_Given_EachScheduleMode_Then_AHiddenResourceHasNoSeries |
| Channel | UI |

## AC-17.02 Hidden activity days removed from a series

| Field | Value |
|---|---|
| Kind | alternative |
| Given | Display Style Block, Scheduled, resource 1 (type None) with hidden activities 4 (2 days) and 5 (10 days) |
| When | the chart is built with and without Show Hidden |
| Then | the shown series sums 2 x (2 + 10) more with Show Hidden on |
| Rules | [[Calculations#BR-144 Inter-Activity Allocation Span\|BR-144]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/HiddenFromChartsChartTests.cs:142:ResourceChart_Given_TheHiddenActivitiesOfResource1_Then_ItsSeriesHasNoneOfTheirDays; test/Zametek.ViewModel.ProjectPlan.Tests/Charts/HiddenFromChartsChartTests.cs:336:ResourceChart_Given_ADirectResourceWithOneShownActivity_Then_ItKeepsTheDaysBetweenItsActivities |
| Channel | UI |

## AC-17.03 Indirect resource per allocation mode

| Field | Value |
|---|---|
| Kind | alternative |
| Given | Indirect resource whose only activity 5 is hidden |
| When | Allocation Mode = Resource, Cost, Billing, Effort; then Activity |
| Then | Resource/Cost/Billing/Effort: series points unchanged by hiding; Activity (Combined or Unscheduled): no series for the resource |
| Rules | [[Calculations#BR-144 Inter-Activity Allocation Span\|BR-144]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/HiddenFromChartsChartTests.cs:367:ResourceChart_Given_AnIndirectResourceWhoseActivitiesAreAllHidden_Then_OutsideTheModeActivityItsSeriesDoesNotChange; test/Zametek.ViewModel.ProjectPlan.Tests/Charts/HiddenFromChartsChartTests.cs:385:ResourceChart_Given_AnIndirectResourceWhoseActivitiesAreAllHidden_Then_InTheModeActivityItHasNoSeries |
| Channel | UI |

## AC-17.04 All resources hidden

| Field | Value |
|---|---|
| Kind | edge |
| Given | 3 resources, all hidden |
| When | the chart is built |
| Then | no series; frame stays, resource axis ticks 0 and 1, top 1 |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ResourceChartManagement/ResourceChartTickTests.cs:22:BuildResourceChartPlotModel_Given_NoSeriesToShow_Then_TheTicksAre0And1 |
| Channel | UI |

## AC-17.05 Stacked headcount ticks

| Field | Value |
|---|---|
| Kind | edge |
| Given | 3 resources working on the same day |
| When | the chart is built |
| Then | resource axis ticks run 0 to 3, top has a tick |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ResourceChartManagement/ResourceChartTickTests.cs:47:BuildResourceChartPlotModel_Given_ThreeSeriesThatWorkOnTheSameDay_Then_TheTicksGoFrom0To3AndTheTopHasATick |
| Channel | UI |

## AC-17.06 Compilation errors give an empty chart

| Field | Value |
|---|---|
| Kind | error |
| Given | plan with compilation errors |
| When | the chart is built |
| Then | no plot model built (`ResourceChartManagerViewModel.cs:764:BuildResourceChartPlotModel` checks `!HasCompilationErrors`) |
| Rules | - |
| Evidence | no test |
| Channel | UI |

## AC-17.07 Save image of a chart never shown

| Field | Value |
|---|---|
| Kind | error |
| Given | resource chart with no on-screen size |
| When | Save As chart.png |
| Then | error Message_ChartHasNoSize; no file |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/ChartImageWithNoSizeTests.cs:36:SaveImage_Given_AChartWithNoSize_Then_AnErrorAndNoFile |
| Channel | UI |
