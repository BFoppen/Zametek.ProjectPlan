# AC-27 Compare Tracked Scenarios

Acceptance criteria of [[UC27 Compare Tracked Scenarios|UC27]]. Overview: [[ACCEPTANCE]].

## AC-27.01 Build tracked metrics

| Field | Value |
|---|---|
| Kind | main |
| Given | tracked scenarios Alpha (current) and Beta; nested node under folder "One" |
| When | a tracked flag, node name, update flag or core metrics change (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2683-2726) |
| Then | TrackedMetricsSet holds every tracked non-folder node with a scenario, path "One > Name"; current scenario gets live core metrics, others their stored metrics (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1891-1929) |
| Rules | [[Derivations#BR-106 Tracked Metrics Source\|BR-106]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerNodeCycleTests.cs:43:ProcessProject_Given_TwoFoldersThatAreTheParentOfEachOther_Then_OneIsAtTheTopAndThePathHasAnEnd; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerNodeCycleTests.cs:25:ProcessProject_Given_ATrackedNodeThatIsItsOwnParent_Then_ItIsAtTheTopAndItsPathHasAnEnd (live-vs-stored metrics: no test) |
| Channel | UI |

## AC-27.02 Choose axes and fits

| Field | Value |
|---|---|
| Kind | main |
| Given | X = NetworkDuration, Y2 = CostsTotal, fit Power, absolute on |
| When | chart data built |
| Then | data XMetric NetworkDuration, Y1 null, Y2 (CostsTotal, Power, absolute true); with no tracked scenarios Y2 points empty; before axes set data is null |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ScenarioChartManagement/ScenarioChartManagerViewModelTests.cs:67:BuildScenarioChartData_Given_TheSettingsOfThePlan_Then_TheDataHasTheirAxesAndFits |
| Channel | UI |

## AC-27.03 Empty chart

| Field | Value |
|---|---|
| Kind | edge |
| Given | no tracked metrics, or X = None, or Y1 and Y2 both None, or compile errors |
| When | chart built |
| Then | empty plot, no formulas (src/Zametek.ViewModel.ProjectPlan/ScenarioChartManagement/ScenarioChartManagerViewModel.cs:304-309, 984-1008); chart data null with compile errors (src/Zametek.ViewModel.ProjectPlan/ScenarioChartManagement/ScenarioChartManagerViewModel.cs:958-961) |
| Rules | - |
| Evidence | no test |
| Channel | UI |

## AC-27.04 Too few distinct X values for fit

| Field | Value |
|---|---|
| Kind | edge |
| Given | fit with p parameters (Logarithmic/Power 2, Poly2 3, Poly3 4, Poly4 5) and only p-1 distinct X values |
| When | fit or derivative built |
| Then | no formula, no curve; with p distinct X: formula and one curve |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ScenarioChartManagement/ScenarioChartCurveFitTests.cs:52:BuildCurveFit_Given_TooFewDifferentXValues_Then_NoFormulaAndNoCurve; test/Zametek.ViewModel.ProjectPlan.Tests/ScenarioChartManagement/ScenarioChartCurveFitTests.cs:66:BuildCurveFitDerivative_Given_TooFewDifferentXValues_Then_NoFormulaAndNoCurve; test/Zametek.ViewModel.ProjectPlan.Tests/ScenarioChartManagement/ScenarioChartCurveFitTests.cs:76:BuildCurveFit_Given_EnoughDifferentXValues_Then_AFormulaAndACurve; test/Zametek.ViewModel.ProjectPlan.Tests/ScenarioChartManagement/ScenarioChartFormulaTests.cs:46:BuildCurveFit_Given_AFit_Then_TheFormulaIsAsBefore |
| Channel | UI |

## AC-27.05 Missing metric counts as 0

| Field | Value |
|---|---|
| Kind | edge |
| Given | metrics without headcount |
| When | Y metric HeadcountPeakToAverageRatio read |
| Then | value 0.0; with headcount (4, 2.5, 1.6) values read as is |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ScenarioChartManagement/ScenarioChartTrackedMetricsTests.cs:47:GetMetricFunction_Given_NoHeadcount_Then_Zero; test/Zametek.ViewModel.ProjectPlan.Tests/ScenarioChartManagement/ScenarioChartTrackedMetricsTests.cs:34:GetMetricFunction_Given_TheHeadcount_Then_ReadsEachOfItsValues |
| Channel | UI |

## AC-27.06 Export CSV

| Field | Value |
|---|---|
| Kind | alternative |
| Given | X NetworkDuration, Y1 CostsDirect fit PolynomialOrder2, no tracked scenarios |
| When | Planner exports CSV as "plan.csv" |
| Then | plan-points.csv (UTF-8 BOM, header "Axis,Id,Path,X,Y" only) and plan-fits.csv ("Y1,NetworkDuration,DirectCost,PolynomialOrder2,false,,,"); info "2 files were saved in {dir}" (src/Zametek.ViewModel.ProjectPlan/ScenarioChartManagement/ScenarioChartManagerViewModel.cs:726-760) |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ScenarioChartManagement/ScenarioChartManagerViewModelTests.cs:87:ExportCsvFilesCommand_Given_AChart_Then_WritesThePointsAndTheFitsNextToTheNameThatTheUserChose |
| Channel | UI |

## AC-27.07 Export cancelled

| Field | Value |
|---|---|
| Kind | edge |
| Given | chart open |
| When | Planner cancels the save dialog |
| Then | no file, no info, no error |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ScenarioChartManagement/ScenarioChartManagerViewModelTests.cs:128:ExportCsvFilesCommand_Given_TheUserChoosesNoFile_Then_WritesNothing |
| Channel | UI |

## AC-27.08 Save image of unshown chart

| Field | Value |
|---|---|
| Kind | error |
| Given | scenario chart never shown (no size) |
| When | Planner saves chart image |
| Then | error "The chart has no size yet, because the screen has not shown it. Show the chart, and then save its image again."; no file (src/Zametek.ViewModel.ProjectPlan/ScenarioChartManagement/ScenarioChartManagerViewModel.cs:688) |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/ChartImageWithNoSizeTests.cs:36:SaveImage_Given_AChartWithNoSize_Then_AnErrorAndNoFile |
| Channel | UI |

## AC-27.09 Folder cannot be tracked

| Field | Value |
|---|---|
| Kind | error |
| Given | folder node |
| When | IsTracked set |
| Then | InvalidOperationException "Cannot track a project scenario file from a folder node: {id}"; IsTracked read gives false; on scenario nodes set marks project updated (ManagedNodeViewModel.cs:220-239) |
| Rules | [[Constraints#BR-105 Folders Hold No Scenario\|BR-105]] |
| Evidence | no test |
| Channel | UI |

## AC-27.10 Compile all tracked from CLI / API

| Field | Value |
|---|---|
| Kind | alternative |
| Given | stale-tracked.zpp: Alpha current, Beta with stale metrics |
| When | zpp -i plan --compile-tracked (or API CompileTracked = true) |
| Then | each tracked scenario compiled on its own: (Alpha, current, 5), (Beta, not current, 10); Beta metrics equal a job that loads Beta; a Beta that does not compile gets null metrics, stderr "The tracked scenario 'Beta' did not compile:" + P0010, exit 0, job Succeeded |
| Rules | [[Derivations#BR-106 Tracked Metrics Source\|BR-106]], [[Limits#BR-096 Compiler Count Limits\|BR-096]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/JobRunnerTrackedScenarioTests.cs:60:RunAsync_Given_CompileTracked_Then_TheResultHasTheMetricsOfEachTrackedScenario; test/Zametek.Engine.ProjectPlan.Tests/JobRunnerTrackedScenarioTests.cs:78:RunAsync_Given_CompileTracked_Then_EachScenarioHasTheMetricsThatAJobThatLoadsItGives; test/Zametek.Engine.ProjectPlan.Tests/JobRunnerTrackedScenarioTests.cs:138:RunAsync_Given_ATrackedScenarioThatDoesNotCompile_Then_ItHasNoMetricsAndTheJobSucceeds; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:725:Main_Given_CompileTrackedAndATrackedScenarioThatDoesNotCompile_Then_ItsErrorsOnStandardErrorAndExitCode0; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:740:Main_Given_CompileTracked_Then_PrintsTheMetricsOfEachTrackedScenario; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsTests.cs:89:Compile_Given_CompileTracked_Then_AnswersWithTheMetricsOfEachTrackedScenario |
| Channel | CLI |
