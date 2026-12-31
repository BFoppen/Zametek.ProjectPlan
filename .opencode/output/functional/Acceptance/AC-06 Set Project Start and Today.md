# AC-06 Set Project Start and Today

Acceptance criteria of [[UC06 Set Project Start and Today|UC06]]. Overview: [[ACCEPTANCE]].

## AC-06.01 Start on a working day

| Field | Value |
|---|---|
| Kind | main |
| Given | plan with weekends off, start Monday 2023-05-01 |
| When | Planner picks 2023-05-01 as project start |
| Then | RequestedProjectStart = ProjectStart = 2023-05-01; WorkStart note empty; compile requested (CompilationRequestRevision moves); finish date moves with the start (+14 days start -> finish +14) |
| Rules | [[Calculations#BR-022 Effective Project Start\|BR-022]], [[Derivations#BR-023 Work Starts On Notice\|BR-023]], [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelStartTests.cs:180:WorkStart_Given_AStartThatIsNotAWorkingDay_Then_TheNoteGivesTheFirstWorkingDay; test/Zametek.ViewModel.ProjectPlan.Tests/Core/RevisionCounterTests.cs:191:CompilationRequestRevision_Given_AChangeOfWhatACompilationReads_Then_ItMoves; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelProjectFinishTests.cs:105:ProjectFinishDate_Given_ProjectStartMoved_Then_MovesWithIt |
| Channel | UI |

## AC-06.02 Start on a non-working day

| Field | Value |
|---|---|
| Kind | alternative |
| Given | NonWorkingDayMode Weekends |
| When | Planner picks Saturday 2023-04-29 |
| Then | picker keeps 2023-04-29; effective start Monday 2023-05-01; note "Work starts on <Label_WorkStartsOn of 2023-05-01>"; saved file has ProjectStart = Saturday, EffectiveProjectStart = Monday |
| Rules | [[Calculations#BR-022 Effective Project Start\|BR-022]], [[Derivations#BR-023 Work Starts On Notice\|BR-023]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelStartTests.cs:180:WorkStart_Given_AStartThatIsNotAWorkingDay_Then_TheNoteGivesTheFirstWorkingDay; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEffectiveProjectStartTests.cs:58:BuildProjectScenario_Given_AStartOnASaturday_Then_TheFileKeepsTheRequestedStartAndHasTheEffectiveOne |
| Channel | UI |

## AC-06.03 Activities count from the effective start

| Field | Value |
|---|---|
| Kind | main |
| Given | weekends off; activity with minimum earliest start date Wed 2023-05-10 |
| When | Planner sets start Saturday 2023-05-06 |
| Then | ProjectStart = Mon 2023-05-08; activity MinimumEarliestStartTime = 2, date stays 2023-05-10 |
| Rules | [[Calculations#BR-022 Effective Project Start\|BR-022]], [[State#BR-024 Calendar Change Recounts Activity Dates\|BR-024]], [[Calculations#BR-035 Date To Working Day Conversion\|BR-035]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEffectiveProjectStartTests.cs:118:RequestedProjectStart_Given_ASaturday_Then_TheActivitiesCountFromTheMondayAfter |
| Channel | UI |

## AC-06.04 No non-working days

| Field | Value |
|---|---|
| Kind | edge |
| Given | NonWorkingDayMode None, start Saturday |
| When | scenario processed |
| Then | effective start = that Saturday (no move) |
| Rules | [[Calculations#BR-022 Effective Project Start\|BR-022]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEffectiveProjectStartTests.cs:69:ProcessProjectScenario_Given_AStartOnASaturdayWithNoNonWorkingDays_Then_TheEffectiveStartIsThatSaturday |
| Channel | UI |

## AC-06.05 Calendar without working day

| Field | Value |
|---|---|
| Kind | error |
| Given | custom calendar where every day from start Mon 2023-05-01 is a day off |
| When | scenario compiles |
| Then | effective start stays requested start (2023-05-01); compile fails with P0080 only |
| Rules | [[Calculations#BR-022 Effective Project Start\|BR-022]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEffectiveProjectStartTests.cs:132:ProcessProjectScenario_Given_ACalendarWithNoWorkingDay_Then_TheCompileFailsWithP0080 |
| Channel | UI |

## AC-06.06 Start out of range on load

| Field | Value |
|---|---|
| Kind | error |
| Given | scenario file with ProjectStart default, or 1899-12-31, or 3000-01-01 |
| When | engine checks the plan (zpp / serve) |
| Then | problem at `<scenario>/ProjectStart`: Required (default) or OutOfRange (outside 1900-01-01..2999-12-31) |
| Rules | [[Validations#BR-033 Project Start Required And In Range\|BR-033]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/PlanCheckTests.cs:41:FindScenarioProblems_Given_NoProjectStart_Then_ItIsRequired; test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/PlanCheckTests.cs:50:FindScenarioProblems_Given_AProjectStartOutsideTheDatesThatTheCalendarCountsFrom_Then_OutOfRange |
| Channel | CLI |

## AC-06.07 Set Today

| Field | Value |
|---|---|
| Kind | main |
| Given | plan with start Mon 2026-01-05, weekends off |
| When | Planner sets Today to Thu 2026-01-08 |
| Then | Today stored (local date); start unchanged; DurationManMonths unchanged (depends on start, not Today); scenario marked updated, no compile request, outputs not stale (CoreViewModel.cs:870-886 trackStaleOutputs false) |
| Rules | [[State#BR-038 Today Is A Local Date\|BR-038]], [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelOutputTests.cs:157:BuildNetworkMetrics_Given_ATodayThatIsNotTheProjectStart_Then_TheDurationInManMonthsIsThatOfTheStart (start-independence only; updated mark / no compile: no test) |
| Channel | UI |

## AC-06.08 Sync Today

| Field | Value |
|---|---|
| Kind | alternative |
| Given | Today set to another date |
| When | Planner presses Sync Today (main view, MainView.axaml:376) |
| Then | Today = machine DateTime.Today (MainViewModel.cs:524), not the calculator clock |
| Rules | [[State#BR-038 Today Is A Local Date\|BR-038]] |
| Evidence | no test |
| Channel | UI |

## AC-06.09 New scenario uses clock day

| Field | Value |
|---|---|
| Kind | edge |
| Given | clock 2026-09-27 20:00 UTC in zone +05:30 |
| When | new core / empty scenario created |
| Then | ProjectStart = Today = 2026-09-28 00:00 +05:30 |
| Rules | [[State#BR-038 Today Is A Local Date\|BR-038]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelClockTests.cs:23:Ctor_Given_AClock_Then_ThePlanStartsOnItsDay; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelClockTests.cs:32:CreateEmptyProjectScenario_Given_AClock_Then_ItStartsOnItsDay |
| Channel | all |

## AC-06.10 Year-one placeholder date

| Field | Value |
|---|---|
| Kind | edge |
| Given | date in year 1 (e.g. file without Today = 0001-01-01), zone +01:00..+14:00 or -07:53 |
| When | converted to local |
| Then | kept at offset +00:00 (no failure); year 2 gets zone offset |
| Rules | [[Derivations#BR-039 Year One Placeholder Offset\|BR-039]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Miscellaneous/DateTimeCalculatorTests.cs:528:GetLocal_Given_TheFirstDayOfDotNetInAZoneEastOfUtc_Then_ItStaysAtOffsetNought; test/Zametek.ViewModel.ProjectPlan.Tests/Miscellaneous/DateTimeCalculatorTests.cs:544:GetLocal_Given_ATimeOfTheYear1InAZoneWestOfUtc_Then_ItStaysAtOffsetNought |
| Channel | all |
