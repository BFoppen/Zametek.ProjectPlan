# AC-03 Import Project Scenario

Acceptance criteria of [[UC03 Import Project Scenario|UC03]]. Overview: [[ACCEPTANCE]].

## AC-03.01 Import a valid workbook

| Field | Value |
|---|---|
| Kind | main |
| Given | project open with scenario on show `First` (4 activities) |
| When | the Planner imports a file with 5 activities |
| Then | no error; same scenario id, node loaded; 5 activities; scenario marked changed; other scenarios untouched |
| Rules | [[Validations#BR-095 Scenario Ids Unique\|BR-095]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportFailureTests.cs:33:ImportProjectScenarioFileAsync_Given_AnImportThatWorks_Then_ItTakesThePlaceOfTheScenarioOnShowOnly; test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportTests.cs:171:ImportProjectScenarioFileAsync_Given_AWorkbookWithNoProblem_Then_ItIsImported |
| Channel | UI |

## AC-03.02 Workbook with problems

| Field | Value |
|---|---|
| Kind | error |
| Given | scenario `Alpha`; workbook with 3 rows whose Duration is "soon" |
| When | the Planner imports it |
| Then | one dialog titled "Import problems" with header for 3 problems and line `Activities!B2 (Duration): "soon" is not a whole number.`; scenario id and title unchanged, no activities imported, not busy, no auto-compile |
| Rules | [[Validations#BR-099 Workbook Import All Or Nothing\|BR-099]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportTests.cs:99:ImportProjectScenarioFileAsync_Given_AWorkbookWithProblems_Then_TheyAreShownAndTheOpenProjectStaysAsItIs |
| Channel | UI |

## AC-03.03 Many problems offer CSV report

| Field | Value |
|---|---|
| Kind | edge |
| Given | workbook with 25 problems (> `SummaryLimit` 10) |
| When | the Planner imports it and accepts the report |
| Then | question "Do you want to save a report of all 25 problems?"; save dialog named `plan-import-problems.csv`; CSV with header + 25 rows (UTF-8 BOM); exactly 10 problems gives no offer; message ends "And 30 more." for 40 |
| Rules | [[Validations#BR-099 Workbook Import All Or Nothing\|BR-099]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportTests.cs:119:ImportProjectScenarioFileAsync_Given_ManyProblemsAndAUserWhoWantsTheReport_Then_TheReportIsSaved; test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/ImportProblemsPresenterTests.cs:55:ShowAsync_Given_AsManyProblemsAsTheErrorTells_Then_ThereIsNoOffer; test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/ImportProblemsPresenterTests.cs:65:ShowAsync_Given_MoreProblemsThanTheErrorTells_Then_ItOffersTheReportAndTheUserDeclines; test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/ImportProblemsPresenterTests.cs:78:ShowAsync_Given_TheUserWantsTheReport_Then_TheDialogIsNamedAfterTheWorkbookAndTheReportHasEveryProblem |
| Channel | UI |

## AC-03.04 Report cannot be saved

| Field | Value |
|---|---|
| Kind | error |
| Given | 40 problems; report path in a folder that does not exist |
| When | the Planner accepts the report |
| Then | a second error dialog titled "Error"; no file written |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/ImportProblemsPresenterTests.cs:117:ShowAsync_Given_AReportThatCannotBeSaved_Then_ThatIsAnErrorOfItsOwn |
| Channel | UI |

## AC-03.05 File is not a workbook

| Field | Value |
|---|---|
| Kind | error |
| Given | `plan.xlsx` holding text "This is not a workbook." |
| When | the Planner imports it |
| Then | one import-problems dialog with header for 1 problem; scenario title `Alpha` unchanged |
| Rules | [[Validations#BR-099 Workbook Import All Or Nothing\|BR-099]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportTests.cs:160:ImportProjectScenarioFileAsync_Given_AFileThatIsNotAWorkbook_Then_ItIsShownAndTheOpenProjectStaysAsItIs |
| Channel | UI |

## AC-03.06 Holiday rule desktop cannot read

| Field | Value |
|---|---|
| Kind | error |
| Given | workbook Holidays sheet with rule `FREQ=YEARLY;UNTIL=2027-12-31` named "Last year" |
| When | the Planner imports it |
| Then | error dialog with `Message_ImportHolidayRuleNotReadable` (name, rule, cause); scenario id/title unchanged; holiday settings same object; no activities |
| Rules | [[Validations#BR-028 Holiday Rule Readable By Calendar\|BR-028]], [[Validations#BR-029 Holiday Rule Readable By Desktop Reader\|BR-029]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportTests.cs:184:ImportProjectScenarioFileAsync_Given_AHolidayRuleThatTheDesktopCannotRead_Then_ItIsShownAndTheOpenProjectStaysAsItIs |
| Channel | UI |

## AC-03.07 File unreadable or missing

| Field | Value |
|---|---|
| Kind | error |
| Given | chosen file is gone, or importer throws "The file is damaged." |
| When | the Planner imports |
| Then | one error dialog (message "The file is damaged." when damaged); scenario on show unchanged (4 activities, not marked changed); project stays open |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportFailureTests.cs:186:ImportProjectScenarioFileAsync_Given_AFileThatCannotBeRead_Then_NothingChangesAndTheProjectStaysOpen |
| Channel | UI |

## AC-03.08 Failure part way restores scenario

| Field | Value |
|---|---|
| Kind | error |
| Given | scenario `First` with 4 activities (with or without unsaved edits); a change during the import fails |
| When | the Planner imports |
| Then | error dialog; scenario before is back (4 activities, routing Spline, edits and change mark as before); if the way back also fails no scenario is loaded and a save keeps the edits |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportFailureTests.cs:113:ImportProjectScenarioFileAsync_Given_AChangeThatFails_Then_TheScenarioBeforeIsBackAndTheProjectStaysOpen; test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportFailureTests.cs:138:ImportProjectScenarioFileAsync_Given_AFailure_Then_TheEditsAndTheMarkOfTheScenarioBeforeStay; test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportFailureTests.cs:162:ImportProjectScenarioFileAsync_Given_AChangeThatFailsAndAWayBackThatFails_Then_NoScenarioIsLoadedAndASaveKeepsTheEdits |
| Channel | UI |

## AC-03.09 Compile outlasts watchdog

| Field | Value |
|---|---|
| Kind | edge |
| Given | auto-compile on; compile after the import stalls past the watchdog |
| When | the Planner imports |
| Then | error dialog "Error"; import stays (5 activities), outputs stale, auto-compile switched off |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportFailureTests.cs:51:ImportProjectScenarioFileAsync_Given_ACompilationThatOutlastsTheWatchdog_Then_TheImportStaysAndTheProjectStaysOpen; test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportFailureTests.cs:72:ImportProjectScenarioFileAsync_Given_ACompilationAfterTheImportThatOutlastsTheWatchdog_Then_TheImportStaysAndTheProjectStaysOpen |
| Channel | UI |

## AC-03.10 Format by extension

| Field | Value |
|---|---|
| Kind | alternative |
| Given | file `plan.mpp`, `plan.xml`, `PLAN.MPP` (MS Project) or `plan.xlsx` (Excel); or `plan.txt` |
| When | the format is detected |
| Then | MS Project / Xlsx as listed; `plan.txt` refused with message starting "Unable to import file: plan.txt" |
| Rules | [[Validations#BR-100 Import And Export File Extensions\|BR-100]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Files/FileFormatHelperTests.cs:19:GetProjectScenarioImportFormat_Given_KnownExtension_Then_NamesItsFormat; test/Zametek.ViewModel.ProjectPlan.Tests/Files/FileFormatHelperTests.cs:25:GetProjectScenarioImportFormat_Given_UnknownExtension_Then_RefusesIt |
| Channel | UI |

## AC-03.11 Dialog cancelled or discard declined

| Field | Value |
|---|---|
| Kind | edge |
| Given | open-file dialog cancelled (null); or scenario changed and Planner answers No to "The scenario has unsaved changes that will be lost. Do you wish to continue without saving?" (`Messages.resx:285`) |
| When | the Planner chooses Import |
| Then | no error, scenario title `Alpha` unchanged (`MainViewModel.cs:1554-1569`) |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelImportTests.cs:213:ImportProjectScenarioFileAsync_Given_ACancelledDialog_Then_NothingHappens (cancel only; declined discard: no test) |
| Channel | UI |
