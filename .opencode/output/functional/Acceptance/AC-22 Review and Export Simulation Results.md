# AC-22 Review and Export Simulation Results

Acceptance criteria of [[UC22 Review and Export Simulation Results|UC22]]. Overview: [[ACCEPTANCE]].

## AC-22.01 Statistics, percentiles and histogram

| Field | Value |
|---|---|
| Kind | main |
| Given | 10 iterations, 9 valid, finish times 10,10,11,11,11,12,12,12,13, planned finish 11 |
| When | the result is analysed and shown in Simulation Metrics and Chart |
| Then | mean 102/9, population SD sqrt(8/9), min 10, max 13; P5=10, P25=11, P50=11, P75=12, P90=13, P99=13; bins 10..13 with counts 2,3,3,1 and S-curve ending at 1.0 |
| Rules | [[Calculations#BR-130 Simulation Finish Statistics\|BR-130]], [[Limits#BR-131 Simulation Histogram Bins\|BR-131]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Simulation/SimulationAnalyzerTests.cs:91:Analyze_Given_AResult_Then_HasTheStatisticsOfTheValidIterations; test/Zametek.ViewModel.ProjectPlan.Tests/Simulation/SimulationAnalyzerTests.cs:109:Analyze_Given_AResult_Then_ThePercentilesAreTheNearestRank; test/Zametek.ViewModel.ProjectPlan.Tests/Simulation/SimulationAnalyzerTests.cs:167:Analyze_Given_AResult_Then_TheHistogramHasABinForEachDayAndTheSCurveEndsAtOne |
| Channel | UI |

## AC-22.02 Paths and criticality index

| Field | Value |
|---|---|
| Kind | main |
| Given | the same 10-iteration result with tied critical paths |
| When | the result is analysed |
| Then | paths "A > B", "A > C", "A ~> C" with weights 3.5, 3.0, 1.5 and shares /9; other paths weight 1.0; activities A, C, B with criticality index 1.0, 5/9, 4/9 |
| Rules | [[Calculations#BR-132 Critical Path Weight Split\|BR-132]], [[Calculations#BR-133 Activity Criticality Index\|BR-133]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Simulation/SimulationAnalyzerTests.cs:199:Analyze_Given_AResult_Then_ThePathTableGivesTheSharesThatAddUpToOne; test/Zametek.ViewModel.ProjectPlan.Tests/Simulation/SimulationAnalyzerTests.cs:179:Analyze_Given_TiedPaths_Then_TheWeightOfAnIterationIsSplitEquallyAmongThem; test/Zametek.ViewModel.ProjectPlan.Tests/Simulation/SimulationAnalyzerTests.cs:215:Analyze_Given_AResult_Then_TheCriticalityIndexCountsTheValidIterationsOfEachActivity |
| Channel | UI |

## AC-22.03 Wide range and many paths

| Field | Value |
|---|---|
| Kind | edge |
| Given | 251 finish times 0..250; or 10 distinct paths |
| When | the result is analysed |
| Then | bin width 3, 84 bins; the chart shows 8 path groups plus 1 "other" group, the table lists all 10 paths |
| Rules | [[Limits#BR-131 Simulation Histogram Bins\|BR-131]], [[Calculations#BR-132 Critical Path Weight Split\|BR-132]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Simulation/SimulationAnalyzerTests.cs:297:Analyze_Given_AWideRangeOfFinishTimes_Then_TheBinsAreWiderThanADay; test/Zametek.ViewModel.ProjectPlan.Tests/Simulation/SimulationAnalyzerTests.cs:249:Analyze_Given_MoreThanEightPaths_Then_TheChartShowsEightAndTheRestShareOneGroup |
| Channel | UI |

## AC-22.04 Stale flag after recompile

| Field | Value |
|---|---|
| Kind | alternative |
| Given | a result from a run, then the plan recompiles |
| When | the Planner looks at the result |
| Then | IsResultStale true until the next run, then false; a result loaded from a file is not stale |
| Rules | [[State#BR-134 Simulation Result Belongs To Revision\|BR-134]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:778:RunSimulationAsync_Given_APlanThatCompilesAgain_Then_TheResultIsStaleUntilItRunsAgain; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1640:ProcessProjectScenario_Given_AScenarioThatHoldsAResult_Then_ThePanelShowsItAsTheScenarioHasItAndItIsNotStale |
| Channel | UI |

## AC-22.05 Export CSV files after a run

| Field | Value |
|---|---|
| Kind | main |
| Given | a run in this session (200 iterations, seed 4); save name plan.csv |
| When | the Planner clicks Export CSV files |
| Then | 5 files plan-activities, plan-histogram, plan-iterations, plan-paths, plan-statistics .csv; statistics header "Statistic,Value"; iterations has 201 lines; UTF-8 BOM; no error; info "{0} files were saved in {1}." |
| Rules | [[Constraints#BR-135 Simulation Outputs Need A Result\|BR-135]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1227:ExportCsvFilesCommand_Given_AResult_Then_WritesFiveFilesNextToTheNameThatTheUserChose; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1382:WriteSimulationCsvAsync_Given_AResult_Then_WritesTheFileWithTheByteOrderMarkTheDialogGives |
| Channel | UI |

## AC-22.06 Export CSV files of a loaded result

| Field | Value |
|---|---|
| Kind | alternative |
| Given | a result loaded from the project file (no run in this session) |
| When | the Planner clicks Export CSV files |
| Then | 4 files (activities, histogram, paths, statistics), no iterations file; asking for iterations gives "The iterations of a run are not in a project file. Run the simulation again to have them." |
| Rules | [[Constraints#BR-135 Simulation Outputs Need A Result\|BR-135]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1764:ExportCsvFilesCommand_Given_AResultThatAFileHeld_Then_WritesTheFourFilesAndNotTheIterations; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1800:WriteSimulationCsvAsync_Given_AResultThatAFileHeld_Then_TheIterationsAreNotThere |
| Channel | UI |

## AC-22.07 Export workbook

| Field | Value |
|---|---|
| Kind | main |
| Given | a run in this session (200 iterations, seed 4); save name plan-simulation.xlsx |
| When | the Planner clicks Export workbook |
| Then | one file; sheets Simulation Settings, Statistics, Percentiles, Histogram, Paths, Criticalities, Iterations (201 rows); info "The workbook was saved as {0}."; a loaded result has no Iterations sheet |
| Rules | [[Constraints#BR-135 Simulation Outputs Need A Result\|BR-135]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1323:ExportWorkbookCommand_Given_AResult_Then_WritesOneFileWithTheNameThatTheUserChose; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1281:WriteSimulationWorkbookAsync_Given_ARun_Then_WritesTheSheetsOfTheResultAndOneForTheIterations; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1300:WriteSimulationWorkbookAsync_Given_AResultThatAFileHeld_Then_HasNoSheetForTheIterations |
| Channel | UI |

## AC-22.08 No file chosen

| Field | Value |
|---|---|
| Kind | alternative |
| Given | a result; the Planner cancels the save dialog |
| When | Export workbook |
| Then | nothing written, no error, no info dialog |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1361:ExportWorkbookCommand_Given_AUserWhoChoosesNoFile_Then_WritesNothingAndSaysNothing |
| Channel | UI |

## AC-22.09 Export disabled without a result

| Field | Value |
|---|---|
| Kind | edge |
| Given | no simulation result |
| When | the Planner opens the export menu |
| Then | Export CSV files and Export workbook cannot execute; writing directly fails "There is no simulation result." and writes 0 bytes |
| Rules | [[Constraints#BR-135 Simulation Outputs Need A Result\|BR-135]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1227:ExportCsvFilesCommand_Given_AResult_Then_WritesFiveFilesNextToTheNameThatTheUserChose; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1311:WriteSimulationWorkbookAsync_Given_NoResult_Then_Throws; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1444:WriteSimulationCsvAsync_Given_NoResult_Then_Throws |
| Channel | UI |

## AC-22.10 Save chart image

| Field | Value |
|---|---|
| Kind | main |
| Given | a result and a chart shown on screen |
| When | the Planner saves the chart image as PNG |
| Then | a PNG image is written (> 1000 bytes) |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1491:WriteSimulationChartImageAsync_Given_AResult_Then_WritesAnImage |
| Channel | UI |

## AC-22.11 Chart never shown has no size

| Field | Value |
|---|---|
| Kind | error |
| Given | the simulation chart was never shown on screen; a file name is chosen |
| When | the Planner saves the chart image |
| Then | error dialog "The chart has no size yet, because the screen has not shown it. Show the chart, and then save its image again."; no file |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/ChartImageWithNoSizeTests.cs:36:SaveImage_Given_AChartWithNoSize_Then_AnErrorAndNoFile |
| Channel | UI |

## AC-22.12 Too many iterations for a sheet

| Field | Value |
|---|---|
| Kind | error |
| Given | a result with 1 048 576 iterations |
| When | the iterations sheet is written |
| Then | refused "The result has 1048576 iterations, and a sheet of Excel has room for 1048575."; a run of at most 1 000 000 always fits |
| Rules | [[Constraints#BR-135 Simulation Outputs Need A Result\|BR-135]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Simulation/SimulationWorkbookTests.cs:237:WriteIterations_Given_MoreIterationsThanARowOfExcelHas_Then_Refuses; test/Zametek.ViewModel.ProjectPlan.Tests/Simulation/SimulationWorkbookTests.cs:248:WriteIterations_Given_TheMostIterationsASheetHolds_Then_Writes |
| Channel | UI |

## AC-22.13 Browser host refuses exports

| Field | Value |
|---|---|
| Kind | error |
| Given | the app runs in the browser host |
| When | the Planner starts any simulation export |
| Then | the save-file dialog throws NotSupportedException "Saving a file is not available in the browser: ..." (src/Zametek.ProjectPlan.Browser/BrowserDialogService.cs:50-52,209-212); no file written |
| Rules | - |
| Evidence | no test |
| Channel | UI |
