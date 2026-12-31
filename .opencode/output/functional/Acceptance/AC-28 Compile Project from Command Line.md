# AC-28 Compile Project from Command Line

Acceptance criteria of [[UC28 Compile Project from Command Line|UC28]]. Overview: [[ACCEPTANCE]].

## AC-28.01 Compile valid project

| Field | Value |
|---|---|
| Kind | main |
| Given | Assets/two-scenarios.zpp (scenarios Alpha, Beta) |
| When | `zpp -i two-scenarios.zpp --metrics-format json` |
| Then | exit 0; stdout holds only one JSON document with TotalCost and ProjectFinish |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]], [[Derivations#BR-124 API Metric Non-Finite Values Null\|BR-124]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:142:Main_Given_ValidProject_Then_ExitSuccess; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:887:Main_Given_JsonMetricsFormat_Then_EmitsParseableJson |
| Channel | CLI |

## AC-28.02 Select scenario by name or id prefix

| Field | Value |
|---|---|
| Kind | alternative |
| Given | two-scenarios.zpp |
| When | `zpp -i two-scenarios.zpp -s Beta -o switched.zpp` (or `-s` with first 8 chars of Beta id) |
| Then | exit 0; saved file `Current` = Beta id |
| Rules | [[Constraints#BR-003 CLI Option Combinations\|BR-003]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:160:Main_Given_ScenarioSwitchAndSave_Then_CurrentPersisted; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:200:Main_Given_ScenarioIdPrefix_Then_CurrentPersisted |
| Channel | CLI |

## AC-28.03 List scenarios

| Field | Value |
|---|---|
| Kind | alternative |
| Given | two-scenarios.zpp |
| When | `zpp -i two-scenarios.zpp --list-scenarios` |
| Then | exit 0; stdout lists Alpha and Beta; no compile |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:150:Main_Given_ListScenarios_Then_ListsBothAndExitSuccess |
| Channel | CLI |

## AC-28.04 Import Excel workbook

| Field | Value |
|---|---|
| Kind | alternative |
| Given | plan.xlsx exported from two-scenarios.zpp |
| When | `zpp -m plan.xlsx -o imported.zpp` |
| Then | exit 0; saved project has one node "Base", Current = that node, activities = those of the source scenario |
| Rules | [[Constraints#BR-003 CLI Option Combinations\|BR-003]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:218:Main_Given_ImportAndOutput_Then_SavedProjectHoldsTheImportedScenario; test/Zametek.Engine.ProjectPlan.Tests/JobRunnerTests.cs:769:RunAsync_Given_Import_Then_SavesItAsTheBaseScenario |
| Channel | CLI |

## AC-28.05 Usage error on bad arguments

| Field | Value |
|---|---|
| Kind | error |
| Given | any args breaking parse or option rules |
| When | `zpp -i a.zpp -m a.zpp` / `zpp -m a.zpp -s Beta` / `--compile-timeout -1` / `--now 2026-09-27T12:00:00` / `zpp -i a.zpp extra` / `-x plan.xlsx -o` / no args / `--nonsense` |
| Then | exit 2; reason on stderr (e.g. Message_SpecifyEitherOptionNotBoth "--input","--import"; Message_OptionNeedsValue "--output"), stdout empty, nothing written |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]], [[Validations#BR-002 Strict CLI Argument Parsing\|BR-002]], [[Constraints#BR-003 CLI Option Combinations\|BR-003]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:1091:Main_Given_InputAndImport_Then_StderrSaysWhy; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:265:Main_Given_ScenarioWithImport_Then_ExitUsageError; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:273:Main_Given_NegativeCompileTimeout_Then_ExitUsageError; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:281:Main_Given_NowWithoutAnOffset_Then_ExitUsageError; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:599:Main_Given_AnOptionWithoutItsValue_Then_ExitUsageErrorBeforeTheRun; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:625:Main_Given_AWordForNothing_Then_ExitUsageErrorNamingIt; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:635:Main_Given_NoArguments_Then_ExitUsageError; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:578:Main_Given_UnknownOption_Then_ExitUsageError |
| Channel | CLI |

## AC-28.06 Unknown scenario

| Field | Value |
|---|---|
| Kind | error |
| Given | two-scenarios.zpp |
| When | `zpp -i two-scenarios.zpp -s "No Such Scenario"` |
| Then | exit 1; stderr = Message_NoScenarioMatches ("No Such Scenario", "--list-scenarios"); stdout empty |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:1101:Main_Given_UnknownScenario_Then_StderrPointsAtListScenarios |
| Channel | CLI |

## AC-28.07 File the pre-load check refuses

| Field | Value |
|---|---|
| Kind | error |
| Given | plan with NonWorkingDayMode = 7 |
| When | `zpp -i mode-7.zpp` |
| Then | exit 1; stderr "/Files/0/Scenario/DisplaySettings/NonWorkingDayMode: must be one of: 0 (None), 1 (Weekends), 2 (CustomCalendar)" |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:669:Main_Given_APlanThatTheCheckBeforeTheLoadRefuses_Then_ExitCode1WithEachProblemOnStandardError |
| Channel | CLI |

## AC-28.08 Unsupported import extension

| Field | Value |
|---|---|
| Kind | error |
| Given | file plan.txt |
| When | `zpp -m plan.txt` |
| Then | ArgumentOutOfRangeException starting with Message_UnableToImportFile "plan.txt" -> exit 1 (not 2) |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Files/FileFormatHelperTests.cs:25:GetProjectScenarioImportFormat_Given_UnknownExtension_Then_RefusesIt (message only; exit 1 via CLI: no test) |
| Channel | CLI |

## AC-28.09 Compiler errors

| Field | Value |
|---|---|
| Kind | error |
| Given | Assets/broken-dependency.zpp (or unmet-maximum-lft.zpp, maximum-finish-day-0.zpp) |
| When | `zpp -i broken-dependency.zpp` |
| Then | exit 3; compiler output (e.g. C0010) printed; stdout lines end with LF |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:351:Main_Given_BrokenDependencies_Then_ExitCompilationErrors; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:371:Main_Given_AMaximumLatestFinishTimeThatAMilestoneCannotMeet_Then_ExitCompilationErrors; test/Zametek.ProjectPlan.CommandLine.Tests/Console/JobConsoleHelperTests.cs:80:WriteResultAsync_Given_CompilationErrors_Then_DisplaysTheCompilerOutputAsErrors |
| Channel | CLI |

## AC-28.10 Compile timeout

| Field | Value |
|---|---|
| Kind | error |
| Given | compile runs longer than --compile-timeout (default 5000 ms) |
| When | compile watchdog fires (GraphCompilationTimeoutException) |
| Then | exit 4; message on stderr |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]], [[Limits#BR-044 Compile Timeout\|BR-044]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Console/JobConsoleHelperTests.cs:539:WriteFailureAsync_Given_ACompilationThatRanOutOfTime_Then_SaysSoAndExitsWithTheTimeoutCode (helper only; end-to-end exit 4 has no test, see comment ProgramExitCodeTests.cs:322) |
| Channel | CLI |

## AC-28.11 Compile timeout 0 = no limit

| Field | Value |
|---|---|
| Kind | edge |
| Given | two-scenarios.zpp |
| When | `zpp -i two-scenarios.zpp --compile-timeout 0` |
| Then | exit 0 |
| Rules | [[Limits#BR-044 Compile Timeout\|BR-044]], [[Constraints#BR-003 CLI Option Combinations\|BR-003]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:320:Main_Given_CompileTimeoutZero_Then_ExitSuccess |
| Channel | CLI |

## AC-28.12 Warnings do not fail run

| Field | Value |
|---|---|
| Kind | edge |
| Given | activity TargetResources [99] (no such resource), or MinimumEarliestStartDateTime 2023-12-01 before ProjectStart 2024-01-01 |
| When | `zpp -i <plan>` |
| Then | exit 0; stderr "Warning: /Files/0/.../TargetResources/0: is not the Id of a resource of the scenario" resp. "...before ProjectStart (2024-01-01), and so the schedule uses day 0 for activity 1" |
| Rules | [[Limits#BR-034 Dates Within Time Limit Of Start\|BR-034]], [[Constraints#BR-141 Target Resources Must Be Available\|BR-141]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:684:Main_Given_ATargetResourceThatNoResourceHas_Then_AWarningOnStandardErrorAndExitCode0; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:698:Main_Given_AConstraintDateBeforeTheStart_Then_AWarningOnStandardErrorAndExitCode0 |
| Channel | CLI |

## AC-28.13 Cancel with Ctrl+C

| Field | Value |
|---|---|
| Kind | edge |
| Given | run in progress (or token cancelled before run) |
| When | first cancel signal |
| Then | exit 130; stderr Message_RunCancelled; stdout empty; -o file not written; second signal left to OS |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]], [[Constraints#BR-040 Calendar Work Stops On Cancel\|BR-040]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramCancellationTests.cs:111:Main_Given_ATokenThatIsCancelledBeforeTheRun_Then_ExitsWithTheCodeOfAStopAndSaysSo; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramCancellationTests.cs:92:Main_Given_ATokenThatIsCancelledWhileTheCalendarOfTheLoadCounts_Then_StopsEarlyWithTheCodeOfAStop; test/Zametek.ProjectPlan.CommandLine.Tests/Console/InterruptHandlerTests.cs:29:Handle_Given_TheSecondSignal_Then_LeavesTheProcessToTheSystemAndSaysNothingMore |
| Channel | CLI |

## AC-28.14 Compile tracked scenarios

| Field | Value |
|---|---|
| Kind | alternative |
| Given | stale-tracked.zpp (Alpha current, Beta tracked) |
| When | `zpp -i stale-tracked.zpp --compile-tracked --metrics-format json` |
| Then | exit 0; TrackedScenarios = [(Alpha, current, 5), (Beta, not current, 10)]; a tracked scenario that does not compile gives "The tracked scenario 'Beta' did not compile:" on stderr, exit still 0 |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:740:Main_Given_CompileTracked_Then_PrintsTheMetricsOfEachTrackedScenario; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:725:Main_Given_CompileTrackedAndATrackedScenarioThatDoesNotCompile_Then_ItsErrorsOnStandardErrorAndExitCode0 |
| Channel | CLI |
