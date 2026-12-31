---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC01 Open Project File

## Description
The Planner loads an existing `.zpp` project file (File > Open, Ctrl+O, the Recent list, or a file given at app start), so its scenarios are shown and compiled.

## Actor
Planner

## Pre-condition
Desktop app running and no other file command running. A readable `.zpp` file exists.

## Post-condition
Project processed and shown, title bound to the file name, file added to the Recent list. On failure: error shown and project reset.

## Related Business Process
[[BP01 Manage Project Files.bpmn|BP01 Manage Project Files]]

## System Integration
- [[SI03.01.ProjectFileZpp|SI03.01 ProjectFileZpp]]

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Choose File > Open (Ctrl+O);
|System|
if (Unsaved changes?) then (yes)
:Ask to discard changes;
|Planner|
if (Discard confirmed?) then (yes)
else (no)
:Keep current project;
stop
endif
else (no)
|System|
endif
:Show open-file dialog (.zpp);
|Planner|
:Pick project file;
|System|
:Read and upgrade .zpp (SI03.01);
:Check holiday rules;
if (File readable and rules allowed?) then (yes)
:Process project: scenarios, compile, outputs;
:Bind title, record recent file;
else (no)
:Show error, reset project;
stop
endif
|Planner|
:Work on project;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs` line 699 `OpenProjectFileInternalAsync`
- Implementation: `MainViewModel.cs` line 1316 `OpenProjectFileAsync`, line 1432 `OpenRecentProjectFileAsync`, line 1402 `OpenProjectFileAsync(string)`
- Implementation: `src/Zametek.ProjectPlan.Desktop/App.axaml.cs` line 274-277 (file argument at start)
- Alternative: Recent list or start-up file argument skip the dialog; a failed Recent entry is removed from the list.
- Clear Recent (`MainViewModel.cs` line 1471) and Close Project (line 1632) have no own use case.
- A file given at start opens before the recovery-copy offer (UC05); opening a copy then replaces it without asking about unsaved changes.
- Recent list: up to 10 files (`MaxRecentProjectFilePaths`), newest first, no duplicates, full paths (underscores doubled), then "Clear Recently Opened..."; updated after every open and save.
- Browser host: the dialog service throws `NotSupportedException`; Open shows the error dialog and resets the project (after the unsaved-changes question).

## Acceptance

[[AC-01 Open Project File]] (9 scenarios, 7 with a test)
