# AC-30 Simulate from Command Line

Acceptance criteria of [[UC30 Simulate from Command Line|UC30]]. Overview: [[ACCEPTANCE]].

## AC-30.01 Run simulation with saved settings

| Field | Value |
|---|---|
| Kind | main |
| Given | project saved with Iterations 321, Seed 77, Triangular, TargetFinishTime 29 |
| When | job with RunSimulation (`zpp -i <file> --run-simulation`) |
| Then | result uses 321 iterations, seed 77, Triangular, target 29 days |
| Rules | [[Limits#BR-125 Simulation Iterations Range\|BR-125]], [[Derivations#BR-129 Simulation Seed Choice\|BR-129]], [[Calculations#BR-037 Target Date Finish Time\|BR-037]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/JobRunnerSimulationTests.cs:372:RunAsync_Given_ARunAndNoSettingsOfTheJob_Then_TheSettingsAreTheScenariosOwn; test/Zametek.Engine.ProjectPlan.Tests/JobRunnerSimulationTests.cs:121:RunAsync_Given_ASimulation_Then_TheStatisticsAreInTheResult |
| Channel | CLI |

## AC-30.02 Same seed repeats result

| Field | Value |
|---|---|
| Kind | main |
| Given | settings with UseRandomSeed on, saved Seed 31 |
| When | two runs of the saved project |
| Then | both use seed 31, same result; saved settings keep Seed 31 and UseRandomSeed true |
| Rules | [[Derivations#BR-129 Simulation Seed Choice\|BR-129]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/JobRunnerSimulationTests.cs:306:RunAsync_Given_ASettingsThatDrawsANewSeedEachRun_Then_TheJobUsesTheSeedThatIsSavedAndLeavesTheSettingsAlone; test/Zametek.Engine.ProjectPlan.Tests/JobRunnerSimulationTests.cs:274:RunAsync_Given_TheSameSimulationTwice_Then_TheSameStatisticsAndTheSameFiles |
| Channel | CLI |

## AC-30.03 Simulation output after metrics

| Field | Value |
|---|---|
| Kind | main |
| Given | job result with simulation |
| When | metrics format table/markdown or json |
| Then | statistics table follows the metrics table; JSON puts simulation values in own object after metrics |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Console/JobConsoleHelperTests.cs:198:WriteResultAsync_Given_ASimulation_Then_ItsStatisticsAreATableAfterTheTableOfTheMetrics; test/Zametek.ProjectPlan.CommandLine.Tests/Console/JobConsoleHelperTests.cs:141:WriteResultAsync_Given_ASimulationAndJsonMetrics_Then_WritesTheJsonWithItsStatistics |
| Channel | CLI |

## AC-30.04 Write chart, CSV files and workbook

| Field | Value |
|---|---|
| Kind | main |
| Given | Assets/estimated.zpp |
| When | `zpp -i estimated.zpp --run-simulation --simulation-workbook-directory wb --simulation-directory f --simulation-format svg --simulation-size 640:480` |
| Then | exit 0; wb/estimated-simulation.xlsx (7 sheets incl. "Simulation Iterations"); f/ estimated-simulation.svg + -activities, -histogram, -iterations, -paths, -statistics .csv |
| Rules | [[Constraints#BR-135 Simulation Outputs Need A Result\|BR-135]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramSimulationWorkbookTests.cs:75:Main_Given_TheWorkbookWithTheChartAndTheCsvFiles_Then_WritesEachInItsOwnDirectory; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramSimulationWorkbookTests.cs:42:Main_Given_ARunAndTheDirectoryOfTheWorkbook_Then_WritesOnlyTheWorkbookWithTheSheetOfTheIterations |
| Channel | CLI |

## AC-30.05 Outputs from held result without run

| Field | Value |
|---|---|
| Kind | alternative |
| Given | project saved after a run (holds result) |
| When | `zpp -i saved.zpp --simulation-workbook-directory out` (no --run-simulation) |
| Then | exit 0; workbook 6 sheets, no "Simulation Iterations" |
| Rules | [[Constraints#BR-135 Simulation Outputs Need A Result\|BR-135]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramSimulationWorkbookTests.cs:57:Main_Given_AProjectThatHoldsAResultAndTheDirectoryOfTheWorkbook_Then_WritesTheWorkbookWithoutTheIterations; test/Zametek.Engine.ProjectPlan.Tests/JobRunnerSimulationTests.cs:427:RunAsync_Given_AProjectThatHoldsAResultAndNoRun_Then_TheStatisticsAndTheFilesAreThoseOfTheResult |
| Channel | CLI |

## AC-30.06 Outputs without run or result

| Field | Value |
|---|---|
| Kind | error |
| Given | estimated.zpp holds no result |
| When | `zpp -i estimated.zpp --simulation-workbook-directory out` |
| Then | exit 1; stderr Message_SimulationOutputsNeedAResult; out empty |
| Rules | [[Constraints#BR-135 Simulation Outputs Need A Result\|BR-135]], [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramSimulationWorkbookTests.cs:103:Main_Given_TheWorkbookAndNeitherARunNorAResult_Then_FailsAndWritesNothing |
| Channel | CLI |

## AC-30.07 Invalid simulation settings

| Field | Value |
|---|---|
| Kind | error |
| Given | Iterations 0, -5 or 1 000 001; or ModifiedBetaPert shape 0, -1, NaN, +Inf; or threads 0/-2 |
| When | job with run |
| Then | SimulationException InvalidSettings before compile; nothing produced; CLI exit 1 |
| Rules | [[Limits#BR-125 Simulation Iterations Range\|BR-125]], [[Validations#BR-126 Modified Beta Shape Positive\|BR-126]], [[Validations#BR-128 Simulation Thread Count\|BR-128]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/JobRunnerSimulationTests.cs:708:RunAsync_Given_AnIterationCountOutOfRange_Then_ThrowsBeforeTheCompileAndProducesNothing; test/Zametek.Engine.ProjectPlan.Tests/JobRunnerSimulationTests.cs:729:RunAsync_Given_AShapeValueThatIsNotAboveZero_Then_ThrowsOnlyForTheDistributionThatUsesIt; test/Zametek.Engine.ProjectPlan.Tests/JobRunnerSimulationTests.cs:820:RunAsync_Given_ANumberOfThreadsThatIsNotValid_Then_InvalidSettingsBeforeThePlanCompiles; test/Zametek.ProjectPlan.CommandLine.Tests/Console/JobConsoleHelperTests.cs:550:WriteFailureAsync_Given_AnyOtherException_Then_PrintsItsMessageAndFails (exit 1 mapping) |
| Channel | CLI |

## AC-30.08 Plan with no activities

| Field | Value |
|---|---|
| Kind | error |
| Given | plan whose scenario has no activities |
| When | run with simulation outputs |
| Then | status CompletedWithErrors; metrics present; no simulation; message Message_SimulationNoActivities; nothing written; exit 1 |
| Rules | [[State#BR-127 Simulation Needs Compiled Plan With Activities\|BR-127]], [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/JobRunnerSimulationTests.cs:626:RunAsync_Given_APlanWithNoActivities_Then_ReportsItAndProducesNothingOfTheSimulation; test/Zametek.ProjectPlan.CommandLine.Tests/Console/JobConsoleHelperTests.cs:511:WriteResultAsync_Given_AJobThatCompletedWithErrors_Then_PrintsTheMetricsAndFails |
| Channel | CLI |

## AC-30.09 Plan that does not compile

| Field | Value |
|---|---|
| Kind | error |
| Given | broken-dependency.zpp |
| When | run with simulation |
| Then | CompilationErrors (exit 3); no simulation; no outputs |
| Rules | [[State#BR-127 Simulation Needs Compiled Plan With Activities\|BR-127]], [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/JobRunnerSimulationTests.cs:665:RunAsync_Given_ASimulationAndAPlanThatDoesNotCompile_Then_NothingIsSimulated |
| Channel | CLI |

## AC-30.10 Iterations that miss a maximum

| Field | Value |
|---|---|
| Kind | edge |
| Given | Assets/missed-maximum-lft.zpp (End max day 12) |
| When | `zpp -i missed-maximum-lft.zpp --run-simulation` |
| Then | exit 0; stderr "Warning: the statistics of the simulation are too early. They leave out N of 5,000 iterations"; stdout has Label_SimulationWarning; estimated.zpp gives no warning |
| Rules | [[Limits#BR-125 Simulation Iterations Range\|BR-125]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:383:Main_Given_ASimulationWithIterationsThatMissAMaximum_Then_AWarningSaysThatTheStatisticsAreTooEarly; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:393:Main_Given_ASimulationWithNoIterationThatMissesAMaximum_Then_NoWarning |
| Channel | CLI |

## AC-30.11 Cancel during simulation

| Field | Value |
|---|---|
| Kind | edge |
| Given | plan with 1 000 000 iterations |
| When | cancel after 3 s, `--run-simulation -o out.zpp` |
| Then | exit 130; stderr Message_RunCancelled; stdout empty; out.zpp not written; ends within 1 min |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramCancellationTests.cs:130:Main_Given_ATokenThatIsCancelledWhileASimulationRuns_Then_StopsEarlyWritesNothingAndExitsWithTheCodeOfAStop |
| Channel | CLI |

## AC-30.12 No CLI flags for settings

| Field | Value |
|---|---|
| Kind | edge |
| Given | zpp options |
| When | `zpp -i a.zpp --simulation-iterations 5` (also --simulation-seed, -distribution, -shape, -target) |
| Then | parser returns NotParsed (usage error) |
| Rules | [[Validations#BR-002 Strict CLI Argument Parsing\|BR-002]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Options/OptionsParsingTests.cs:75:Parse_Given_AnOptionOfTheSimulationThatIsNotOneAnyMore_Then_Fails |
| Channel | CLI |
