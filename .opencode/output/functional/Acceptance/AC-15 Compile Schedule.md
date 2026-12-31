# AC-15 Compile Schedule

Acceptance criteria of [[UC15 Compile Schedule|UC15]]. Overview: [[ACCEPTANCE]].

## AC-15.01 Manual compile publishes schedule

| Field | Value |
|---|---|
| Kind | main |
| Given | loaded scenario of 12 chained activities, no errors |
| When | Planner chooses Compile > Compile |
| Then | trackers revised first, then compile; every activity gets EST, LFT and resources; each EST >= predecessor EFT; network duration = max LFT - min EST |
| Rules | [[State#BR-042 Manual Compile Always Runs\|BR-042]], [[Calculations#BR-051 Slack And Critical Path\|BR-051]], [[Constraints#BR-052 Compile Writes Only Calculated Values\|BR-052]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelCompilationTests.cs:33:RunCompile_Then_PublishesResultsToTheActivities; test/Zametek.View.ProjectPlan.Tests/TrackingManagement/TrackerRevisionTests.cs:139:CompileCommand_Given_NoAutomaticCompilation_Then_TheTrackersAreRevisedBeforeTheCompilation |
| Channel | UI |

## AC-15.02 Auto compile on edit

| Field | Value |
|---|---|
| Kind | alternative |
| Given | Auto Compile on |
| When | Planner commits an activity edit |
| Then | trackers revised and a compile requested; several edits during a running compile give exactly one follow-up compile with all edits, outputs not stale |
| Rules | [[State#BR-041 Auto Compile On Edit\|BR-041]], [[Derivations#BR-043 Compile Input Changes\|BR-043]], [[State#BR-169 Tracker Edit Triggers Recompile\|BR-169]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:121:UpdateManagedActivities_Given_AutomaticCompilation_Then_ACompilationIsRequested; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelOffLockTests.cs:158:RunAutoCompile_Given_EditsDuringACompilation_Then_OneFollowUpTakesThemAll |
| Channel | UI |

## AC-15.03 Auto compile off

| Field | Value |
|---|---|
| Kind | alternative |
| Given | Auto Compile off |
| When | Planner edits, then switches Auto Compile on |
| Then | no tracker revision, no compile; switching on compiles nothing (next edit does) |
| Rules | [[State#BR-041 Auto Compile On Edit\|BR-041]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:135:UpdateManagedActivities_Given_NoAutomaticCompilation_Then_TheTrackersAreNotRevised; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelOffLockTests.cs:608:AutoCompile_Given_EditsMadeWhileItWasOff_Then_SwitchingItOnCompilesNothing |
| Channel | UI |

## AC-15.04 Edit during compile

| Field | Value |
|---|---|
| Kind | edge |
| Given | compile running on a snapshot |
| When | Planner commits an edit (+7 days on activity 3) before it ends |
| Then | result published but HasStaleOutputs true; Auto Compile off: no further compile; Auto Compile on: compiles again before return, stale cleared |
| Rules | [[Constraints#BR-046 Stale Results Are Dropped Or Flagged\|BR-046]], [[State#BR-048 Unsaved And Stale Flags\|BR-048]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelOffLockTests.cs:125:RunCompile_Given_AnEditCommittedDuringIt_Then_TheResultsArePublishedAsStale; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelOffLockTests.cs:261:RunCompile_Given_AutoCompileOff_Then_AnEditDuringItIsNotCompiledAfter; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelOffLockTests.cs:197:RunCompile_Given_AutoCompileOnAndAnEditDuringIt_Then_ItCompilesAgainBeforeItReturns |
| Channel | UI |

## AC-15.05 Stale result dropped

| Field | Value |
|---|---|
| Kind | edge |
| Given | compile held on a snapshot |
| When | another scenario is loaded, the scenario is reset, or a newer compile publishes first |
| Then | held result dropped; activities keep values of the current compilation |
| Rules | [[Constraints#BR-046 Stale Results Are Dropped Or Flagged\|BR-046]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelOffLockTests.cs:288:RunCompile_Given_AScenarioLoadedDuringIt_Then_TheResultsAreDropped; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelOffLockTests.cs:328:RunCompile_Given_AResetDuringIt_Then_TheResultsAreDropped; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelOffLockTests.cs:359:RunCompile_Given_ANewerCompilationPublishedFirst_Then_TheOlderResultsAreDropped |
| Channel | UI |

## AC-15.06 Compile timeout

| Field | Value |
|---|---|
| Kind | error |
| Given | compile timeout 1000 ms (desktop default 5000 ms) |
| When | compile runs longer |
| Then | GraphCompilationTimeoutException; previous results stay, HasStaleOutputs true, Auto Compile switched off, error logged once; CLI exit code 4; server 422 CompilationTimedOut |
| Rules | [[Limits#BR-044 Compile Timeout\|BR-044]], [[State#BR-045 Timeout Keeps Previous Results And Turns Auto Compile Off\|BR-045]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelLoadFailureTests.cs:170:ProcessProjectScenario_Given_ACompilationThatOutlastsTheWatchdog_Then_TheScenarioIsWholeAndHasItsId; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelLoadFailureTests.cs:189:ProcessProjectScenario_Given_ACompilationThatOutlastsTheWatchdog_Then_ItIsLoggedOnce; test/Zametek.ViewModel.ProjectPlan.Tests/Miscellaneous/CompilationTimeoutHelperTests.cs:98:Run_Given_ACompilationThatOutlastsTheBudget_Then_ThrowsTheTimeoutExceptionOfThatBudget; test/Zametek.ProjectPlan.CommandLine.Tests/Console/JobConsoleHelperTests.cs:539:WriteFailureAsync_Given_ACompilationThatRanOutOfTime_Then_SaysSoAndExitsWithTheTimeoutCode; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:338:Compile_Given_ACompilationThatRunsOutOfTime_Then_UnprocessableWithExitCode4 (manual Compile error dialog: no test) |
| Channel | all |

## AC-15.07 Compilation errors suppress outputs

| Field | Value |
|---|---|
| Kind | error |
| Given | activities 1 and 2 depend on each other (or dependency on 999) |
| When | plan is compiled |
| Then | HasCompilationErrors true; arrow and vertex graph empty; network metrics null; error list (P0010 / P0020) shown; server 422 with code and detail |
| Rules | [[State#BR-047 Compilation Errors Suppress Outputs\|BR-047]], [[Constraints#BR-059 Dependency Must Reference Existing Activity\|BR-059]], [[Constraints#BR-060 No Circular Dependencies\|BR-060]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelOutputTests.cs:33:ProcessProjectScenario_Given_APlanWithCompilationErrors_Then_ItsGraphsAreEmpty; test/Zametek.ViewModel.ProjectPlan.Tests/Services/MetricCalculationServiceTests.cs:209:BuildNetworkMetrics_Given_CompilationErrors_Then_EverythingIsNull; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:119:Compile_Given_APlanThatDoesNotCompile_Then_UnprocessableListingTheCompilersErrors |
| Channel | all |

## AC-15.08 Values outside limits

| Field | Value |
|---|---|
| Kind | edge |
| Given | MostLikelyDuration int.MaxValue, or calendar with no working day |
| When | plan is compiled |
| Then | compile error P0080 |
| Rules | [[Limits#BR-066 Constraint Values Within Limits\|BR-066]], [[Limits#BR-086 Duration Within Graph Limits\|BR-086]], [[Limits#BR-025 Calendar Must Have Working Days\|BR-025]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:70:RunCompile_Given_AMostLikelyDurationOfTheLargestWholeNumber_Then_TheCompileGivesP0080; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEffectiveProjectStartTests.cs:132:ProcessProjectScenario_Given_ACalendarWithNoWorkingDay_Then_TheCompileFailsWithP0080 |
| Channel | UI |

## AC-15.09 Automatic work failure keeps auto compile

| Field | Value |
|---|---|
| Kind | error |
| Given | Auto Compile on |
| When | an automatic compile (or output build) throws a non-timeout exception |
| Then | no dialog; HasStaleOutputs true; Auto Compile stays on; next edit compiles and clears stale |
| Rules | [[State#BR-055 Automatic Work Failure Keeps Auto Compile\|BR-055]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelSubscriptionFaultTests.cs:67:AutoCompile_Given_ACompilationThatFails_Then_TheNextEditStillCompiles; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelSubscriptionFaultTests.cs:18:BuildCascade_Given_AnOutputThatFails_Then_TheNextCompilationStillBuildsItsOutputs |
| Channel | UI |

## AC-15.10 Unmet constraint after compile

| Field | Value |
|---|---|
| Kind | error |
| Given | MLF date before project start (day 0) on an activity that takes time |
| When | plan is compiled |
| Then | C0010 reported; CLI exit code 3; warning names the date |
| Rules | [[Validations#BR-068 Constraints Met After Compile\|BR-068]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:714:Main_Given_AMaximumFinishDateBeforeTheStart_Then_C0010AndAWarningThatNamesTheDate; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:371:Main_Given_AMaximumLatestFinishTimeThatAMilestoneCannotMeet_Then_ExitCompilationErrors |
| Channel | CLI |
