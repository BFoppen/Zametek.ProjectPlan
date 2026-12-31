# AC-07 Maintain Activities

Acceptance criteria of [[UC07 Maintain Activities|UC07]]. Overview: [[ACCEPTANCE]].

## AC-07.01 Add activity marks scenario updated

| Field | Value |
|---|---|
| Kind | main |
| Given | loaded scenario with 3 activities, not updated; auto-compile on or off |
| When | Planner runs Add (also Insert, Duplicate, Add Milestone with activity 2 selected) |
| Then | 4 activities; scenario marked updated; node and window title start with "*"; outputs stale only when auto-compile is off |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivitiesManagerEditTests.cs:36:Command_Given_ALoadedScenario_Then_TheNewActivityMarksTheScenarioAsUpdated; test/Zametek.View.ProjectPlan.Tests/ActivityManagement/AddActivityTests.cs:52:AddManagedActivityCommand_Then_TheScenarioAndTheWindowShowTheEdit; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:37:AddManagedActivity_Given_ALoadedScenario_Then_TheScenarioIsMarkedAsUpdatedAndItsOutputsAsStale |
| Channel | UI |

## AC-07.02 Insert or duplicate selected row

| Field | Value |
|---|---|
| Kind | alternative |
| Given | exactly one row selected (Insert/Duplicate disabled otherwise, `ActivitiesManagerViewModel.cs:41`, `:44`); the activity has a resource booking and progress trackers; auto-compile on or off |
| When | Planner runs Insert, or Duplicate |
| Then | Insert: new activity at display order of the selected row - 1, ids swapped via `UpdateManagedActivityIds([(newId, selectedId)])` (`ActivitiesManagerViewModel.cs:181-184`); the resource day still books one activity with the original name. Duplicate: copy with next free id and an empty tracker list (`ActivitiesManagerViewModel.cs:224-228`; tracker clearing has no test) |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.View.ProjectPlan.Tests/TrackingManagement/TrackerRevisionTests.cs:259:InsertManagedActivityCommand_Given_ABooking_Then_TheBookingStaysWithItsActivity |
| Channel | UI |

## AC-07.03 Bulk edit applies only ticked fields

| Field | Value |
|---|---|
| Kind | alternative |
| Given | activities 1 and 2 selected; Edit dialog ("Select the properties to edit") with only HasNoCost and Hidden-from-charts ticked |
| When | Planner confirms the dialog |
| Then | only ticked fields change on every selected activity; name and notes never (`ActivityEditViewModel.cs:256`, `:259` IsNameEdited/IsNotesEdited = false); unticked values not applied |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/PlanGraphTests.cs:497:UpdateActivities_Given_ValuesThatAreNotMarkedAsEdited_Then_NoneIsApplied; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelHiddenFromChartsTests.cs:117:UpdateManagedActivities_Given_TheSwitchAndAnotherEdit_Then_BothAreSetAndTheOutputsAreStale |
| Channel | UI |

## AC-07.04 Row commit compiles unless only chart visibility changed

| Field | Value |
|---|---|
| Kind | edge |
| Given | loaded scenario; auto-compile on or off |
| When | a committed edit changes only IsHiddenFromCharts (grid cell or bulk edit); or another field (rename activity 2 to "Renamed") |
| Then | visibility only: flag set, scenario updated, outputs not stale, activities stay compiled, ChartVisibilityRevision +1. Other field: auto-compile on -> compile requested and TrackersRevision changes; off -> TrackersRevision unchanged until Compile, which revises trackers first |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelHiddenFromChartsTests.cs:65:IsHiddenFromCharts_Given_AnActivityThatTheUserSwitches_Then_TheScenarioIsChangedAndNothingIsStaleOrCompiled; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelHiddenFromChartsTests.cs:98:UpdateManagedActivities_Given_OnlyTheSwitch_Then_ItIsSetAndNothingIsStaleOrCompiled; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:121:UpdateManagedActivities_Given_AutomaticCompilation_Then_ACompilationIsRequested; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:135:UpdateManagedActivities_Given_NoAutomaticCompilation_Then_TheTrackersAreNotRevised; test/Zametek.View.ProjectPlan.Tests/TrackingManagement/TrackerRevisionTests.cs:139:CompileCommand_Given_NoAutomaticCompilation_Then_TheTrackersAreRevisedBeforeTheCompilation |
| Channel | UI |

## AC-07.05 Remove activities

| Field | Value |
|---|---|
| Kind | main |
| Given | plan with activities 1, 2, 3; activity 2 selected (no confirmation dialog) |
| When | Planner runs Delete (RemoveManagedActivitiesCommand) |
| Then | activities 1 and 3 remain; scenario updated; bookings of the removed activity go from the resource trackers; display order reset; id 2 is free again; 2 is taken out of the dependencies and planning dependencies of other activities (compiler `RemoveActivity`, `PlanGraph.cs:188`; this part has no test) |
| Rules | [[Derivations#BR-062 Removed Activity Leaves Dependencies\|BR-062]], [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:92:RemoveManagedActivities_Given_SomeIds_Then_TheBusySignalIsOnWhileTheyAreRemovedAndOffAfter; test/Zametek.ViewModel.ProjectPlan.Tests/Core/PlanGraphTests.cs:128:RemoveActivities_Given_SomeIds_Then_OnlyThoseActivitiesLeaveTheListAndTheGraph; test/Zametek.View.ProjectPlan.Tests/TrackingManagement/TrackerRevisionTests.cs:81:RemoveManagedActivitiesCommand_Given_ABooking_Then_TheBookingAndItsRowGo; test/Zametek.View.ProjectPlan.Tests/TrackingManagement/TrackerRevisionTests.cs:94:RemoveManagedActivitiesCommand_Given_NoCompilation_Then_TheBookingGoes |
| Channel | UI |

## AC-07.06 Renumber activities

| Field | Value |
|---|---|
| Kind | alternative |
| Given | activities in grid order; resources with bookings |
| When | Planner runs Renumber |
| Then | ids become 1..n in grid order; links to a renumbered activity follow (mapping 2->5: activity 3 depends on 5); resource ids unchanged; bookings count unchanged; scenario updated |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelIdTests.cs:26:UpdateManagedActivityIds_Given_AMapping_Then_TheActivityAndTheLinksToItFollow; test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelIdTests.cs:52:UpdateManagedActivityIds_Given_AMapping_Then_TheScenarioKeepsItsIdAndItsTitleAndIsMarkedUpdated; test/Zametek.View.ProjectPlan.Tests/TrackingManagement/TrackerRevisionTests.cs:276:RenumberCommands_Given_Bookings_Then_TheBookingsStay |
| Channel | UI |

## AC-07.07 Add milestone after selection

| Field | Value |
|---|---|
| Kind | alternative |
| Given | plan 1 <- 2 <- 3 compiles without errors; activity 2 selected |
| When | Planner runs Add Milestone |
| Then | new activity 4 depends on {2}; activity 3 now depends on {2, 4}; activity 2 keeps {1}; scenario updated |
| Rules | [[Derivations#BR-085 Milestone Is Zero Duration\|BR-085]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:162:AddMilestone_Given_AnActivity_Then_AMilestoneThatDependsOnItComesBeforeItsSuccessors |
| Channel | UI |

## AC-07.08 Add milestone refused with compilation errors

| Field | Value |
|---|---|
| Kind | error |
| Given | activities 1 and 2 depend on each other (cycle), HasCompilationErrors = true |
| When | Add Milestone is requested for activity 1 |
| Then | command disabled (`ActivitiesManagerViewModel.cs:74-79`); core adds nothing, still 2 activities |
| Rules | [[Derivations#BR-085 Milestone Is Zero Duration\|BR-085]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:180:AddMilestone_Given_APlanThatDoesNotCompile_Then_AddsNothing |
| Channel | UI |

## AC-07.09 Drag row to reorder

| Field | Value |
|---|---|
| Kind | alternative |
| Given | grid order 1, 2, 3 |
| When | Planner drags row 1 below row 3 (Move); order applied at compile / save / renumber |
| Then | DisplayOrder gives order 2, 3, 1; drop commits the target row (BeginEdit/EndEdit, `ManagedItemDataGridDropHandler.cs:58`) |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelEditTests.cs:222:UpdateActivityDisplayOrders_Given_ActivitiesMovedInTheView_Then_EachTakesItsPlace; test/Zametek.ViewModel.ProjectPlan.Tests/Core/PlanGraphTests.cs:650:SetDisplayOrders_Given_ActivitiesMovedInTheView_Then_EachTakesItsPlace |
| Channel | UI |

## AC-07.10 Copy or link drag refused

| Field | Value |
|---|---|
| Kind | error |
| Given | Planner drags a row holding Ctrl (Copy) or Alt (Link) |
| When | drop over the grid |
| Then | no-drop cursor, nothing changes (`ManagedItemDataGridDropHandler.cs:26-29` requires DragDropEffects.Move) |
| Rules | - |
| Evidence | no test |
| Channel | UI |
