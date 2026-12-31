# AC-11 Maintain Work Streams

Acceptance criteria of [[UC11 Maintain Work Streams|UC11]]. Overview: [[ACCEPTANCE]].

## AC-11.01 Add work stream

| Field | Value |
|---|---|
| Kind | main |
| Given | project open, work streams with ids 1..n |
| When | Planner chooses Add |
| Then | new work stream id = max id + 1 (1 when empty), random colour, display order recomputed; settings pushed to core, activities and resources reconciled, scenario marked updated, compile requested (src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:105-168; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1049-1070) |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | no test |
| Channel | UI |

## AC-11.02 Duplicate one work stream

| Field | Value |
|---|---|
| Kind | alternative |
| Given | exactly one work stream selected |
| When | Planner chooses Duplicate |
| Then | copy with next id and DisplayOrder recomputed added; settings pushed (WorkStreamSettingsManagerViewModel.cs:260-300) |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | no test |
| Channel | UI |

## AC-11.03 Edit dialog with phase and hidden switch

| Field | Value |
|---|---|
| Kind | alternative |
| Given | work stream AA selected; Edit dialog ticks IsHiddenFromCharts true and IsPhase true |
| When | Planner confirms the dialog |
| Then | core work stream AA IsHiddenFromCharts true and IsPhase true; charts rebuilt; HasStaleOutputs true (phase is a compile input) (WorkStreamSettingsManagerViewModel.cs:206-258) |
| Rules | [[State#BR-150 Hidden From Charts Does Not Recompile\|BR-150]], [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Charts/HiddenFromChartsChartTests.cs:243:Charts_Given_TheSwitchOfAWorkStreamAndAnotherFieldInTheEditDialog_Then_EachChartBuildsAgainWithNoCompile; test/Zametek.ViewModel.ProjectPlan.Tests/Miscellaneous/ChartVisibilityEditTests.cs:58:IsOnly_Given_TheSwitchAndAnotherMarkOfAWorkStream_Then_False |
| Channel | UI |

## AC-11.04 Only hidden-from-charts changed

| Field | Value |
|---|---|
| Kind | edge |
| Given | loaded plan with work streams AA (shown) and BB (hidden) |
| When | only the switch of work stream 1 changes to hidden |
| Then | both hidden, names unchanged, scenario marked updated, HasStaleOutputs false, chart-visibility revision +1, no compile |
| Rules | [[State#BR-150 Hidden From Charts Does Not Recompile\|BR-150]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelHiddenFromChartsTests.cs:171:SetWorkStreamChartVisibility_Given_ASwitchThatChanges_Then_OnlyThatSwitchChangesAndNothingIsStale; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelHiddenFromChartsTests.cs:234:IsHiddenFromCharts_Given_AResourceAndAWorkStreamThatTheUserSwitches_Then_TheCoreHasThemAndTheGridsStay |
| Channel | UI |

## AC-11.05 Remove work stream used by activities

| Field | Value |
|---|---|
| Kind | alternative |
| Given | every activity targets work stream 2; work streams 1 and 2 |
| When | work stream 2 is removed (settings with only 1 reach the core) |
| Then | every activity TargetWorkStreams empty; no confirmation, no warning; removal of a hidden work stream moves the chart-visibility revision +1 (WorkStreamSettingsManagerViewModel.cs:170-204; CoreViewModel.cs:1060) |
| Rules | [[State#BR-149 Removed Resource Or Work Stream Dropped From Targets\|BR-149]], [[State#BR-150 Hidden From Charts Does Not Recompile\|BR-150]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:257:WorkStreamSettings_Given_SettingsWithoutAWorkStream_Then_EveryActivityDropsItAsATarget; test/Zametek.ViewModel.ProjectPlan.Tests/Core/PlanGraphTests.cs:601:SetWorkStreamSettings_Given_SettingsWithoutAWorkStream_Then_EveryActivityDropsItAsATarget; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelHiddenFromChartsTests.cs:219:WorkStreamSettings_Given_TheRemovalOfAHiddenWorkStream_Then_TheChartsBuildAgain |
| Channel | UI |

## AC-11.06 Renumber work streams

| Field | Value |
|---|---|
| Kind | alternative |
| Given | work streams 1 ("Build") and 2; activity 2 targets 1, activities 1 and 3 target 2 |
| When | renumber maps id 1 -> 4 |
| Then | work stream ids {2,4}, 4 named "Build"; activity 2 targets {4}; activity and resource ids unchanged; scenario keeps id and title, marked updated; busy on then off; auto-compile (WorkStreamSettingsManagerViewModel.cs:322-342) |
| Rules | [[Constraints#BR-148 Unique Resource And Work Stream Ids\|BR-148]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelIdTests.cs:136:UpdateManagedWorkStreamIds_Given_AMapping_Then_TheWorkStreamAndTheTargetsOfTheActivitiesFollow; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelIdTests.cs:152:UpdateManagedWorkStreamIds_Given_AMapping_Then_OnlyTheWorkStreamsAreRenumbered; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelIdTests.cs:164:UpdateManagedWorkStreamIds_Given_AMapping_Then_TheScenarioKeepsItsIdAndItsTitleAndIsMarkedUpdated; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelIdTests.cs:177:UpdateManagedWorkStreamIds_Given_AMapping_Then_TheBusySignalChangesOnceOnAndOnceOff |
| Channel | UI |

## AC-11.07 Phases survive work stream reload

| Field | Value |
|---|---|
| Kind | edge |
| Given | indirect resource QA with InterActivityPhases [phase work stream] |
| When | work stream and resource settings are reset and reloaded (also when the UI drains only at the end), or the resource settings are republished by an edit |
| Then | resource keeps its phase id in InterActivityPhases and in its work stream selector |
| Rules | [[Constraints#BR-147 Phases Only For Indirect Resources\|BR-147]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ResourceSettingsManagement/WorkStreamSettingsDeliveryTests.cs:41:ResourcePhases_SurviveALoadDrainedAfterEveryWrite; test/Zametek.ViewModel.ProjectPlan.Tests/ResourceSettingsManagement/WorkStreamSettingsDeliveryTests.cs:54:ResourcePhases_SurviveALoadDrainedOnlyAtTheEnd; test/Zametek.ViewModel.ProjectPlan.Tests/ResourceSettingsManagement/WorkStreamSettingsDeliveryTests.cs:75:LoadedPhases_SurviveAnEditThatRepublishesTheResourceSettings |
| Channel | UI |

## AC-11.08 Over 100 work streams

| Field | Value |
|---|---|
| Kind | error |
| Given | 101 work streams (adding has no limit) |
| When | plan is checked / compiled |
| Then | "The number of work streams is 101, which exceeds the maximum supported count of 100"; compile fails P0080, no schedule; exactly 100 compiles (src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:333-357) |
| Rules | [[Limits#BR-096 Compiler Count Limits\|BR-096]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/PlanCheckTests.cs:525:FindLimitViolations_Given_AnImportWithMoreThanTheCompilerTakes_Then_TheCountsInTheWordsOfTheCompiler; test/Zametek.Engine.ProjectPlan.Tests/JobRunnerTests.cs:239:RunAsync_Given_AnImportAtTheLimitsOfTheCompiler_Then_ItCompiles |
| Channel | all |

## AC-11.09 Duplicate work stream id in file

| Field | Value |
|---|---|
| Kind | error |
| Given | work streams ids 4, 4 |
| When | plan is checked |
| Then | problem duplicateId at /WorkStreamSettings/WorkStreams/1/Id |
| Rules | [[Constraints#BR-148 Unique Resource And Work Stream Ids\|BR-148]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/PlanCheckTests.cs:190:FindScenarioProblems_Given_TwoWorkStreamsWithOneId_Then_TheSecondIsADuplicate |
| Channel | CLI |
