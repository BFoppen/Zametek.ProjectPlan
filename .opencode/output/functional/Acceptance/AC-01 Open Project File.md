# AC-01 Open Project File

Acceptance criteria of [[UC01 Open Project File|UC01]]. Overview: [[ACCEPTANCE]].

## AC-01.01 Open a valid project file

| Field | Value |
|---|---|
| Kind | main |
| Given | no unsaved changes; `sample_v0_6_1.zpp` with a holiday rule `FREQ=YEARLY;BYMONTH=12;BYMONTHDAY=26` |
| When | the Planner opens the file (`OpenProjectFileAsync(path)`) |
| Then | no error dialog; the scenario activities are loaded (RawActivities not empty); title bound to file name, file recorded in Recent list (`MainViewModel.cs:724-726`) |
| Rules | [[Validations#BR-027 Holiday Rule Frequency At Least Daily\|BR-027]], [[Validations#BR-028 Holiday Rule Readable By Calendar\|BR-028]], [[Validations#BR-029 Holiday Rule Readable By Desktop Reader\|BR-029]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelCommandTests.cs:124:OpenProjectFileAsync_Given_AHolidayRule_Then_TheDesktopRefusesOneThatRepeatsMoreOftenThanEachDayOrThatItCannotRead |
| Channel | UI |

## AC-01.02 Holiday rule not allowed

| Field | Value |
|---|---|
| Kind | error |
| Given | a `.zpp` whose holiday rule is `FREQ=MINUTELY` (more often than daily) or `FREQ=YEARLY;UNTIL=2027-12-31` (unreadable by desktop reader) |
| When | the Planner opens the file |
| Then | one error dialog with the `HolidayRuleCheck.FindProblem` message; nothing loaded (RawActivities empty); project reset (`MainViewModel.cs:716,740-746,1336-1344`) |
| Rules | [[Validations#BR-027 Holiday Rule Frequency At Least Daily\|BR-027]], [[Validations#BR-028 Holiday Rule Readable By Calendar\|BR-028]], [[Validations#BR-029 Holiday Rule Readable By Desktop Reader\|BR-029]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelCommandTests.cs:124:OpenProjectFileAsync_Given_AHolidayRule_Then_TheDesktopRefusesOneThatRepeatsMoreOftenThanEachDayOrThatItCannotRead |
| Channel | UI |

## AC-01.03 Unknown file version

| Field | Value |
|---|---|
| Kind | error |
| Given | a `.zpp` with `"Version": "v9.9.9"` |
| When | the file is read |
| Then | `InvalidDataException` "Unable to open file: unknown version 'v9.9.9'" (`Messages.resx:504`); the desktop shows it in an error dialog and resets the project (`MainViewModel.cs:1336-1344`) |
| Rules | [[Validations#BR-088 Known Project File Version\|BR-088]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Files/SerializationRoundTripTests.cs:230:OpenProject_Given_UnknownVersion_Then_TheVersionIsNamed |
| Channel | UI |

## AC-01.04 Pre-v0.3.0 times read in local zone

| Field | Value |
|---|---|
| Kind | edge |
| Given | a v0.2.1 file with `ProjectStart` `2015-01-05T08:00:00` (no offset), clock zone +05:30 |
| When | the file is read |
| Then | project start is 2015-01-05 08:00 with offset +05:30 |
| Rules | [[Derivations#BR-089 Pre-1.3 Times Read In Local Zone\|BR-089]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Files/SerializationRoundTripTests.cs:241:OpenProject_Given_AFileOlderThanV0_3_0_Then_ItsTimesAreReadInTheClocksTimeZone |
| Channel | UI |

## AC-01.05 Unsaved changes, discard declined

| Field | Value |
|---|---|
| Kind | alternative |
| Given | `ProjectHasChanges` true |
| When | the Planner chooses Open and answers No to "The project has unsaved changes that will be lost. Do you wish to continue without saving?" (`Messages.resx:282`) |
| Then | no file dialog, current project kept (`MainViewModel.cs:1320-1330`); file commands can run again |
| Rules | - |
| Evidence | no test |
| Channel | UI |

## AC-01.06 Open dialog cancelled

| Field | Value |
|---|---|
| Kind | edge |
| Given | open-file dialog shown |
| When | the Planner cancels (filename null) |
| Then | nothing loaded, no error (`MainViewModel.cs:701` skips blank filename) |
| Rules | - |
| Evidence | no test |
| Channel | UI |

## AC-01.07 Recent entry that cannot be opened

| Field | Value |
|---|---|
| Kind | error |
| Given | Recent list holds a path that no longer exists |
| When | the Planner picks it from the Recent list |
| Then | error dialog; the path is removed from the Recent list; project reset (`MainViewModel.cs:1451-1467`). Helper removes the matching path (also via relative / case-insensitive spelling) |
| Rules | [[Limits#BR-110 Settings Defaults And Limits\|BR-110]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Files/RecentProjectFileHelperTests.cs:132:Remove_Given_MatchingEntry_Then_Removed (helper only; no test of OpenRecentProjectFileAsync) |
| Channel | UI |

## AC-01.08 Recent list order and limit

| Field | Value |
|---|---|
| Kind | edge |
| Given | Recent list [beta, gamma, delta], maximum 3 |
| When | alpha is opened or saved |
| Then | list is [alpha, beta, gamma] (newest first, oldest dropped); a duplicate spelling is not added twice; maximum 0 gives an empty list |
| Rules | [[Limits#BR-110 Settings Defaults And Limits\|BR-110]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Files/RecentProjectFileHelperTests.cs:100:Record_Given_MoreThanMaximum_Then_OldestDropped; test/Zametek.ViewModel.ProjectPlan.Tests/Files/RecentProjectFileHelperTests.cs:67:Record_Given_RelativeDuplicateSpelling_Then_Deduplicated; test/Zametek.ViewModel.ProjectPlan.Tests/Files/RecentProjectFileHelperTests.cs:110:Record_Given_ZeroMaximum_Then_Empty |
| Channel | UI |

## AC-01.09 One file command at a time

| Field | Value |
|---|---|
| Kind | edge |
| Given | Open waits for its dialog |
| When | any other file command (Open Recent, Save, Save As, Import, Export, Close) is tried |
| Then | none can start; after the dialog closes all can run again |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelCommandTests.cs:44:FileCommands_Given_OneThatWaitsForItsDialog_Then_NoneOfThemCanStart |
| Channel | UI |
