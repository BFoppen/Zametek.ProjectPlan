# AC-09 Define Dependencies and Constraints

Acceptance criteria of [[UC09 Define Dependencies and Constraints|UC09]]. Overview: [[ACCEPTANCE]].

## AC-09.01 Valid dependency text

| Field | Value |
|---|---|
| Kind | main |
| Given | activity 5 open in the grid |
| When | Planner types "3, 1,2 , 3" as dependencies |
| Then | ids parsed as 1,2,3 (whitespace stripped, duplicates dropped, sorted); written to the plan graph as user links |
| Rules | [[Validations#BR-056 Dependency Text Format\|BR-056]], [[Derivations#BR-058 Dependency Ids Distinct And Sorted\|BR-058]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/DependenciesStringValidationRuleTests.cs:16:Validate_Given_IdsThatAnIntHolds_Then_TheIdsInOrderOnce; test/Zametek.ViewModel.ProjectPlan.Tests/GraphCompilers/VertexGraphCompilerTests.cs:56:SetUserDependencies_Given_ADependencyOfTheUser_Then_TheLinkAndTheDependencyAreThere |
| Channel | UI |

## AC-09.02 Planning dependency links like a dependency

| Field | Value |
|---|---|
| Kind | alternative |
| Given | activities 1 and 2 |
| When | Planner types "1" as planning dependency of 2 |
| Then | 2 holds PlanningDependencies {1}, Dependencies empty, graph has link 1 -> 2 |
| Rules | [[Calculations#BR-061 Planning Dependencies Schedule Like Dependencies\|BR-061]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/GraphCompilers/VertexGraphCompilerTests.cs:75:SetUserDependencies_Given_APlanningDependencyOfTheUser_Then_TheLinkAndThePlanningDependencyAreThere; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelIsolatedTests.cs:84:IsIsolated_Given_APlanningDependencyIsEnteredAndThenTakenAway_Then_BothAreIsolatedAgainAfterTheCompilation |
| Channel | UI |

## AC-09.03 Bad or self dependency text ignored

| Field | Value |
|---|---|
| Kind | error |
| Given | activity 5 with existing dependencies |
| When | Planner types "1;2", "-1", "1,,2", "2147483648" or "1,5" |
| Then | rule returns no ids with "Invalid format" (or "Self dependency" for "1,5"); grid keeps previous dependencies, no message shown (SetError commented out, ManagedActivityViewModel.cs:620-627) |
| Rules | [[Validations#BR-056 Dependency Text Format\|BR-056]], [[Constraints#BR-057 No Self Dependency\|BR-057]], [[Validations#BR-072 Self Dependency Refused By Graph Builder\|BR-072]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/DependenciesStringValidationRuleTests.cs:28:Validate_Given_AnIdThatAnIntDoesNotHold_Then_AnInvalidFormatAndNoThrow; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/DependenciesStringValidationRuleTests.cs:40:Validate_Given_ATextThatThePatternRefuses_Then_AnInvalidFormat; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/DependenciesStringValidationRuleTests.cs:46:Validate_Given_TheIdOfTheActivityItself_Then_ASelfDependency (rule level only; kept-previous / no message in grid: no test) |
| Channel | UI |

## AC-09.04 Dependency on missing or circular activity

| Field | Value |
|---|---|
| Kind | error |
| Given | activity 1 depends on 999; activities 2 and 3 depend on each other |
| When | plan is compiled |
| Then | errors P0010 "999 is invalid but referenced by: 1" and P0020 "3 -> 2"; no schedule; CLI exit code 3 |
| Rules | [[Constraints#BR-059 Dependency Must Reference Existing Activity\|BR-059]], [[Constraints#BR-060 No Circular Dependencies\|BR-060]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/JobRunnerTests.cs:694:RunAsync_Given_APlanWithTwoKindsOfError_Then_ListsBothInTheOrderTheyArePrinted; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:351:Main_Given_BrokenDependencies_Then_ExitCompilationErrors; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelOutputTests.cs:33:ProcessProjectScenario_Given_APlanWithCompilationErrors_Then_ItsGraphsAreEmpty |
| Channel | all |

## AC-09.05 Constraint window smaller than duration

| Field | Value |
|---|---|
| Kind | error |
| Given | activity Duration 2, MES 3, MLF 8 |
| When | Planner sets MostLikely 6 |
| Then | field error "Minimum EST to Maximum LFT must be >= Duration" on MostLikely and Duration; value kept; MostLikely 5 clears it |
| Rules | [[Constraints#BR-064 Constraint Window Fits Duration\|BR-064]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:650:MostLikelyDuration_Given_ALongerDurationThanTheConstraintsAllow_Then_ReportsTheErrorOnMostLikelyAndOnDuration; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ManagedActivityConstraintDateBeforeStartTests.cs:97:MinimumEarliestStartDateTime_Given_AWarningAndAnErrorOfTheConstraints_Then_ADateAfterTheStartRemovesOnlyTheWarning |
| Channel | UI |

## AC-09.06 Minimum free slack with maximum latest finish

| Field | Value |
|---|---|
| Kind | error |
| Given | activity with MLF set |
| When | Planner enters MFS |
| Then | value stored; field error "Cannot set Minimum FS and Maximum LFT at the same time"; compile gives P0030 |
| Rules | [[Constraints#BR-063 Minimum Free Slack Excludes Maximum Latest Finish\|BR-063]] |
| Evidence | no test |
| Channel | UI |

## AC-09.07 Negative minimum free slack

| Field | Value |
|---|---|
| Kind | edge |
| Given | activity in grid |
| When | Planner enters MFS -3 |
| Then | MFS stored as 0 (ManagedActivityViewModel.cs:1102-1105) |
| Rules | [[Derivations#BR-065 Minimum Free Slack Not Negative\|BR-065]] |
| Evidence | no test |
| Channel | UI |

## AC-09.08 Constraint date before project start or on weekend

| Field | Value |
|---|---|
| Kind | edge |
| Given | start 2023-05-01, weekend calendar |
| When | Planner sets MLF date 2022-05-01, or MES date Saturday 2023-05-13 |
| Then | before start: day 0 plus warning on date and number field; Saturday MES: day 10, date Monday 2023-05-15, EST 10 |
| Rules | [[Calculations#BR-036 Constraint Date On Non-Working Day\|BR-036]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ManagedActivityConstraintDateBeforeStartTests.cs:26:MaximumLatestFinishDateTime_Given_ADateBeforeTheStart_Then_DayZeroWithAWarning; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ManagedActivityConstraintDateBeforeStartTests.cs:40:MinimumEarliestStartDateTime_Given_ADateBeforeTheStart_Then_DayZeroWithAWarning; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelConstraintCalendarTests.cs:107:ProcessProjectScenario_Given_AWeekendPlanWithAMinimumEarliestStartDateOnASaturday_Then_TheActivityStartsOnTheMondayAfter |
| Channel | UI |

## AC-09.09 Transitive reduction removes implied links

| Field | Value |
|---|---|
| Kind | alternative |
| Given | compiled plan 1; 2 after [1]; 3 after [1,2] (or 3 after [2] with planning dependency [1]) |
| When | Planner runs Transitive Reduction |
| Then | 3 keeps only {2} (planning dependency removed); a link only a resource gives is not counted; plan compiled again, results of one compilation published |
| Rules | [[Derivations#BR-070 Transitive Reduction Removes Implied Dependencies\|BR-070]], [[Calculations#BR-061 Planning Dependencies Schedule Like Dependencies\|BR-061]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:192:RunTransitiveReduction_Given_ADependencyThatAnotherImplies_Then_ItIsRemovedAndThePlanIsCompiled; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelTransitiveReductionTests.cs:28:RunTransitiveReduction_Given_ADependencyThatAnotherImpliesAndOneThatAResourceGives_Then_TakesAwayTheFirstOnly; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelTransitiveReductionTests.cs:42:RunTransitiveReduction_Given_APlanningDependencyThatAnotherImplies_Then_TakesItAway; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelTransitiveReductionTests.cs:166:RunTransitiveReduction_Then_PublishesTheResultsOfOneCompilation |
| Channel | UI |

## AC-09.10 Transitive reduction refused

| Field | Value |
|---|---|
| Kind | error |
| Given | plan with cycle 1<->2 or dependency on missing 9; or Planner removes 2's dependency on 1 while reduction runs; or reduction compile exceeds 1000 ms timeout |
| When | Planner runs Transitive Reduction |
| Then | error "The plan has compilation errors, ... Nothing was changed." with "<code>: <message>" per error; or "The dependencies of the plan were changed ... Make the transitive reduction again."; or timeout, outputs stale; dependencies unchanged in all cases |
| Rules | [[Derivations#BR-070 Transitive Reduction Removes Implied Dependencies\|BR-070]], [[Limits#BR-044 Compile Timeout\|BR-044]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelTransitiveReductionTests.cs:119:RunTransitiveReduction_Given_APlanThatDoesNotCompile_Then_RefusesWithTheErrorsAndChangesNothing; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelTransitiveReductionTests.cs:143:RunTransitiveReduction_Given_AnActivityThatDependsOnOneThatIsNotThere_Then_RefusesWithTheErrorsAndChangesNothing; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelTransitiveReductionTests.cs:185:RunTransitiveReduction_Given_AnEditWhileItWorks_Then_ChangesNothingAndSaysSo; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelTransitiveReductionTests.cs:210:RunTransitiveReduction_Given_ACompilationThatOutlastsTheWatchdog_Then_AbandonsItAndChangesNothing |
| Channel | UI |
