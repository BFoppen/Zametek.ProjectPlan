# AC-04 Export Project Scenario to Excel

Acceptance criteria of [[UC04 Export Project Scenario to Excel|UC04]]. Overview: [[ACCEPTANCE]].

## AC-04.01 Export scenario with chart series

| Field | Value |
|---|---|
| Kind | main |
| Given | sample scenario open, resources and tracking series built, Show Dates off |
| When | Planner exports to an `.xlsx` file |
| Then | workbook has sheets in order General, Display Settings, Resource Settings, Activities, Resources, Activity Severities, Work Streams, Holidays, Activity Tracker, one Resource Tracker (<id>) per resource, Resource Chart Activity/Cost/Effort, Earned Value Chart Plan/Effort/Progress |
| Rules | [[Calculations#BR-073 PERT Expected Duration\|BR-073]], [[Calculations#BR-074 PERT Standard Deviation\|BR-074]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/XlsxScenarioExportContentTests.cs:27:Export_Given_TheSample_Then_TheSheetsAreTheseInThisOrder; test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/XlsxScenarioGoldenTests.cs:112:Export_Given_TheSample_Then_TheWorkbookSaysWhatTheGoldenWorkbookSays; test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/XlsxScenarioEstimatesTests.cs:59:Export_Given_ActivitiesWithEstimates_Then_TheWorkbookHasTheExpectedDurationAndTheStandardDeviationOfEach |
| Channel | UI |

## AC-04.02 Times as day numbers or as dates

| Field | Value |
|---|---|
| Kind | alternative |
| Given | plan starts 2026-01-05 |
| When | export with Show Dates off / on |
| Then | off: EarliestStartTime of first activity is number 0; on: it is a date cell = 2026-01-05 with the short-date format, tracker B1 = start, C1 = start+1; General row 2 always dates |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/XlsxScenarioExportContentTests.cs:193:Export_Given_NoDates_Then_TheTimesAreWholeNumbersOfDays; test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/XlsxScenarioExportContentTests.cs:207:Export_Given_Dates_Then_TheTimesAreDatesInTheFormatOfTheShortDate |
| Channel | UI |

## AC-04.03 Non-xlsx extension refused

| Field | Value |
|---|---|
| Kind | error |
| Given | target name `plan.mpp` |
| When | export format is resolved |
| Then | ArgumentOutOfRangeException, message starts "<Message_UnableToExportFile> plan.mpp"; UI shows it in an error dialog (MainViewModel.cs ExportProjectScenarioFileAsync catch). `PLAN.XLSX` accepted (case-insensitive) |
| Rules | [[Validations#BR-100 Import And Export File Extensions\|BR-100]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Files/FileFormatHelperTests.cs:41:GetProjectScenarioExportFormat_Given_UnknownExtension_Then_RefusesIt; test/Zametek.ViewModel.ProjectPlan.Tests/Files/FileFormatHelperTests.cs:34:GetProjectScenarioExportFormat_Given_Xlsx_Then_NamesXlsx |
| Channel | UI |

## AC-04.04 Dialog cancelled

| Field | Value |
|---|---|
| Kind | alternative |
| Given | save-file dialog shown |
| When | Planner cancels (no filename) |
| Then | nothing written, command ends, file commands can run again |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelCommandTests.cs:44:FileCommands_Given_OneThatWaitsForItsDialog_Then_NoneOfThemCanStart |
| Channel | UI |

## AC-04.05 No other file command while export dialog open

| Field | Value |
|---|---|
| Kind | edge |
| Given | export waits on its save dialog |
| When | Planner tries Open, Open Recent, Save, Save As, Import, Export or Close |
| Then | none can execute until the export ends |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelCommandTests.cs:44:FileCommands_Given_OneThatWaitsForItsDialog_Then_NoneOfThemCanStart |
| Channel | UI |

## AC-04.06 Too many simulation iterations for a sheet

| Field | Value |
|---|---|
| Kind | error |
| Given | simulation result with 1,048,576 iterations (XlsxSimulationSheets.MaximumRows) |
| When | iterations sheet written |
| Then | InvalidOperationException "The result has 1048576 iterations, and a sheet of Excel has room for 1048575."; UI shows error dialog |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Simulation/SimulationWorkbookTests.cs:237:WriteIterations_Given_MoreIterationsThanARowOfExcelHas_Then_Refuses |
| Channel | UI |

## AC-04.07 Failed write leaves existing file intact

| Field | Value |
|---|---|
| Kind | error |
| Given | target file exists; writer fails part way |
| When | export saves via FileStreamHelper.Save |
| Then | existing file stays as it was, no `.tmp` left |
| Rules | [[Constraints#BR-101 Atomic File Write\|BR-101]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Files/FileStreamHelperTests.cs:124:Save_Given_AWriterThatFails_Then_TheFileAlreadyThereIsLeftAsItWas; test/Zametek.ViewModel.ProjectPlan.Tests/Files/FileStreamHelperTests.cs:96:Save_Given_ALongerFileAlreadyThere_Then_ReplacesItWhole |
| Channel | all |

## AC-04.08 Texts longer than a cell

| Field | Value |
|---|---|
| Kind | edge |
| Given | activity texts longer than an Excel cell holds |
| When | export |
| Then | each cell cut, workbook written without failure |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/XlsxScenarioFileExporterTests.cs:73:Export_Given_TextsLongerThanACell_Then_EachCellIsCutAndTheWorkbookIsWritten |
| Channel | all |

## AC-04.09 Default file name

| Field | Value |
|---|---|
| Kind | edge |
| Given | project with no (or blank) title, scenario on show named <scenario> |
| When | Export chosen |
| Then | save dialog proposes "Untitled-<scenario>" (Title_UntitledProject = "Untitled") in the project directory, filter Excel (MainViewModel.cs:1599-1615) |
| Rules | - |
| Evidence | no test |
| Channel | UI |

## AC-04.10 Project change marks unchanged

| Field | Value |
|---|---|
| Kind | edge |
| Given | project without unsaved changes |
| When | export completes |
| Then | ProjectHasChanges stays false (export only reads BuildProjectScenario) |
| Rules | - |
| Evidence | no test |
| Channel | UI |
