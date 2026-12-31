# AC-10 Maintain Resources

Acceptance criteria of [[UC10 Maintain Resources|UC10]]. Overview: [[ACCEPTANCE]].

## AC-10.01 Add resource with defaults

| Field | Value |
|---|---|
| Kind | main |
| Given | scenario open, resources not disabled, ids 1..n exist, DefaultUnitCost / DefaultUnitBilling set (new scenario 1.0 / 1.0) |
| When | Planner chooses Add |
| Then | new resource id = max id + 1 (1 when empty), UnitCost = DefaultUnitCost, UnitBilling = DefaultUnitBilling, FixedCost = FixedBilling = 0, not explicit target, not inactive, random colour, no trackers; settings pushed to core, scenario marked updated, compile requested (src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:146-215; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1016-1046) |
| Rules | [[Derivations#BR-137 New Resource Defaults\|BR-137]], [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | no test |
| Channel | UI |

## AC-10.02 Duplicate one resource

| Field | Value |
|---|---|
| Kind | alternative |
| Given | exactly one resource selected, resources not disabled |
| When | Planner chooses Duplicate |
| Then | copy with next id and empty trackers is added; all other fields copied; settings pushed, compile requested (ResourceSettingsManagerViewModel.cs:252-296) |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | no test |
| Channel | UI |

## AC-10.03 Edit dialog applies only ticked fields

| Field | Value |
|---|---|
| Kind | alternative |
| Given | resource 1 selected; Edit dialog with hidden-from-charts and UnitCost 5.0 ticked |
| When | Planner confirms the dialog |
| Then | core resource 1 has IsHiddenFromCharts true and UnitCost 5.0; other fields unchanged; outputs stale (compile input changed) (ResourceSettingsManagerViewModel.cs:298-350,393-467) |
| Rules | [[State#BR-150 Hidden From Charts Does Not Recompile\|BR-150]], [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/HiddenFromChartsChartTests.cs:205:Charts_Given_TheSwitchOfAResourceAndAnotherFieldInTheEditDialog_Then_EachChartBuildsAgainWithNoCompile; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelHiddenFromChartsTests.cs:187:ResourceSettings_Given_TheSwitchAndAnotherField_Then_TheChartsBuildAgainAndTheOutputsAreStale; test/Zametek.ViewModel.ProjectPlan.Tests/Miscellaneous/ChartVisibilityEditTests.cs:51:IsOnly_Given_TheSwitchAndAnotherMarkOfAResource_Then_False |
| Channel | UI |

## AC-10.04 Only chart visibility changed

| Field | Value |
|---|---|
| Kind | edge |
| Given | loaded plan, resources 1 (hidden) and 2 (shown) |
| When | only the hidden-from-charts switch changes (resource 2 -> hidden) |
| Then | only that flag changes, scenario marked updated, HasStaleOutputs false, chart-visibility revision +1, no compile; same switches again -> nothing changes, scenario not marked (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:714-771) |
| Rules | [[State#BR-150 Hidden From Charts Does Not Recompile\|BR-150]], [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelHiddenFromChartsTests.cs:136:SetResourceChartVisibility_Given_ASwitchThatChanges_Then_OnlyThatSwitchChangesAndNothingIsStale; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelHiddenFromChartsTests.cs:158:SetResourceChartVisibility_Given_TheSwitchesThatTheResourcesHave_Then_NothingChanges; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelHiddenFromChartsTests.cs:234:IsHiddenFromCharts_Given_AResourceAndAWorkStreamThatTheUserSwitches_Then_TheCoreHasThemAndTheGridsStay |
| Channel | UI |

## AC-10.05 Remove resource drops it from targets

| Field | Value |
|---|---|
| Kind | alternative |
| Given | activity 1 targets resource 2, activity 2 targets resource 1 |
| When | resource 2 is removed (settings without it reach the core) |
| Then | activity 1 TargetResources empty, activity 2 keeps {1}; no confirmation, no warning; compile requested (ResourceSettingsManagerViewModel.cs:217-250; CoreViewModel.cs:1036) |
| Rules | [[State#BR-149 Removed Resource Or Work Stream Dropped From Targets\|BR-149]], [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:240:ResourceSettings_Given_SettingsWithoutAResource_Then_EveryActivityDropsItAsATarget; test/Zametek.ViewModel.ProjectPlan.Tests/Core/PlanGraphTests.cs:580:SetResourceSettings_Given_SettingsWithoutAResource_Then_EveryActivityDropsItAsATarget |
| Channel | UI |

## AC-10.06 Renumber resources

| Field | Value |
|---|---|
| Kind | alternative |
| Given | resources 1 and 2; activity 2 targets 1, activities 1 and 3 target 2 |
| When | renumber maps id 1 -> 4 |
| Then | resource ids {2,4}, resource 4 keeps name "Resource 1"; activity 2 targets {4}; activity/work stream ids unchanged; scenario keeps id and title, marked updated; busy on then off; trackers revised, bookings kept (ResourceSettingsManagerViewModel.cs:367-391) |
| Rules | [[Constraints#BR-148 Unique Resource And Work Stream Ids\|BR-148]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelIdTests.cs:80:UpdateManagedResourceIds_Given_AMapping_Then_TheResourceAndTheTargetsOfTheActivitiesFollow; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelIdTests.cs:96:UpdateManagedResourceIds_Given_AMapping_Then_OnlyTheResourcesAreRenumbered; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelIdTests.cs:108:UpdateManagedResourceIds_Given_AMapping_Then_TheScenarioKeepsItsIdAndItsTitleAndIsMarkedUpdated; test/Zametek.View.ProjectPlan.Tests/TrackingManagement/TrackerRevisionTests.cs:276:RenumberCommands_Given_Bookings_Then_TheBookingsStay |
| Channel | UI |

## AC-10.07 Negative rate rejected

| Field | Value |
|---|---|
| Kind | error |
| Given | resource grid or default cost fields |
| When | Planner enters a value < 0 for UnitCost / UnitBilling / FixedCost / FixedBilling / DefaultUnitCost / DefaultUnitBilling |
| Then | DataValidationException, message "Unit Cost must be equal to or greater than 0" (resp. "Unit Billing ...", "Fixed Cost ...", "Fixed Billing ..."); value not stored (src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:221-275; ResourceSettingsManagerViewModel.cs:602-638; src/Zametek.Resource.ProjectPlan/Messages.resx:219-223,324-327) |
| Rules | [[Validations#BR-136 Resource Rates Not Negative\|BR-136]] |
| Evidence | no test |
| Channel | UI |

## AC-10.08 Disable resources

| Field | Value |
|---|---|
| Kind | edge |
| Given | resources 3,1,2 with AreDisabled true |
| When | compile runs |
| Then | compiler gets no resources (unlimited); Add/Remove/Duplicate/Edit/Renumber disabled; enabled ids sent in id order 1,2,3 (ResourceSettingsManagerViewModel.cs:62-89; CoreViewModel.cs:444-455) |
| Rules | [[Derivations#BR-054 Resources Disabled Means Unlimited Resources\|BR-054]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelCompileInputTests.cs:97:RunCompile_Given_ResourcesThatAreDisabled_Then_TheCompilationGetsNone; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelCompileInputTests.cs:83:RunCompile_Given_Resources_Then_TheCompilationGetsThemInTheOrderOfTheirIds; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelCompileInputTests.cs:35:CaptureSimulationInput_Given_ResourcesThatAreDisabled_Then_ThereAreNone |
| Channel | UI |

## AC-10.09 Inactive resource not counted

| Field | Value |
|---|---|
| Kind | edge |
| Given | 1001 resources, resource 1 inactive |
| When | limits are checked |
| Then | no violation; all active -> "The number of resources is 1001, which exceeds the maximum supported count of 1000"; with AreDisabled -> none (src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:493-525) |
| Rules | [[State#BR-138 Inactive Resource Excluded From Scheduling\|BR-138]], [[Limits#BR-096 Compiler Count Limits\|BR-096]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/PlanCheckTests.cs:494:FindLimitViolations_Given_MoreResourcesThanTheCompilerTakesButOneInactive_Then_None |
| Channel | all |

## AC-10.10 All explicit targets with untargeted activity

| Field | Value |
|---|---|
| Kind | error |
| Given | finite resources, every active resource IsExplicitTarget, a non-dummy activity without target resources |
| When | compile runs |
| Then | compile error P0040, no schedule (Zametek.Maths.Graphs VertexGraphBuilder.cs:1485-1494) |
| Rules | [[Constraints#BR-139 Explicit Target Resource Opt-In\|BR-139]], [[Constraints#BR-140 All Explicit Targets Need Targeted Activities\|BR-140]] |
| Evidence | no test |
| Channel | all |

## AC-10.11 Duplicate resource id in file

| Field | Value |
|---|---|
| Kind | error |
| Given | scenario with resources ids 1, 2, 1 |
| When | plan is checked |
| Then | problem duplicateId at /ResourceSettings/Resources/2/Id |
| Rules | [[Constraints#BR-148 Unique Resource And Work Stream Ids\|BR-148]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/PlanCheckTests.cs:163:FindScenarioProblems_Given_TwoResourcesWithOneId_Then_TheSecondIsADuplicate |
| Channel | CLI |
