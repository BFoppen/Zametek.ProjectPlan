# AC-02 Save Project File

Acceptance criteria of [[UC02 Save Project File|UC02]]. Overview: [[ACCEPTANCE]].

## AC-02.01 Save to bound file

| Field | Value |
|---|---|
| Kind | main |
| Given | title bound to a file; scenario and project marked changed |
| When | the Planner chooses Save (Ctrl+S) |
| Then | no error; `.zpp` file exists; `IsProjectScenarioUpdated` and `IsProjectUpdated` false; title bound, file recorded in Recent list (`MainViewModel.cs:1497-1513,772-796`) |
| Rules | [[State#BR-102 Save Clears Changes Only If Unchanged\|BR-102]], [[Constraints#BR-101 Atomic File Write\|BR-101]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelSaveTests.cs:21:SaveProjectFileAsync_Given_NoChangeDuringTheWrite_Then_TheMarksOfAChangeGo |
| Channel | UI |

## AC-02.02 Change during the write keeps marks

| Field | Value |
|---|---|
| Kind | alternative |
| Given | scenario or project changes while the save writes (revision counters move) |
| When | the save finishes |
| Then | file written, no error; change mark stays true; the next save without a change clears the marks |
| Rules | [[State#BR-102 Save Clears Changes Only If Unchanged\|BR-102]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelSaveTests.cs:36:SaveProjectFileAsync_Given_AChangeToTheScenarioDuringTheWrite_Then_TheMarksOfAChangeStay; test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelSaveTests.cs:53:SaveProjectFileAsync_Given_AChangeToTheProjectDuringTheWrite_Then_TheMarksOfAChangeStay; test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelSaveTests.cs:87:SaveProjectFileAsync_Given_AChangeDuringTheWrite_Then_TheNextSaveClearsTheMarks |
| Channel | UI |

## AC-02.03 Compile publishing during the write

| Field | Value |
|---|---|
| Kind | edge |
| Given | an auto-compile publishes while the save writes |
| When | the save finishes |
| Then | compile result present; marks cleared (publication is no change) |
| Rules | [[State#BR-102 Save Clears Changes Only If Unchanged\|BR-102]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MainViewModelSaveTests.cs:66:SaveProjectFileAsync_Given_ACompilationThatPublishesDuringTheWrite_Then_TheMarksOfAChangeGo |
| Channel | UI |

## AC-02.04 Title not bound goes to Save As

| Field | Value |
|---|---|
| Kind | alternative |
| Given | title not bound to a file (e.g. opened recovery copy of `plan`) |
| When | the Planner chooses Save |
| Then | save-file dialog with name `plan` and the project folder; nothing written until a name is given; after the name the file is written, `ProjectHasChanges` false, recovery copy removed |
| Rules | [[State#BR-102 Save Clears Changes Only If Unchanged\|BR-102]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:422:SaveProjectFileAsync_Given_AnOpenedCopy_Then_TheSaveAsksWhereToWrite |
| Channel | UI |

## AC-02.05 Save removes recovery copy

| Field | Value |
|---|---|
| Kind | edge |
| Given | a recovery copy exists for the changed project |
| When | the save succeeds with no change during it |
| Then | no error; `ProjectHasChanges` false; the copy file is deleted |
| Rules | [[State#BR-102 Save Clears Changes Only If Unchanged\|BR-102]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:263:Save_Given_ACopy_Then_TheCopyGoes |
| Channel | UI |

## AC-02.06 Write fails

| Field | Value |
|---|---|
| Kind | error |
| Given | an existing `project.zpp` with bytes 9,9,9; the writer throws part way |
| When | the save writes |
| Then | the exception surfaces (desktop shows it in an error dialog, project kept, `MainViewModel.cs:1515-1522`); old file left as it was; no new file left behind when none existed |
| Rules | [[Constraints#BR-101 Atomic File Write\|BR-101]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Files/FileStreamHelperTests.cs:107:SaveAsync_Given_AWriterThatFails_Then_TheFileAlreadyThereIsLeftAsItWas; test/Zametek.ViewModel.ProjectPlan.Tests/Files/FileStreamHelperTests.cs:139:SaveAsync_Given_AWriterThatFails_Then_NoFileIsLeftBehind |
| Channel | UI |

## AC-02.07 Replace a longer file whole

| Field | Value |
|---|---|
| Kind | edge |
| Given | an existing file of 1000 bytes |
| When | a save writes 3 bytes |
| Then | the file holds exactly the 3 new bytes |
| Rules | [[Constraints#BR-101 Atomic File Write\|BR-101]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Files/FileStreamHelperTests.cs:85:SaveAsync_Given_ALongerFileAlreadyThere_Then_ReplacesItWhole |
| Channel | UI |

## AC-02.08 Write in place when no replace possible

| Field | Value |
|---|---|
| Kind | edge |
| Given | target held by a program that does not share delete (Windows) or folder where no file can be made (Linux) |
| When | the save writes |
| Then | new content in the file; in-place write reported (log warning only, Planner not told) |
| Rules | [[Constraints#BR-101 Atomic File Write\|BR-101]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Files/FileStreamHelperWriteTests.cs:249:Write_Given_AFileHeldByAProgramThatDoesNotShareDelete_Then_TheSaveWritesInPlaceAndSaysSo; test/Zametek.ViewModel.ProjectPlan.Tests/Files/FileStreamHelperWriteTests.cs:207:Write_Given_AFolderWhereNoFileCanBeMade_Then_TheSaveWritesInPlaceAndSaysSo |
| Channel | UI |

## AC-02.09 Save As dialog cancelled

| Field | Value |
|---|---|
| Kind | edge |
| Given | save-file dialog shown |
| When | the Planner cancels (blank filename) |
| Then | nothing written, no error (`MainViewModel.cs:1533-1536`) |
| Rules | - |
| Evidence | no test |
| Channel | UI |
