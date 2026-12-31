# AC-05 Recover Unsaved Work

Acceptance criteria of [[UC05 Recover Unsaved Work|UC05]]. Overview: [[ACCEPTANCE]].

## AC-05.01 Open left copy

| Field | Value |
|---|---|
| Kind | main |
| Given | earlier run left copy of `plan.zpp` (start 2023-03), its lock free; new run has no project |
| When | offer shown, Planner chooses Open |
| Then | no error; RequestedProjectStart = copy's start; ProjectHasChanges true; title "plan", directory = copy's folder, IsTitleBoundToFilename false; user file `plan.zpp` not written; own copy with reason Opened written; left copy file removed |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]], [[Validations#BR-088 Known Project File Version\|BR-088]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:357:OfferLeftCopiesAsync_Given_TheUserOpensTheCopy_Then_ItIsTheProjectWithChangesAndNoFileOfTheUserChanged |
| Channel | UI |

## AC-05.02 Offer dialog text

| Field | Value |
|---|---|
| Kind | main |
| Given | one left copy of `<file>` written at time T |
| When | OfferLeftCopiesAsync runs at start |
| Then | one dialog, title "Recovery Copy", choices Open / Not Now / Delete, message "The application ended before it saved the changes to <file>, and it kept a copy from <T:g>. Open the copy to go on with it: no file changes until you save. "Not Now" keeps the copy, and the application asks again at its next start." |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:340:OfferLeftCopiesAsync_Given_ACopy_Then_TheQuestionNamesTheFileAndTheThreeChoices |
| Channel | UI |

## AC-05.03 Not Now or dialog closed

| Field | Value |
|---|---|
| Kind | alternative |
| Given | one left copy |
| When | Planner chooses Not Now, or closes the dialog (answer -1) |
| Then | returns false, ProjectHasChanges false, copy still found by FindLeftCopies (offered next start) |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:451:OfferLeftCopiesAsync_Given_NotNowOrAClosedDialog_Then_TheCopyStaysForTheNextStart |
| Channel | UI |

## AC-05.04 Delete copy

| Field | Value |
|---|---|
| Kind | alternative |
| Given | one left copy |
| When | Planner chooses Delete |
| Then | returns false, ProjectHasChanges false, no left copies, copy file gone |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:465:OfferLeftCopiesAsync_Given_Delete_Then_TheCopyGoes |
| Channel | UI |

## AC-05.05 Copy cannot be read

| Field | Value |
|---|---|
| Kind | error |
| Given | left copy file content "This is not a project file." |
| When | Planner chooses Open |
| Then | returns false, one error dialog, ProjectHasChanges false, no own copy, left copy file still exists |
| Rules | [[Validations#BR-088 Known Project File Version\|BR-088]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:518:OfferLeftCopiesAsync_Given_ACopyThatCannotBeOpened_Then_AnErrorAndTheCopyStays |
| Channel | UI |

## AC-05.06 Several copies, newest first

| Field | Value |
|---|---|
| Kind | edge |
| Given | two left copies (older start March, newer start June, newer written 1 h later) |
| When | Planner opens the first offered |
| Then | one dialog only; June copy loaded and removed; March copy stays for next start |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:481:OfferLeftCopiesAsync_Given_TwoCopies_Then_TheNewestFirstAndNoQuestionAfterAnOpen; test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/RecoveryStoreTests.cs:133:FindLeftCopies_Given_CopiesOfRunsThatEnded_Then_EachWithWhatItIsOfTheNewestFirst |
| Channel | UI |

## AC-05.07 Not Now then next copy offered

| Field | Value |
|---|---|
| Kind | edge |
| Given | two left copies |
| When | Not Now for the newest, Delete for the older |
| Then | two dialogs; newest stays, older gone; returns false |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:499:OfferLeftCopiesAsync_Given_TwoCopiesAndNotNowForTheFirst_Then_TheQuestionAboutTheSecond |
| Channel | UI |

## AC-05.08 No copy or copy of a live run

| Field | Value |
|---|---|
| Kind | edge |
| Given | no left copy, or the copy belongs to a run whose lock is still held |
| When | start offer |
| Then | no dialog; returns false. Copy of live run is offered only after that run ends |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:330:OfferLeftCopiesAsync_Given_NoCopy_Then_NoQuestion; test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/RecoveryStoreTests.cs:145:FindLeftCopies_Given_TheCopyOfARunThatIsAlive_Then_ItIsNotOneOfThem |
| Channel | UI |

## AC-05.09 Copy with title and no file / no title

| Field | Value |
|---|---|
| Kind | edge |
| Given | copy of project titled "the wall v1.2" with no file, or with no title |
| When | Planner opens it |
| Then | message names "the wall v1.2" (or "a project with no name"); project title = that title (or empty), not bound to a file; ProjectHasChanges true |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:386:OfferLeftCopiesAsync_Given_ACopyOfAProjectWithATitleAndNoFile_Then_TheProjectHasTheTitle; test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:406:OfferLeftCopiesAsync_Given_ACopyOfAProjectWithNoTitle_Then_TheQuestionSaysSoAndTheProjectHasNone |
| Channel | UI |

## AC-05.10 Save after recovery asks where

| Field | Value |
|---|---|
| Kind | alternative |
| Given | copy of `plan.zpp` opened |
| When | Planner presses Save |
| Then | save dialog proposes "plan" in the copy's folder, nothing written until a name is given; after Save to `plan.zpp`: file exists, ProjectHasChanges false, own copy removed |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:422:SaveProjectFileAsync_Given_AnOpenedCopy_Then_TheSaveAsksWhereToWrite |
| Channel | UI |
