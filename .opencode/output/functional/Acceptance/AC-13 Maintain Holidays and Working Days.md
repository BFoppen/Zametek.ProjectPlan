# AC-13 Maintain Holidays and Working Days

Acceptance criteria of [[UC13 Maintain Holidays and Working Days|UC13]]. Overview: [[ACCEPTANCE]].

## AC-13.01 Weekends mode moves day 0 to Monday

| Field | Value |
|---|---|
| Kind | main |
| Given | scenario in mode None, requested start Saturday 2023-04-29, effective start = that Saturday |
| When | Planner sets Non-Working Days to Weekends (DisplaySettingsViewModel.NonWorkingDayMode = Weekends; MainViewModel.cs:478:ChangeNonWorkingDayModeAsync) |
| Then | requested start stays 2023-04-29; effective start (day 0) = Monday 2023-05-01; every activity ProjectStart = 2023-05-01 |
| Rules | [[Derivations#BR-019 Non-Working Day Mode Selects Calendar\|BR-019]], [[Calculations#BR-022 Effective Project Start\|BR-022]], [[State#BR-024 Calendar Change Recounts Activity Dates\|BR-024]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEffectiveProjectStartTests.cs:94:NonWorkingDayMode_Given_AStartOnASaturday_Then_TheActivitiesCountFromTheMondayAfter |
| Channel | UI |

## AC-13.02 Holiday change requests compile

| Field | Value |
|---|---|
| Kind | main |
| Given | an open scenario |
| When | holiday settings or Non-Working Day mode change (manager add/edit/duplicate/delete all call UpdateHolidaySettingsToCore, HolidaySettingsManagerViewModel.cs:335) |
| Then | CompilationRequestRevision moves (compile requested) |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]], [[State#BR-024 Calendar Change Recounts Activity Dates\|BR-024]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/RevisionCounterTests.cs:191:CompilationRequestRevision_Given_AChangeOfWhatACompilationReads_Then_ItMoves |
| Channel | UI |

## AC-13.03 Custom holiday on start moves effective start and back

| Field | Value |
|---|---|
| Kind | main |
| Given | mode CustomCalendar, no holidays, requested start Monday 2023-05-01 |
| When | a holiday StartDateTime 2023-05-01, rule FREQ=DAILY;COUNT=1 is set; then the holiday list is emptied |
| Then | effective start = 2023-05-02 while the holiday exists, requested start stays 2023-05-01; after removal effective start = 2023-05-01 again |
| Rules | [[Derivations#BR-019 Non-Working Day Mode Selects Calendar\|BR-019]], [[Calculations#BR-022 Effective Project Start\|BR-022]], [[State#BR-024 Calendar Change Recounts Activity Dates\|BR-024]], [[Derivations#BR-030 Holiday Rule Anchor Date\|BR-030]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEffectiveProjectStartTests.cs:77:HolidaySettings_Given_AHolidayOnTheRequestedStart_Then_TheEffectiveStartMovesAndComesBack |
| Channel | UI |

## AC-13.04 Activity date recounted before setter returns

| Field | Value |
|---|---|
| Kind | main |
| Given | mode CustomCalendar (empty), one activity with minimum earliest start date Thursday = day 3 from Monday |
| When | holiday on Tuesday added (or, with the holiday present, mode switched None -> CustomCalendar) |
| Then | activity MinimumEarliestStartTime = 2 before the setter returns |
| Rules | [[State#BR-024 Calendar Change Recounts Activity Dates\|BR-024]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityDateTimeDeliveryTests.cs:68:HolidaySettingsChange_IsAppliedToTheActivityBeforeTheSetterReturns; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityDateTimeDeliveryTests.cs:91:NonWorkingDayModeChange_IsAppliedToTheActivityBeforeTheSetterReturns |
| Channel | UI |

## AC-13.05 Recurring holiday set in dialog

| Field | Value |
|---|---|
| Kind | alternative |
| Given | holiday dialog open (EditManagedHolidayAsync, HolidaySettingsManagerViewModel.cs:237), manager started |
| When | Planner picks frequency Weekly and ticks Friday |
| Then | rule = FREQ=WEEKLY;BYDAY=FR at once (no pending delivery); on OK the manager writes StartDateTime and RecurrencePattern to the holiday (HolidaySettingsManagerViewModel.cs:269-284) |
| Rules | [[Limits#BR-032 Holiday Dialog Input Bounds\|BR-032]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/HolidaySettingsManagement/HolidaySettingsManagerStartTests.cs:59:RecurrenceRule_Given_AStartedEditViewModel_Then_EachChangeIsInTheRuleWithNoDelivery |
| Channel | UI |

## AC-13.06 Dialog cancelled

| Field | Value |
|---|---|
| Kind | alternative |
| Given | holiday dialog open |
| When | Planner cancels |
| Then | holiday not changed, no update to core (HolidaySettingsManagerViewModel.cs:262-265 returns) |
| Rules | - |
| Evidence | no test |
| Channel | UI |

## AC-13.07 Mode None ignores calendar

| Field | Value |
|---|---|
| Kind | alternative |
| Given | mode None, requested start Saturday 2023-04-29 |
| When | scenario loaded / compiled |
| Then | effective start = Saturday 2023-04-29 |
| Rules | [[Derivations#BR-019 Non-Working Day Mode Selects Calendar\|BR-019]], [[Calculations#BR-022 Effective Project Start\|BR-022]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEffectiveProjectStartTests.cs:69:ProcessProjectScenario_Given_AStartOnASaturdayWithNoNonWorkingDays_Then_TheEffectiveStartIsThatSaturday; test/Zametek.ViewModel.ProjectPlan.Tests/Miscellaneous/DateTimeCalculatorTests.cs:35:AddDays_None_PositiveN_AddsCalendarDays |
| Channel | all |

## AC-13.08 Every-day rule cleared in dialog

| Field | Value |
|---|---|
| Kind | edge |
| Given | holiday dialog |
| When | Planner builds FREQ=DAILY, interval 1, no end |
| Then | rule replaced by empty rule (no recurrence), silent (HolidayEditViewModel.cs:632-635) |
| Rules | [[Constraints#BR-031 Every-Day Rule Cleared In Dialog\|BR-031]] |
| Evidence | no test |
| Channel | UI |

## AC-13.09 Calendar with no working day fails compile

| Field | Value |
|---|---|
| Kind | error |
| Given | mode CustomCalendar, holiday FREQ=DAILY from start Monday 2023-05-01 (or from 2023-05-03, working days stop) |
| When | scenario compiled |
| Then | compile ends within a minute with exactly one error P0080; effective start stays 2023-05-01 |
| Rules | [[Limits#BR-025 Calendar Must Have Working Days\|BR-025]], [[Calculations#BR-022 Effective Project Start\|BR-022]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEffectiveProjectStartTests.cs:132:ProcessProjectScenario_Given_ACalendarWithNoWorkingDay_Then_TheCompileFailsWithP0080; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEffectiveProjectStartTests.cs:148:ProcessProjectScenario_Given_ACalendarWhoseWorkingDaysStop_Then_TheCompileFailsWithP0080 |
| Channel | all |

## AC-13.10 New scenario default calendar

| Field | Value |
|---|---|
| Kind | edge |
| Given | app setting DefaultNonWorkingDayMode = CustomCalendar (then Weekends) |
| When | new empty scenario created |
| Then | scenario mode = the default; holidays = 3 defaults with Ids 1, 2, 3 |
| Rules | [[Derivations#BR-020 Default Non-Working Day Mode\|BR-020]], [[Derivations#BR-021 Default Holidays\|BR-021]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelScenarioTests.cs:49:CreateEmptyProjectScenario_Given_TheDefaultsOfTheDisplay_Then_TheDisplaySettingsHoldThem; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelScenarioTests.cs:28:CreateEmptyProjectScenario_Then_ItHoldsNoActivitiesAndTheDefaultSettings |
| Channel | UI |

## AC-13.11 Rule not allowed blocks file

| Field | Value |
|---|---|
| Kind | error |
| Given | a file with holiday rule FREQ=SECONDLY or FREQ=DAILY;BYHOUR=9, or 1,001 holidays |
| When | file opened (desktop) or loaded (zpp/serve) |
| Then | refused: engine reports NotAllowed at .../HolidaySettings/Holidays/{i}/RecurrencePattern "must repeat each day or less often ..."; desktop message Message_ProjectTooManyHolidays for 1,001 holidays |
| Rules | [[Validations#BR-027 Holiday Rule Frequency At Least Daily\|BR-027]], [[Validations#BR-028 Holiday Rule Readable By Calendar\|BR-028]], [[Limits#BR-026 Maximum Holiday Count\|BR-026]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/PlanCheckTests.cs:356:FindScenarioProblems_Given_AHolidayRuleThatRepeatsMoreOftenThanEachDay_Then_NotAllowedAtItsRule; test/Zametek.ViewModel.ProjectPlan.Tests/HolidaySettingsManagement/HolidayRuleCheckTests.cs:41:IsAllowed_Given_ARuleThatRepeatsMoreOftenThanEachDay_Then_False; test/Zametek.ViewModel.ProjectPlan.Tests/HolidaySettingsManagement/HolidayRuleCheckTests.cs:194:FindProblem_Given_MoreHolidaysThanTheCalendarTakes_Then_TheScenarioAndTheCount |
| Channel | all |
