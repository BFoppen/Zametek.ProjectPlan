# AC-24 Record Resource Effort

Acceptance criteria of [[UC24 Record Resource Effort|UC24]]. Overview: [[ACCEPTANCE]].

## AC-24.01 Book an empty cell

| Field | Value |
|---|---|
| Kind | main |
| Given | resource 1 has a booking of 50 % for activity 2 on day 1; tracker index 0 |
| When | Planner types 30 in the day 0 cell of the activity 2 row |
| Then | cell shows 30; bookings of resource 1 = {(0, A2) 30, (1, A2) 50} |
| Rules | [[Limits#BR-153 Effort Percentage Range\|BR-153]], [[State#BR-169 Tracker Edit Triggers Recompile\|BR-169]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/EffortTrackingManagerViewModelTests.cs:233:PercentageWorked_Given_AnEditOfAnEmptyCell_Then_TheResourceBooksTheActivity; test/Zametek.ViewModel.ProjectPlan.Tests/ResourceSettingsManagement/ResourceActivitySelectorViewModelTests.cs:124:SetPercentageWorked_Given_AnActivityWithNoBooking_Then_TheDayBooksIt |
| Channel | UI |

## AC-24.02 Change a booking

| Field | Value |
|---|---|
| Kind | alternative |
| Given | day 0 of resource 1 books activity 2 at 50 % |
| When | Planner sets 75 |
| Then | booking of activity 2 becomes 75 |
| Rules | [[Constraints#BR-156 One Tracker Per Day\|BR-156]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ResourceSettingsManagement/ResourceActivitySelectorViewModelTests.cs:136:SetPercentageWorked_Given_ABooking_Then_ItsValueChanges |
| Channel | UI |

## AC-24.03 Clear a cell removes the booking

| Field | Value |
|---|---|
| Kind | alternative |
| Given | resource 1 books activity 2 at 50 % on day 1, its only booking |
| When | Planner clears the cell |
| Then | booking removed; the day has no bookings and is not saved; activity stays a target of the day |
| Rules | [[Derivations#BR-155 Empty Effort Cell Removes Booking\|BR-155]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/EffortTrackingManagerViewModelTests.cs:247:PercentageWorked_Given_AClearedCell_Then_TheBookingGoes; test/Zametek.ViewModel.ProjectPlan.Tests/ResourceSettingsManagement/ResourceActivitySelectorViewModelTests.cs:147:SetPercentageWorked_Given_NoValue_Then_TheBookingGoes |
| Channel | UI |

## AC-24.04 Booking for an activity not in the plan

| Field | Value |
|---|---|
| Kind | error |
| Given | day of resource 1; activity 7 is not in the plan (6 activities) |
| When | a cell writes 30 for activity 7 |
| Then | SetPercentageWorked returns false, edit cancelled (CancelEdit); bookings unchanged {A2 50} |
| Rules | [[Constraints#BR-157 Bookings Only For Plan Activities\|BR-157]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ResourceSettingsManagement/ResourceActivitySelectorViewModelTests.cs:160:SetPercentageWorked_Given_AnActivityThatTheDayDoesNotHave_Then_NothingChanges |
| Channel | UI |

## AC-24.05 Deleted activity drops its booking and row

| Field | Value |
|---|---|
| Kind | error |
| Given | resource has one booking for an activity |
| When | the activity is removed (with or without compile) |
| Then | timesheet row gone; resource trackers empty; last tracker index null |
| Rules | [[Constraints#BR-157 Bookings Only For Plan Activities\|BR-157]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/EffortTrackingManagerViewModelTests.cs:220:RemoveManagedActivities_Given_ABookingAndNoCompilation_Then_TheRowGoes; test/Zametek.ViewModel.ProjectPlan.Tests/ResourceSettingsManagement/ResourceTrackerSetViewModelTests.cs:158:RunCompile_Given_TheRemovalOfTheOnlyBookingOfADay_Then_TheSetLetsTheDayGo; test/Zametek.View.ProjectPlan.Tests/TrackingManagement/TrackerRevisionTests.cs:81:RemoveManagedActivitiesCommand_Given_ABooking_Then_TheBookingAndItsRowGo |
| Channel | UI |

## AC-24.06 Add an activity row

| Field | Value |
|---|---|
| Kind | alternative |
| Given | activity not yet in the resource's rows; new activity added to the plan |
| When | Planner opens the candidate list |
| Then | new activity is a candidate, label "<id> - <name>" (no name: "<id> - <id>"); picking it adds an empty row at the current window (ResourceTimesheetViewModel.cs:193-211) |
| Rules | [[Constraints#BR-157 Bookings Only For Plan Activities\|BR-157]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/EffortTrackingManagerViewModelTests.cs:208:AddManagedActivity_Given_NoCompilation_Then_ItIsACandidateOfTheTimesheet; test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/EffortTrackingManagerViewModelTests.cs:184:ReviseTrackers_Given_AnActivityWithAName_Then_ItsCandidateShowsTheNumberAndTheName; test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/EffortTrackingManagerViewModelTests.cs:172:AddManagedActivity_Given_NoName_Then_ItsCandidateShowsTheNumberTwice |
| Channel | UI |

## AC-24.07 Day total classification

| Field | Value |
|---|---|
| Kind | edge |
| Given | day bookings sum to null / 0, 50, 99 / 100 / 101, 150, 200 |
| When | day totals are recomputed |
| Then | None / Under (amber) / Full (green) / Over (red); colour only, no block |
| Rules | [[Calculations#BR-159 Timesheet Day Total Classification\|BR-159]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/TrackingHelperTests.cs:16:Classify_Given_Null_Then_None; test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/TrackingHelperTests.cs:25:Classify_Given_BelowFullDay_Then_Under; test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/TrackingHelperTests.cs:31:Classify_Given_ExactlyFullDay_Then_Full; test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/TrackingHelperTests.cs:40:Classify_Given_BeyondFullDay_Then_Over |
| Channel | UI |

## AC-24.08 Value above 200 is clamped

| Field | Value |
|---|---|
| Kind | edge |
| Given | timesheet cell in edit |
| When | Planner types 250 |
| Then | NumericUpDown clamps to 200 (Minimum 0, Maximum 200, DataGridTimesheetDayColumn.cs:79-80) |
| Rules | [[Limits#BR-153 Effort Percentage Range\|BR-153]] |
| Evidence | no test |
| Channel | UI |

## AC-24.09 Effort series values

| Field | Value |
|---|---|
| Kind | main |
| Given | R1 t1 (A1 50 %), t3 (A1 100 %, A2 30 %); R2 t3 (A2 80 %) |
| When | compile builds the tracking series |
| Then | Effort last value 2.6 (R1 1.8, R2 0.8); duplicate bookings in one day add up; bookings for unknown or no-effort activities skipped (0.6 in that case) |
| Rules | [[Calculations#BR-164 Effort Series Calculation\|BR-164]], [[Constraints#BR-156 One Tracker Per Day\|BR-156]], [[Constraints#BR-157 Bookings Only For Plan Activities\|BR-157]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:238:BuildTrackingSeriesSet_GivenAllocatedResources_ThenFinalCumulativeValuesMatchHandComputedValues; test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:261:BuildTrackingSeriesSet_GivenATrackerOutOfOrderWithADuplicateAndActivitiesThatTheSeriesDoesNotHave_Then_TheEffortOfEachActivityOnce |
| Channel | all |

## AC-24.10 No resources or resources disabled

| Field | Value |
|---|---|
| Kind | edge |
| Given | HasResources false |
| When | series are built |
| Then | Effort and EffortProjection empty; Plan and Progress still built (R1 plan 10, progress 7); effort panel disabled |
| Rules | [[Calculations#BR-164 Effort Series Calculation\|BR-164]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:770:BuildTrackingSeriesSet_GivenHasResourcesFalse_ThenEffortSeriesAreEmptyButPlanAndProgressAreStillBrokenDown |
| Channel | all |
