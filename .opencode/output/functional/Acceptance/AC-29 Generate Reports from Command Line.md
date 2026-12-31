# AC-29 Generate Reports from Command Line

Acceptance criteria of [[UC29 Generate Reports from Command Line|UC29]]. Overview: [[ACCEPTANCE]].

## AC-29.01 Save project and workbook

| Field | Value |
|---|---|
| Kind | main |
| Given | two-scenarios.zpp; `--now 2001-02-03T04:05:06-05:00` |
| When | `zpp -i two-scenarios.zpp -o plan.zpp -x plan.xlsx --now ...` twice in two directories |
| Then | exit 0; ModifiedOn = given now; both runs write byte-identical .zpp and .xlsx |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]], [[Constraints#BR-003 CLI Option Combinations\|BR-003]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:289:Main_Given_Now_Then_EveryRunSavesAndExportsTheSameFiles |
| Channel | CLI |

## AC-29.02 Output file names

| Field | Value |
|---|---|
| Kind | main |
| Given | title "plan"; --data-directory data, --scenario-chart-directory charts png 800:600 |
| When | output names built |
| Then | data/plan-schedule.csv, plan-resources.csv, plan-earned-value.csv; charts/plan-scenario.png, plan-scenario-points.csv, plan-scenario-fits.csv; extension lower case |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramHelperTests.cs:128:BuildOutputFilenames_Given_TheDataDirectory_Then_TheThreeCsvFilesNamedAsTheServerNamesThem; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramHelperTests.cs:146:BuildOutputFilenames_Given_TheScenarioChartDirectory_Then_TheChartAndItsTwoCsvFiles; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramHelperTests.cs:17:BuildExportFilePath_Given_Format_Then_LowercasesExtension |
| Channel | CLI |

## AC-29.03 Data CSV content

| Field | Value |
|---|---|
| Kind | alternative |
| Given | PROJECT-FILE.md example plan (3 activities in chain) |
| When | `zpp -i plan.zpp --data-directory <dir> --metrics-format json` |
| Then | exit 0; NetworkDuration 13; plan-schedule.csv rows (1,5,0),(2,3,5),(3,5,8) |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:754:Main_Given_TheExampleOfTheRulesOfTheProjectFile_Then_TheScheduleIsWhatThePageSays; test/Zametek.Engine.ProjectPlan.Tests/JobRunnerTests.cs:109:RunAsync_Given_TheDataFiles_Then_ProducesTheScheduleTheResourcesAndTheEarnedValueAsCsv |
| Channel | CLI |

## AC-29.04 Existing files replaced

| Field | Value |
|---|---|
| Kind | edge |
| Given | output path already holds a file 128 KiB larger than a fresh export |
| When | rerun of graph (svg\|graphml\|dot\|pdf\|png\|jpeg), chart (jpeg\|png\|bmp\|webp\|svg) or -x export into same dir |
| Then | exit 0; replaced file same length as fresh one (workbook opens with same parts); no prompt |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:907:Main_Given_GraphExportOverLargerFile_Then_SameLengthAsFreshExport; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:928:Main_Given_PlotExportOverLargerFile_Then_SameLengthAsFreshExport; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:942:Main_Given_XlsxExportOverLargerFile_Then_WorkbookOpens |
| Channel | CLI |

## AC-29.05 Output over the input

| Field | Value |
|---|---|
| Kind | edge |
| Given | plan.zpp copied to temp |
| When | `zpp -i plan.zpp -s Beta -o plan.zpp` |
| Then | exit 0; plan.zpp now has Current = Beta |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:183:Main_Given_OutputOverTheInput_Then_SavesThePlanOverItself |
| Channel | CLI |

## AC-29.06 Chart directory without size

| Field | Value |
|---|---|
| Kind | error |
| Given | two-scenarios.zpp |
| When | `zpp -i two-scenarios.zpp --gantt-directory <dir>` (no --gantt-size) or size below 1 px |
| Then | exit 2 (UsageException) |
| Rules | [[Validations#BR-002 Strict CLI Argument Parsing\|BR-002]], [[Constraints#BR-003 CLI Option Combinations\|BR-003]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:333:Main_Given_DirectoryWithoutSize_Then_ExitUsageError; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramHelperTests.cs:86:ValidateOptions_Given_ASizeBelowOnePixel_Then_UsageException |
| Channel | CLI |

## AC-29.07 Missing output directory

| Field | Value |
|---|---|
| Kind | error |
| Given | --gantt-directory does-not-exist --gantt-size 800:600 |
| When | zpp runs |
| Then | exit 1 (not 2); nothing written |
| Rules | [[Constraints#BR-003 CLI Option Combinations\|BR-003]], [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:341:Main_Given_MissingExportDirectory_Then_ExitFailure; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramHelperTests.cs:165:ValidateOptions_Given_ADataDirectoryThatIsNotThere_Then_Throws |
| Channel | CLI |

## AC-29.08 Chart or graph write fails

| Field | Value |
|---|---|
| Kind | error |
| Given | a folder sits where the gantt png (or vertex svg) file goes |
| When | `zpp -i two-scenarios.zpp --gantt-directory d --gantt-size 800:600 --gantt-format png --vertex-directory d --vertex-format svg --metrics-format json` |
| Then | exit 1; vertex file still written; metrics JSON still on stdout |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:1010:Main_Given_ExportFails_Then_RemainingOutputsStillProduced; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:959:Main_Given_PlotExportFails_Then_ExitFailure; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:974:Main_Given_GraphExportFails_Then_ExitFailure; test/Zametek.Engine.ProjectPlan.Tests/JobRunnerTests.cs:725:RunAsync_Given_ChartTheSinkRefuses_Then_ReportsItAndProducesTheRest |
| Channel | CLI |

## AC-29.09 Project or workbook write fails

| Field | Value |
|---|---|
| Kind | error |
| Given | sink refuses JobOutput.Project or ScenarioExport |
| When | job runs |
| Then | IOException; only outputs before it produced; no metrics (exit 1) |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/JobRunnerTests.cs:751:RunAsync_Given_ProjectOrExportTheSinkRefuses_Then_ThrowsAndProducesNothingAfter (engine; CLI exit/stdout: no test) |
| Channel | CLI |

## AC-29.10 Large graphs scaled down

| Field | Value |
|---|---|
| Kind | edge |
| Given | Assets/erp-migration.zpp |
| When | `--arrow-directory d --arrow-format png --vertex-directory d --vertex-format jpeg` |
| Then | exit 0; 2 images, each <= 8192x8192 pixels and no side > 65500 |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:987:Main_Given_GraphsTooLargeForOneImage_Then_ImagesFitTheLimit |
| Channel | CLI |
