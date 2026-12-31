# AC-23 Record Activity Progress

Acceptance criteria of [[UC23 Record Activity Progress|UC23]]. Overview: [[ACCEPTANCE]].

## AC-23.01 Store progress for a day

| Field | Value |
|---|---|
| Kind | main |
| Given | plan loaded, activity 1, tracker index 0 |
| When | Planner types 40 in day cell offset 3 and commits the row |
| Then | activity tracker {Time 3, ActivityId 1, PercentageComplete 40} stored; scenario marked updated; plan recompiled; the Progress series is rebuilt |
| Rules | [[Limits#BR-152 Progress Percentage Range\|BR-152]], [[Constraints#BR-156 One Tracker Per Day\|BR-156]], [[State#BR-169 Tracker Edit Triggers Recompile\|BR-169]] |
| Evidence | no test |
| Channel | UI |

## AC-23.02 Zero or empty removes the tracker

| Field | Value |
|---|---|
| Kind | alternative |
| Given | activity has a tracker of 10 % on day 0 |
| When | Planner sets the day 0 cell to 0 or clears it |
| Then | tracker for day 0 removed (only values > 0 are stored, ActivityTrackerSetViewModel.cs:76-96) |
| Rules | [[Derivations#BR-154 Zero Progress Removes Tracker\|BR-154]] |
| Evidence | no test |
| Channel | UI |

## AC-23.03 Excel import drops zero progress

| Field | Value |
|---|---|
| Kind | alternative |
| Given | ActivityTracker sheet, activity 1 has 25 at day 0, 50 at day 2, "75" at day 3; activity 2 has 100 at day 1 and 0 at day 2 |
| When | workbook is imported |
| Then | activity 1 trackers (0,25),(2,50),(3,75); activity 2 only (1,100) |
| Rules | [[Derivations#BR-154 Zero Progress Removes Tracker\|BR-154]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/XlsxScenarioImportContractTests.cs:1064:Import_Given_ATrackerSheet_Then_EachPercentageAboveZeroIsATrackerAtTheTimeOfItsColumn |
| Channel | UI |

## AC-23.04 Value above 100 is clamped

| Field | Value |
|---|---|
| Kind | edge |
| Given | progress grid in edit |
| When | Planner types 150 |
| Then | NumericUpDown clamps to 100 (Minimum 0, Maximum 100, DataGridProgressTrackingColumn.cs:75-76) |
| Rules | [[Limits#BR-152 Progress Percentage Range\|BR-152]] |
| Evidence | no test |
| Channel | UI |

## AC-23.05 Window follows the tracker index

| Field | Value |
|---|---|
| Kind | alternative |
| Given | activity 1 trackers day 0 = 10 %, day 3 = 40 %; 15 day cells |
| When | tracker index is set to 3 (pager or jump) |
| Then | first day cell shows 40 |
| Rules | [[Limits#BR-158 Tracking Window Of 15 Days\|BR-158]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityTrackerSetViewModelTests.cs:166:TrackerIndex_Given_NothingElse_Then_TheDaysFollowTheWindow; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityTrackerSetViewModelTests.cs:125:TrackerIndex_Given_ARequestWithNoCompilation_Then_TheDaysFollowTheWindow; test/Zametek.View.ProjectPlan.Tests/TrackingManagement/TrackerRevisionTests.cs:106:ProgressGrid_Given_ARemovalWithNoCompilation_Then_ItsCellsFollowTheWindow |
| Channel | UI |

## AC-23.06 Page index 0 or below

| Field | Value |
|---|---|
| Kind | edge |
| Given | progress tab open |
| When | Planner enters page 0 or a negative page |
| Then | tracker index becomes 0 (TrackingManagerViewModel.cs:180-196) |
| Rules | [[Limits#BR-158 Tracking Window Of 15 Days\|BR-158]] |
| Evidence | no test |
| Channel | UI |

## AC-23.07 Last tracker symbol

| Field | Value |
|---|---|
| Kind | alternative |
| Given | last tracker of the activity at day 7 / 3 / 5 / none; current index 5 |
| When | grid shows the jump button |
| Then | symbol Forwards / Backwards / InPlace / Nowhere |
| Rules | [[Derivations#BR-160 Last Tracker Is Highest Day\|BR-160]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/TrackerSearchHelperTests.cs:16:GetSearchSymbol_Given_LastAheadOfCurrent_Then_Forwards; test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/TrackerSearchHelperTests.cs:23:GetSearchSymbol_Given_LastBehindCurrent_Then_Backwards; test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/TrackerSearchHelperTests.cs:30:GetSearchSymbol_Given_LastAtCurrent_Then_InPlace; test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/TrackerSearchHelperTests.cs:9:GetSearchSymbol_Given_NoLastTrackerIndex_Then_Nowhere |
| Channel | UI |

## AC-23.08 Compile refreshes the day cells

| Field | Value |
|---|---|
| Kind | main |
| Given | activity tracker set subscribed |
| When | a compile runs (with or without a ReviseTrackers before it) |
| Then | the cells refresh exactly once; ReviseTrackers alone refreshes nothing |
| Rules | [[State#BR-169 Tracker Edit Triggers Recompile\|BR-169]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityTrackerSetViewModelTests.cs:71:RunCompile_Given_NoRequestBeforeIt_Then_TheDaysRefresh; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityTrackerSetViewModelTests.cs:89:RunCompile_Given_ARequestBeforeIt_Then_TheDaysRefreshOnce; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityTrackerSetViewModelTests.cs:107:ReviseTrackers_Given_NoCompilation_Then_TheDaysDoNotRefresh |
| Channel | UI |

## AC-23.09 Progress series values

| Field | Value |
|---|---|
| Kind | main |
| Given | A1 (dur 4, R1) trackers t0 25 %, t2 100 %; A2 (dur 6, R1+R2) t2 50 %; A3 (dur 2) none; total working time 18 |
| When | compile builds the tracking series |
| Then | Progress last value 10 (R1 7, R2 3) |
| Rules | [[Calculations#BR-163 Progress Series Calculation\|BR-163]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:238:BuildTrackingSeriesSet_GivenAllocatedResources_ThenFinalCumulativeValuesMatchHandComputedValues; test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:201:BuildTrackingSeriesSet_GivenAllocatedResources_ThenPerResourceProgressSumsBackToAggregate |
| Channel | all |

## AC-23.10 No activities

| Field | Value |
|---|---|
| Kind | edge |
| Given | plan has no activities |
| When | series are built |
| Then | Plan, Progress, Effort empty, total working time 0; the progress grid is disabled (HasActivities false) |
| Rules | [[Calculations#BR-163 Progress Series Calculation\|BR-163]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:742:BuildTrackingSeriesSet_GivenNoActivities_ThenAllSeriesAreEmpty |
| Channel | all |
