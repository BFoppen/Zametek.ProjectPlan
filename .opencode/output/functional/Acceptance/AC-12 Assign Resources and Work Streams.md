# AC-12 Assign Resources and Work Streams

Acceptance criteria of [[UC12 Assign Resources and Work Streams|UC12]]. Overview: [[ACCEPTANCE]].

## AC-12.01 Bulk edit replaces target lists

| Field | Value |
|---|---|
| Kind | main |
| Given | activities 1 and 2 target resource {1} and work stream {1}; activity 1 selected |
| When | Edit Activities dialog sets TargetResources [2], TargetWorkStreams [2], operator OR (fields ticked) |
| Then | activity 1 TargetResources {2}, TargetWorkStreams {2}, operator OR (lists replaced, not added to); activity 2 unchanged {1}; unknown activity id 99 ignored (src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivitiesManagerViewModel.cs:309-345) |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/PlanGraphTests.cs:421:UpdateActivities_Given_EveryKindOfEdit_Then_TheActivityTakesEachAndTheOthersAreLeftAlone |
| Channel | UI |

## AC-12.02 Unticked fields not applied

| Field | Value |
|---|---|
| Kind | edge |
| Given | activity 1 targets {1} / {1} |
| When | bulk edit carries TargetResources [2], TargetWorkStreams [2], OR but no field marked edited |
| Then | activity keeps {1} / {1}, operator not OR |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/PlanGraphTests.cs:497:UpdateActivities_Given_ValuesThatAreNotMarkedAsEdited_Then_NoneIsApplied |
| Channel | UI |

## AC-12.03 Bulk edit marks updated and compiles

| Field | Value |
|---|---|
| Kind | alternative |
| Given | loaded scenario, AutoCompile on |
| When | UpdateManagedActivities applies an edit |
| Then | scenario marked updated, compilation requested; with AutoCompile off trackers not revised |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:121:UpdateManagedActivities_Given_AutomaticCompilation_Then_ACompilationIsRequested; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:135:UpdateManagedActivities_Given_NoAutomaticCompilation_Then_TheTrackersAreNotRevised; test/Zametek.ViewModel.ProjectPlan.Tests/Core/PlanGraphTests.cs:484:UpdateActivities_Given_ANameEditOnly_Then_TheEditIsCommittedAndThePlanOfTheOwnerIsMarkedAsUpdated |
| Channel | UI |

## AC-12.04 Grid row commit writes targets

| Field | Value |
|---|---|
| Kind | alternative |
| Given | activity row in grid; targets ticked in selectors |
| When | Planner moves to another row / Enter / Ctrl+Enter (IEditableObject.EndEdit) |
| Then | if dirty: selector ids written to TargetResources / TargetWorkStreams, inputs-changed noted, scenario marked updated, IsCompiled false; cell-only moves (Tab, Left/Right) do not commit the row (src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:1451-1475) |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | no test |
| Channel | UI |

## AC-12.05 Removed resource dropped from selector

| Field | Value |
|---|---|
| Kind | edge |
| Given | activity 1 targets resource 2 |
| When | resource settings without resource 2 reach the core |
| Then | selector entry removed, activity 1 TargetResources empty; no warning in desktop (src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ResourceSelectorViewModel.cs:132-159; ManagedActivityViewModel.cs:485-498) |
| Rules | [[State#BR-149 Removed Resource Or Work Stream Dropped From Targets\|BR-149]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:240:ResourceSettings_Given_SettingsWithoutAResource_Then_EveryActivityDropsItAsATarget |
| Channel | UI |

## AC-12.06 Unknown target id warns in zpp and server

| Field | Value |
|---|---|
| Kind | error |
| Given | zpp file, activity 0 TargetResources [99] (no such resource) |
| When | zpp -i runs / server compile / job runner |
| Then | job Succeeded, exit code 0, warning notFound at /Files/0/Scenario/DependentActivities/0/Activity/TargetResources/0 ("is not the Id of a resource of the scenario"); same for unknown TargetWorkStreams and InterActivityPhases (src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:273-276,299-300,316-324) |
| Rules | [[State#BR-149 Removed Resource Or Work Stream Dropped From Targets\|BR-149]], [[Constraints#BR-147 Phases Only For Indirect Resources\|BR-147]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:684:Main_Given_ATargetResourceThatNoResourceHas_Then_AWarningOnStandardErrorAndExitCode0; test/Zametek.Engine.ProjectPlan.Tests/JobRunnerTests.cs:360:RunAsync_Given_ATargetResourceThatNoResourceHas_Then_AWarningAtItsPlace; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsTests.cs:195:Compile_Given_ATargetResourceThatNoResourceHas_Then_TheAnswerWarnsAtItsPlace; test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/PlanCheckTests.cs:223:FindScenarioWarnings_Given_IdsThatMatchNothing_Then_AWarningAtEach |
| Channel | CLI |

## AC-12.07 Unknown operator value refused

| Field | Value |
|---|---|
| Kind | error |
| Given | zpp file with TargetResourceOperator = 9 |
| When | plan is checked |
| Then | problem notAllowed at /DependentActivities/0/Activity/TargetResourceOperator |
| Rules | [[Calculations#BR-142 Target Resource Operator Semantics\|BR-142]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/PlanCheckTests.cs:144:FindScenarioProblems_Given_ATargetResourceOperatorThatDoesNotExist_Then_NotAllowed |
| Channel | CLI |

## AC-12.08 Operator OR / AND / ACTIVE_AND

| Field | Value |
|---|---|
| Kind | alternative |
| Given | activity with targets {1,2}, finite resources |
| When | compile runs with operator OR / AND / ACTIVE_AND ("AND (Enabled)") |
| Then | OR: starts on first free target; AND: waits until all targets free and occupies all; ACTIVE_AND: AND over active targets only (Zametek.Maths.Graphs PriorityListResourceScheduler.cs:359-363,438-462) |
| Rules | [[Calculations#BR-142 Target Resource Operator Semantics\|BR-142]], [[Constraints#BR-139 Explicit Target Resource Opt-In\|BR-139]] |
| Evidence | no test |
| Channel | all |

## AC-12.09 Target resource not available

| Field | Value |
|---|---|
| Kind | error |
| Given | finite resources; AND activity names an inactive or missing resource, or OR/ACTIVE_AND activity names no active resource |
| When | compile runs |
| Then | compile error P0060, no schedule (VertexGraphBuilder.cs:1503-1517) |
| Rules | [[Constraints#BR-141 Target Resources Must Be Available\|BR-141]] |
| Evidence | no test |
| Channel | all |

## AC-12.10 Target work streams set phase span

| Field | Value |
|---|---|
| Kind | edge |
| Given | indirect resource with phases P; activities target work streams in P |
| When | compile runs |
| Then | resource allocated from min ES to max EF of activities in P; work streams do not decide who or when; unused phases allocate nothing (ResourceScheduleBuilder.cs:148-178) |
| Rules | [[Calculations#BR-144 Inter-Activity Allocation Span\|BR-144]], [[Constraints#BR-147 Phases Only For Indirect Resources\|BR-147]] |
| Evidence | no test |
| Channel | all |
