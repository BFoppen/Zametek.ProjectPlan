# AC-20 Review Project and Resource Metrics

Acceptance criteria of [[UC20 Review Project and Resource Metrics|UC20]]. Overview: [[ACCEPTANCE]].

## AC-20.01 Compiled plan shows network metrics

| Field | Value |
|---|---|
| Kind | main |
| Given | a compiled plan of 3 activities in a chain (1 > 2 > 3), start 0, finish 10, no compile errors |
| When | the compile cascade builds the network metrics shown in the Metrics dock |
| Then | Duration = 10, Duration man-months = 12 x 10 / 365, cyclomatic complexity has a value |
| Rules | [[Calculations#BR-122 Network Metrics\|BR-122]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/MetricCalculationServiceTests.cs:223:BuildNetworkMetrics_Given_AChain_Then_ReportsDurationAndManMonths |
| Channel | UI |

## AC-20.02 Headcount peak, average and ratio

| Field | Value |
|---|---|
| Kind | main |
| Given | 3 resources over 4 days with headcount 1, 2, 3, 1 |
| When | the compile builds the headcount metrics |
| Then | Peak headcount = 3, average = 1.75, peak-to-average = 3 / 1.75; the Metrics dock shows the headcount of the resource series |
| Rules | [[Calculations#BR-121 Headcount Metrics\|BR-121]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/MetricCalculationServiceTests.cs:736:BuildHeadcountMetrics_Given_ThreeResources_Then_ThePeakTheAverageAndTheirRatio; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelMetricsTests.cs:115:BuildFinancialMetrics_Given_ThePlan_Then_TheHeadcountIsThatOfItsResourceSeries |
| Channel | UI |

## AC-20.03 Risk metrics from slack

| Field | Value |
|---|---|
| Kind | main |
| Given | activities with total slack 0, 0 and 10 |
| When | the compile builds the risk metrics |
| Then | activity risk = 1 - 10/30 = 0.667; activities marked "has no risk" are left out of every risk metric |
| Rules | [[Calculations#BR-115 Activity Risk\|BR-115]], [[Constraints#BR-116 Risk Metric Scope\|BR-116]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MetricManagement/MetricsHelperTests.cs:77:CalculateActivityRisk_Given_MixedSlack_Then_ReturnsExpectedRatio; test/Zametek.ViewModel.ProjectPlan.Tests/Services/MetricCalculationServiceTests.cs:428:BuildRiskMetrics_Given_AnActivityWithNoRisk_Then_ItIsLeftOutOfEveryMetric |
| Channel | UI |

## AC-20.04 Criticality and Fibonacci risk of an all-critical plan

| Field | Value |
|---|---|
| Kind | edge |
| Given | every activity has slack 0 (all in the most critical band), or there are no activities to assess |
| When | the compile builds the risk metrics |
| Then | criticality risk and Fibonacci risk = 1.0; an empty activity list gives 1.0 for all 7 risk values |
| Rules | [[Calculations#BR-114 Criticality And Fibonacci Risk\|BR-114]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MetricManagement/MetricsHelperTests.cs:150:CalculateCriticalityRisk_Given_AllCriticalActivities_Then_ReturnsOne; test/Zametek.ViewModel.ProjectPlan.Tests/MetricManagement/MetricsHelperTests.cs:185:CalculateFibonacciRisk_Given_AllCriticalActivities_Then_ReturnsOne; test/Zametek.ViewModel.ProjectPlan.Tests/MetricManagement/MetricsHelperTests.cs:450:CalculateProjectRisks_Given_EmptyActivities_Then_ReturnsAllOnes |
| Channel | UI |

## AC-20.05 Cost, billing and effort buckets per resource

| Field | Value |
|---|---|
| Kind | main |
| Given | a resource with inter-activity allocation None, unit cost 5, fixed cost 1, cost allocated on 1 day between activities |
| When | the compile builds the financial metrics |
| Then | cost Direct = 0, Indirect = 0, Other = 6, Total = 6; project totals are the sums over the resources; project efficiency is the ratio of the sums |
| Rules | [[Calculations#BR-117 Financial Allocation Buckets\|BR-117]], [[Calculations#BR-118 Metric Totals Are Sums\|BR-118]], [[Calculations#BR-145 Cost Billing Effort Buckets\|BR-145]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MetricManagement/ResourceMetricsHelperTests.cs:153:CalculateResourceCosts_Given_NoneInterActivityAllocation_Then_InterActivityAndFixedLandInOther; test/Zametek.ViewModel.ProjectPlan.Tests/Services/MetricCalculationServiceTests.cs:883:BuildFinancialMetrics_Given_SeveralSeries_Then_TheProjectTotalsAreTheSumOfTheParts; test/Zametek.ViewModel.ProjectPlan.Tests/MetricManagement/ResourceMetricsHelperTests.cs:331:SumResourceEfforts_Given_ResourcesWithDifferentEfficiencies_Then_EfficiencyIsRatioOfSumsNotSumOfRatios |
| Channel | UI |

## AC-20.06 Margin values and special cases

| Field | Value |
|---|---|
| Kind | edge |
| Given | cost 80 and billing 100; cost empty and billing 100; cost 80 and billing 0 |
| When | the compile calculates the margin |
| Then | margin = 0.2; margin = 1.0 (100 %); margin = empty |
| Rules | [[Calculations#BR-119 Margin Calculation\|BR-119]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MetricManagement/MetricsHelperTests.cs:432:CalculateMargin_Given_PositiveCostAndBilling_Then_ReturnsRatio; test/Zametek.ViewModel.ProjectPlan.Tests/MetricManagement/MetricsHelperTests.cs:425:CalculateMargin_Given_CostNullAndPositiveBilling_Then_ReturnsOne; test/Zametek.ViewModel.ProjectPlan.Tests/MetricManagement/MetricsHelperTests.cs:439:CalculateMargin_Given_NonZeroAbsAndZeroBilling_Then_ReturnsNull |
| Channel | UI |

## AC-20.07 Compile errors leave metrics empty

| Field | Value |
|---|---|
| Kind | edge |
| Given | a plan that compiles with errors, or has no activities / no resource series |
| When | the compile builds the metrics |
| Then | network, risk, headcount, cost, billing, margin, effort values are empty and the Resource Metrics list is empty |
| Rules | [[Constraints#BR-116 Risk Metric Scope\|BR-116]], [[Calculations#BR-121 Headcount Metrics\|BR-121]], [[Calculations#BR-122 Network Metrics\|BR-122]], [[Constraints#BR-123 Financial Metrics Need Clean Compile\|BR-123]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/MetricCalculationServiceTests.cs:209:BuildNetworkMetrics_Given_CompilationErrors_Then_EverythingIsNull; test/Zametek.ViewModel.ProjectPlan.Tests/Services/MetricCalculationServiceTests.cs:507:BuildRiskMetrics_Given_CompilationErrors_Then_EverythingIsNull; test/Zametek.ViewModel.ProjectPlan.Tests/Services/MetricCalculationServiceTests.cs:785:BuildHeadcountMetrics_Given_CompilationErrors_Then_NoValues; test/Zametek.ViewModel.ProjectPlan.Tests/Services/MetricCalculationServiceTests.cs:820:BuildFinancialMetrics_Given_CompilationErrors_Then_EverythingIsDefault |
| Channel | UI |

## AC-20.08 Resource rows order and spare resource

| Field | Value |
|---|---|
| Kind | edge |
| Given | resource series One (display order 0), Two and Three (display order 2), and a spare series id 0 |
| When | the compile builds the per-resource metrics |
| Then | rows listed Three, Two, One, Spare; the spare row has no resource id |
| Rules | [[Constraints#BR-123 Financial Metrics Need Clean Compile\|BR-123]], [[Derivations#BR-146 Unmatched Schedule Uses Default Rates\|BR-146]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/MetricCalculationServiceTests.cs:862:BuildFinancialMetrics_Given_SeveralSeries_Then_ListedInDisplayOrderThenIdDescending |
| Channel | UI |

## AC-20.09 Metrics from the project file shown as-is

| Field | Value |
|---|---|
| Kind | alternative |
| Given | a project file whose stored metrics differ from what the compile gives |
| When | the scenario opens |
| Then | the dock shows the file value of that metric; a file from before the headcount gets the compiled headcount |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelMetricsTests.cs:50:ProcessProjectScenario_Given_AFileMetricThatDiffers_Then_OnlyThatMetricIsRaisedOnceMoreAndHoldsTheFileValue; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelMetricsTests.cs:94:ProcessProjectScenario_Given_AFileFromBeforeTheHeadcount_Then_TheHeadcountIsTheOneThatTheCompilationGives |
| Channel | UI |

## AC-20.10 Hide cost or billing hides blocks and copy rows

| Field | Value |
|---|---|
| Kind | alternative |
| Given | display setting Hide cost or Hide billing on |
| When | the Planner opens Metrics / Resource Metrics and clicks Copy Table |
| Then | the cost (billing) block and the Margin block are hidden (HideMargin = HideCost or HideBilling); the cost (billing) columns are hidden; the copied tab-separated table (Metric, Value for Metrics; visible columns for Resource Metrics) leaves those rows / columns out |
| Rules | - |
| Evidence | no test |
| Channel | UI |
