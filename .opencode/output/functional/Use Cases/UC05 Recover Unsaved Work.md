---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC05 Recover Unsaved Work

## Description
After a crash or an exit without saving, the desktop app offers the recovery copies left by that run. The Planner opens a copy and gets the unsaved work back, or deletes it.

## Actor
Planner

## Pre-condition
Desktop host. An earlier run left a `.zpp` recovery copy whose `.lock` no process holds.

## Post-condition
Open: copy loaded as a project with changes, title not bound to a file, own copy written, old copy removed. Delete: copy removed. Not now: copy kept and offered again at the next start.

## Related Business Process
[[BP01 Manage Project Files.bpmn|BP01 Manage Project Files]]

## System Integration
- [[SI03.07.RecoveryCopies|SI03.07 RecoveryCopies]]
- [[SI03.01.ProjectFileZpp|SI03.01 ProjectFileZpp]]

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Start desktop app;
|System|
:Start recovery session and 5-minute timer (SI03.07);
:Open file argument if given;
:Find left copies, newest first;
:Offer copy: Open / Not now / Delete;
|Planner|
:Choose an option;
if (Open chosen?) then (yes)
|System|
:Read and upgrade copy (SI03.01);
:Process project, title not bound;
:Write own copy, remove left copy;
|Planner|
:Work on recovered project;
:Save As to keep the work (UC02);
else (no)
if (Delete chosen?) then (yes)
|System|
:Remove copy;
else (no)
|Planner|
|System|
:Keep copy for next start;
endif
|Planner|
endif
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs` line 183 `OfferLeftCopiesAsync`, line 88 `Start`, line 119 `WriteCopyIfChangedAsync`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs` line 1353 `OpenRecoveryCopyInternalAsync`, line 218 `ToggleKeepRecoveryCopyCommand`
- Implementation: `src/Zametek.ProjectPlan.Desktop/App.axaml.cs` line 296 (offer at start)
- Opening a copy asks nothing about unsaved changes: a file opened from the command line can be replaced without warning.
- A failed open does not stop the offer; the next copy is offered.
- Not available in zpp, zpp serve or the Browser host.
- The interval is fixed at 5 minutes (`docs/TODO.md` T099 open).
- Dialog title "Recovery Copy", buttons Open, Not Now, Delete (text `Message_RecoveryCopyFound`). Not Now keeps the copy for the next start.

## Acceptance

[[AC-05 Recover Unsaved Work]] (10 scenarios, 10 with a test)
