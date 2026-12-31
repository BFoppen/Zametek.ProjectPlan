# AC-18 Review Earned Value Chart

Acceptance criteria of [[UC18 Review Earned Value Chart|UC18]]. Overview: [[ACCEPTANCE]].

## AC-18.01 Per-resource series sum to the whole project

| Field | Value |
|---|---|
| Kind | main |
| Given | compiled plan with allocated resources R1, R2, R3 and progress / effort trackers |
| When | tracking series are built |
| Then | per-resource plan, progress, effort and total working time each sum back to the aggregate |
| Rules | [[Derivations#BR-161 Tracking Series Scope\|BR-161]], [[Calculations#BR-162 Plan Series Calculation\|BR-162]], [[Calculations#BR-163 Progress Series Calculation\|BR-163]], [[Calculations#BR-164 Effort Series Calculation\|BR-164]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:194:BuildTrackingSeriesSet_GivenAllocatedResources_ThenPerResourcePlanSumsBackToAggregate; test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:201:BuildTrackingSeriesSet_GivenAllocatedResources_ThenPerResourceProgressSumsBackToAggregate; test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:208:BuildTrackingSeriesSet_GivenAllocatedResources_ThenPerResourceEffortSumsBackToAggregate; test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:215:BuildTrackingSeriesSet_GivenAllocatedResources_ThenPerResourceTotalWorkingTimesSumToWholeProject |
| Channel | all |

## AC-18.02 Progress and effort projections

| Field | Value |
|---|---|
| Kind | main |
| Given | R1 progress points (1,1),(3,7) with plan 10; R2 (3,3) with plan 8; R3 no progress |
| When | projections are built |
| Then | R1 projected finish day 5 (value 10), R2 day 8 (value 8), R3 anchor only; R1 effort projection at day 6 = 6 x 15.4/36, R2 at day 8 = 1.6 |
| Rules | [[Calculations#BR-165 Progress Projection And Projected Finish\|BR-165]], [[Calculations#BR-166 Effort Projection\|BR-166]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:578:BuildTrackingSeriesSet_GivenAllocatedResources_ThenPerResourceProgressProjectionsMatchHandComputedValues; test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:599:BuildTrackingSeriesSet_GivenAllocatedResources_ThenPerResourceEffortProjectionsMatchHandComputedValues |
| Channel | all |

## AC-18.03 Projected finish out of bounds

| Field | Value |
|---|---|
| Kind | edge |
| Given | one activity 25 % done at day t; plan 8 or 16,384 days |
| When | projections are built (aggregate, per resource, combined) |
| Then | plan 8, t=16: finish 64; plan 8, t=32: no finish (> 10 x plan); plan 16,384, t=16,384: 65,536; t=32,768: no finish (> MaximumTimeValue) |
| Rules | [[Calculations#BR-165 Progress Projection And Projected Finish\|BR-165]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:352:BuildTrackingSeriesSet_GivenASlowProgress_Then_AProjectedFinishOnlyWithinTheBounds |
| Channel | all |

## AC-18.04 Combine selected resources

| Field | Value |
|---|---|
| Kind | alternative |
| Given | resources R1 (total 10) and R2 (total 8) selected, Combine on |
| When | series are combined |
| Then | total 18, plan 16 at day 6 and 18 at the end, progress finish day 6, effort projection 4.56 at day 8; R1 alone tops out at 100 % of own plan |
| Rules | [[Derivations#BR-167 Resource Series Grouping And Scale\|BR-167]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:680:CombineResourceTrackingSeries_GivenTwoResources_ThenMatchesHandComputedValues; test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:659:CombineResourceTrackingSeries_GivenSingleResource_ThenIsSelfContained; test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:634:CombineResourceTrackingSeries_GivenAllResources_ThenMatchesAggregateSeries |
| Channel | UI |

## AC-18.05 No activities, no working time or no resources

| Field | Value |
|---|---|
| Kind | edge |
| Given | (a) no activities; (b) only milestones or no allocation, with trackers; (c) resources disabled |
| When | tracking series are built |
| Then | (a) all series empty, total 0; (b) every percentage 0 (no NaN / Infinity); (c) effort series empty, plan and progress still per resource |
| Rules | [[Derivations#BR-161 Tracking Series Scope\|BR-161]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:742:BuildTrackingSeriesSet_GivenNoActivities_ThenAllSeriesAreEmpty; test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:402:BuildTrackingSeriesSet_GivenNoWorkingTimeAndTrackers_Then_EachPercentageIsZero; test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:770:BuildTrackingSeriesSet_GivenHasResourcesFalse_ThenEffortSeriesAreEmptyButPlanAndProgressAreStillBrokenDown |
| Channel | all |

## AC-18.06 Several series groups suppress projections

| Field | Value |
|---|---|
| Kind | edge |
| Given | Combine off, two resources selected, Show Projections on |
| When | the chart is plotted |
| Then | no projections or milestones (`EarnedValueChartManagerViewModel.cs:366` showProjections only when groups <= 1) |
| Rules | [[Derivations#BR-167 Resource Series Grouping And Scale\|BR-167]] |
| Evidence | no test |
| Channel | UI |

## AC-18.07 Resource filter kept

| Field | Value |
|---|---|
| Kind | alternative |
| Given | resource filter set in the scenario or by the user |
| When | filter changes or scenario loads |
| Then | last filter applied; ids not in the plan kept in the persisted filter |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/EarnedValueChartManagement/EarnedValueResourceSelectorViewModelTests.cs:64:SetValues_Given_TwoFiltersOneAfterTheOther_Then_TheLastIsApplied; test/Zametek.ViewModel.ProjectPlan.Tests/EarnedValueChartManagement/EarnedValueResourceSelectorViewModelTests.cs:149:SetValues_Given_AnIdThatThePlanDoesNotHave_Then_ThePersistedFilterKeepsIt; test/Zametek.ViewModel.ProjectPlan.Tests/EarnedValueChartManagement/EarnedValueResourceSelectorViewModelTests.cs:265:ProcessProjectScenario_Given_AFilterInTheScenario_Then_TheSelectorHasIt |
| Channel | UI |

## AC-18.08 Save image of a chart never shown

| Field | Value |
|---|---|
| Kind | error |
| Given | earned value chart with no on-screen size |
| When | Save As chart.png |
| Then | error Message_ChartHasNoSize; no file |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/ChartImageWithNoSizeTests.cs:36:SaveImage_Given_AChartWithNoSize_Then_AnErrorAndNoFile |
| Channel | UI |
