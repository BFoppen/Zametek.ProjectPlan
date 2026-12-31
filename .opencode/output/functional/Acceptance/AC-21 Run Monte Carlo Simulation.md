# AC-21 Run Monte Carlo Simulation

Acceptance criteria of [[UC21 Run Monte Carlo Simulation|UC21]]. Overview: [[ACCEPTANCE]].

## AC-21.01 Run a compiled plan

| Field | Value |
|---|---|
| Kind | main |
| Given | compiled sample plan, iterations 200, new seed each run off, seed 7 |
| When | the Planner clicks Run |
| Then | no error; not running; result present; progress 1.0; 200 iterations, 200 valid; mean > 0; statistics contain Mean; paths, activities and chart filled; status starts "Done in" |
| Rules | [[Limits#BR-125 Simulation Iterations Range\|BR-125]], [[State#BR-127 Simulation Needs Compiled Plan With Activities\|BR-127]], [[Calculations#BR-130 Simulation Finish Statistics\|BR-130]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:168:RunSimulationAsync_Given_ACompiledPlan_Then_HasAResultThatTheTablesAndTheChartShow; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1069:RunSimulationCommand_Given_ACompiledPlan_Then_CanRunAndRunsTheSimulation |
| Channel | UI |

## AC-21.02 Settings stored in the scenario with the result

| Field | Value |
|---|---|
| Kind | main |
| Given | iterations 200, Modified Beta-PERT, shape 6.0, seed 3, new seed off, target 30 |
| When | the run finishes and the scenario is built |
| Then | scenario SimulationSettings hold exactly these values; SimulationSummary is the panel summary with target 30; a settings change or a result marks the scenario modified |
| Rules | [[State#BR-134 Simulation Result Belongs To Revision\|BR-134]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1577:BuildProjectScenario_Given_TheSettingsAndAResult_Then_TheScenarioHoldsThem; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1617:SimulationSettings_Given_AChangeOrAResult_Then_TheScenarioIsModifiedAndALoadLeavesItAsItWas |
| Channel | UI |

## AC-21.03 Fixed seed repeats the result

| Field | Value |
|---|---|
| Kind | alternative |
| Given | new seed each run off, seed 11 |
| When | the Planner runs twice |
| Then | same mean, standard deviation, percentiles and path labels |
| Rules | [[Derivations#BR-129 Simulation Seed Choice\|BR-129]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:596:RunSimulationAsync_Given_TheSameSeedTwice_Then_GivesTheSameResult |
| Channel | UI |

## AC-21.04 New seed each run draws and saves a seed

| Field | Value |
|---|---|
| Kind | alternative |
| Given | new seed each run on, seed 42 |
| When | the Planner runs |
| Then | the seed changes from 42 and is written to the scenario settings; that seed with new seed off repeats the mean and percentiles |
| Rules | [[Derivations#BR-129 Simulation Seed Choice\|BR-129]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1837:RunSimulationAsync_Given_NewSeedEachRun_Then_TheSeedOfTheRunIsSaved; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:616:RunSimulationAsync_Given_ARandomSeed_Then_ShowsTheSeedItUsedAndThatSeedRepeatsTheResult |
| Channel | UI |

## AC-21.05 Target finish gives the probability

| Field | Value |
|---|---|
| Kind | alternative |
| Given | target finish time 10 000 days; or a target date of project start + 41 days (every day a working day) |
| When | the Planner runs |
| Then | target probability = 1.0 and a target probability statistic is shown; a target date resolves to 42 days and the date stays in the settings |
| Rules | [[Calculations#BR-037 Target Date Finish Time\|BR-037]], [[Calculations#BR-130 Simulation Finish Statistics\|BR-130]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:640:RunSimulationAsync_Given_ATarget_Then_TheStatisticsHaveTheChanceOfMeetingIt; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1146:TargetFinishTime_Given_SettingsWithATargetDate_Then_IsTheDaysUpToTheEndOfThatDate |
| Channel | UI |

## AC-21.06 Iterations out of range

| Field | Value |
|---|---|
| Kind | error |
| Given | iterations 0, -5 or 1 000 001 |
| When | the Planner clicks Run |
| Then | one error dialog "The number of iterations must be from 1 to {0}." ({0} = 1 000 000); no result; not running |
| Rules | [[Limits#BR-125 Simulation Iterations Range\|BR-125]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1002:RunSimulationAsync_Given_AnIterationCountOutOfRange_Then_ReportsItAndRunsNothing |
| Channel | UI |

## AC-21.07 Shape not above zero

| Field | Value |
|---|---|
| Kind | error |
| Given | Modified Beta-PERT with shape 0.0, -1.0 or NaN |
| When | the Planner clicks Run |
| Then | one error dialog "The shape value must be a number above 0."; no result |
| Rules | [[Validations#BR-126 Modified Beta Shape Positive\|BR-126]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1019:RunSimulationAsync_Given_AShapeValueThatIsNotAboveZero_Then_ReportsItAndRunsNothing |
| Channel | UI |

## AC-21.08 Plan with compilation errors or no activities

| Field | Value |
|---|---|
| Kind | error |
| Given | activities 1 and 2 depend on each other (compile error); or a scenario with no activities |
| When | the Planner clicks Run |
| Then | error "The plan has compilation errors, and cannot be simulated." and Run cannot execute; or error "The plan has no activities to simulate."; no result |
| Rules | [[State#BR-127 Simulation Needs Compiled Plan With Activities\|BR-127]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1034:RunSimulationAsync_Given_APlanWithCompilationErrors_Then_ReportsItAndTheCommandCannotRun; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1056:RunSimulationAsync_Given_APlanWithNoActivities_Then_ReportsIt |
| Channel | UI |

## AC-21.09 Cancel a running simulation

| Field | Value |
|---|---|
| Kind | alternative |
| Given | an earlier result, then a run of 1 000 000 iterations in progress |
| When | the Planner clicks Cancel |
| Then | not running; status "Cancelled"; the earlier result is kept unchanged; no error |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:957:CancelSimulation_Given_ARunInProgress_Then_StopsItAndKeepsTheEarlierResult; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1525:RunSimulationAsync_Given_ATokenThatIsCancelledWhileItRuns_Then_StopsBeforeItsLastIteration |
| Channel | UI |

## AC-21.10 Second run while running is ignored

| Field | Value |
|---|---|
| Kind | edge |
| Given | a run of 1 000 000 iterations in progress |
| When | Run is requested again |
| Then | the second request returns at once, the first keeps running, no error |
| Rules | [[State#BR-127 Simulation Needs Compiled Plan With Activities\|BR-127]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:981:RunSimulationAsync_Given_ARunInProgress_Then_AnotherRunDoesNothing |
| Channel | UI |

## AC-21.11 Scenario loaded or reset during the run

| Field | Value |
|---|---|
| Kind | edge |
| Given | a run in progress |
| When | another scenario loads, or the scenario resets before the result is stored |
| Then | the run stops; no summary in panel or core; status "Cancelled"; no error |
| Rules | [[State#BR-134 Simulation Result Belongs To Revision\|BR-134]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:1729:ProcessProjectScenario_Given_ARunInProgress_Then_TheRunStopsAndLeavesNoResult; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:903:RunSimulationAsync_Given_AScenarioThatResetsWhileTheRunGivesItsResult_Then_TheNewScenarioDoesNotGetTheResult; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelSimulationSummaryTests.cs:33:TrySetSimulationSummary_Given_AScenarioThatResetSinceTheRevision_Then_NothingIsWritten |
| Channel | UI |

## AC-21.12 Iterations that miss a maximum latest finish

| Field | Value |
|---|---|
| Kind | edge |
| Given | chain of 3 where activity 3 has maximum latest finish time 10 and activity 2 can take up to 12 days; 200 iterations, seed 7 |
| When | the Planner runs |
| Then | 0 < failed < 200; statistics rows "Failed iterations" and "...: Activity 3" with count and share; a warning row; activity 3 listed with its misses |
| Rules | [[Calculations#BR-130 Simulation Finish Statistics\|BR-130]], [[Calculations#BR-133 Activity Criticality Index\|BR-133]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:686:RunSimulationAsync_Given_AMaximumThatSomeIterationsMiss_Then_TheStatisticsSayHowManyFailedAndWhy |
| Channel | UI |

## AC-21.13 Progress reported up to all iterations

| Field | Value |
|---|---|
| Kind | edge |
| Given | iterations 2000 |
| When | the run reports progress |
| Then | every report is 1..2000 and the last maximum is 2000; an observer that throws does not stop the run |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:310:RunSimulationWithSavedSeedAsync_Given_AnObserver_Then_IsToldHowManyIterationsHaveRunUpToAllOfThem; test/Zametek.ViewModel.ProjectPlan.Tests/SimulationChartManagement/SimulationChartManagerViewModelTests.cs:326:RunSimulationWithSavedSeedAsync_Given_AnObserverThatThrows_Then_TheRunStillFindsItsResult |
| Channel | UI |
