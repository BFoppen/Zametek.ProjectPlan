# AC-08 Estimate Activities

Acceptance criteria of [[UC08 Estimate Activities|UC08]]. Overview: [[ACCEPTANCE]].

## AC-08.01 PERT duration from three estimates

| Field | Value |
|---|---|
| Kind | main |
| Given | activity with Duration 10 (no own estimates) |
| When | Planner enters Optimistic 4 (P follows ML 10), or Pessimistic 22 (O follows ML) |
| Then | O 4: Own O = 4, P = 10, Duration = (4 + 40 + 10 + 3) div 6 = 9, StandardDeviation = 1.0, HasOwnEstimates; P 22: Duration = 12. Formula examples: (4,5,12) -> 6; (0,0,3) -> 1; (0,0,2) -> 0 |
| Rules | [[Calculations#BR-073 PERT Expected Duration\|BR-073]], [[Calculations#BR-074 PERT Standard Deviation\|BR-074]], [[Derivations#BR-078 Own Estimate Follows Most Likely\|BR-078]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:362:OptimisticDuration_WhenSet_Then_ItIsTheActivitysOwnAndTheExpectedDurationMoves; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:380:PessimisticDuration_WhenSet_Then_ItIsTheActivitysOwnAndTheExpectedDurationMoves; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:42:ExpectedDuration_Given_Estimates_Then_IsThePertMeanRoundedToTheNearestDayWithHalvesUp; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:112:StandardDeviation_Given_OptimisticAndPessimistic_Then_IsASixthOfTheirDifference |
| Channel | UI |

## AC-08.02 Most likely only, no uncertainty

| Field | Value |
|---|---|
| Kind | main |
| Given | activity with Duration 7, no own O/P |
| When | Planner sets Most Likely 12 (or Duration 9) |
| Then | ML 12: Duration 12, O = P = 12, HasOwnEstimates false; Duration 9 sets ML to 9 |
| Rules | [[Derivations#BR-078 Own Estimate Follows Most Likely\|BR-078]], [[Derivations#BR-081 Duration Edit Sets Most Likely\|BR-081]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:303:MostLikelyDuration_WhenSet_Then_TheDurationAndTheOtherEstimatesFollowIt; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:332:Duration_WhenSet_Then_SetsTheMostLikelyDuration; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:287:Activity_Given_ADurationAndNoEstimates_Then_ItIsAnActivityWithNoUncertainty |
| Channel | UI |

## AC-08.03 Most likely pulls crossed estimates

| Field | Value |
|---|---|
| Kind | edge |
| Given | activity O 4, ML 10, P 16 (own) |
| When | Planner sets Most Likely 3, then 20 |
| Then | ML 3: own O = 3, own P = 16; ML 20: own P = 20, own O stays 3, Duration = Expected(3, 20, 20). An own O not crossed stays (O 4, ML 14: O 4, P follows to 14, Duration 12) |
| Rules | [[Derivations#BR-079 Most Likely Pulls Crossed Estimates\|BR-079]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:410:MostLikelyDuration_Given_AValueThatCrossesAnEstimateTheUserGave_Then_ThatEstimateMovesToIt; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:394:MostLikelyDuration_Given_ValuesOfTheActivitysOwn_Then_ThoseThatFollowItMoveWithItAndThoseOfItsOwnStay; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:161:PullToMostLikely_Given_ANewMostLikely_Then_AValueThatItCrossedMovesToIt |
| Channel | UI |

## AC-08.04 Negative or zero most likely makes a milestone

| Field | Value |
|---|---|
| Kind | edge |
| Given | activity Duration 7 (or O 4, ML 10, P 16) |
| When | Planner sets Most Likely -4 or 0 |
| Then | ML = 0, Duration = 0, IsDummy (milestone); own O and P become 0; no error message |
| Rules | [[Constraints#BR-077 Negative Most Likely Becomes Zero\|BR-077]], [[Derivations#BR-079 Most Likely Pulls Crossed Estimates\|BR-079]], [[Derivations#BR-085 Milestone Is Zero Duration\|BR-085]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:319:MostLikelyDuration_Given_ANegativeValue_Then_IsZero; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:437:MostLikelyDuration_Given_Zero_Then_TheEstimatesTheUserGaveAreZeroToo |
| Channel | UI |

## AC-08.05 Optimistic out of range

| Field | Value |
|---|---|
| Kind | error |
| Given | activity ML 10 |
| When | Planner types Optimistic 15 or -3 |
| Then | stored 10 resp. 0; cell error "Optimistic must be between 0 and Most Likely"; typing 5 clears the error |
| Rules | [[Constraints#BR-075 Estimate Ordering Rule\|BR-075]], [[Validations#BR-076 Out Of Range Estimate Error\|BR-076]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:598:OptimisticDuration_Given_AValueOutsideTheRule_Then_IsLimitedToItAndTheActivityReportsAnError |
| Channel | UI |

## AC-08.06 Pessimistic below most likely

| Field | Value |
|---|---|
| Kind | error |
| Given | activity ML 10 |
| When | Planner types Pessimistic 6 |
| Then | stored 10 (own P = 10); cell error "Pessimistic must be >= Most Likely"; typing 12 clears the error |
| Rules | [[Constraints#BR-075 Estimate Ordering Rule\|BR-075]], [[Validations#BR-076 Out Of Range Estimate Error\|BR-076]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:617:PessimisticDuration_Given_AValueBelowMostLikely_Then_IsLimitedToItAndTheActivityReportsAnError |
| Channel | UI |

## AC-08.07 Estimate on a milestone

| Field | Value |
|---|---|
| Kind | error |
| Given | milestone (Duration 0) |
| When | Planner types Pessimistic 5 |
| Then | P stays 0, Duration 0; cell error "Optimistic and Pessimistic must be 0 when Most Likely is 0" |
| Rules | [[Validations#BR-076 Out Of Range Estimate Error\|BR-076]], [[Derivations#BR-085 Milestone Is Zero Duration\|BR-085]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:636:OptimisticAndPessimisticDuration_Given_AMilestone_Then_MustBeZero |
| Channel | UI |

## AC-08.08 Expected duration breaks constraint window

| Field | Value |
|---|---|
| Kind | error |
| Given | activity Duration 2, minimum earliest start 3, maximum latest finish 8 |
| When | Planner sets Most Likely 6, then 5 |
| Then | 6: errors on Most Likely and Duration cells; 5: both errors gone |
| Rules | [[Constraints#BR-064 Constraint Window Fits Duration\|BR-064]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:650:MostLikelyDuration_Given_ALongerDurationThanTheConstraintsAllow_Then_ReportsTheErrorOnMostLikelyAndOnDuration |
| Channel | UI |

## AC-08.09 Reset estimates of selected rows

| Field | Value |
|---|---|
| Kind | alternative |
| Given | activities 1 and 2 with ML 10, O 2, P 12 (Duration 9); activity 3 Duration 5; rows 1 and 3 selected; Reset disabled with no selection |
| When | Planner runs Reset Estimates |
| Then | activity 1: own O/P null, Duration 10, O/P field errors cleared; activity 2 unchanged (O 2, P 12, Duration 9); scenario updated; auto-compile runs. Only activities without own estimates selected: nothing changes, scenario not marked updated |
| Rules | [[State#BR-080 Reset Estimates\|BR-080]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:526:ResetActivityEstimates_Given_SomeActivities_Then_OnlyThoseActivitiesFollowMostLikelyAgain; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:500:ResetEstimates_Then_OptimisticAndPessimisticFollowMostLikelyAgain; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:550:ResetActivityEstimates_Given_ActivitiesThatHaveNoEstimatesOfTheirOwn_Then_NothingChangesAndThePlanIsNotMarkedAsUpdated; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:562:ResetEstimatesCommand_Given_ASelection_Then_ResetsTheSelectedActivities; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:579:ResetEstimatesCommand_Given_NoSelection_Then_CannotExecute |
| Channel | UI |

## AC-08.10 Gantt drag shifts all estimates

| Field | Value |
|---|---|
| Kind | alternative |
| Given | activity O 4, ML 10, P 16 (Duration 10) |
| When | Planner Shift-drags the bar end to 13 days, or to 2 days |
| Then | 13: O 7, ML 13, P 19, Duration 13, scenario updated; 2: stops at shortest, O 0, ML 6, P 12, Duration 6 |
| Rules | [[Calculations#BR-082 Gantt Drag Shifts All Estimates\|BR-082]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:458:SetActivityDuration_Given_AnActivityWithEstimates_Then_MovesThemAllAndTheDurationIsTheOneAskedFor; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:480:SetActivityDuration_Given_ADurationShorterThanTheEstimatesAllow_Then_TheActivityHasTheShortest |
| Channel | UI |
