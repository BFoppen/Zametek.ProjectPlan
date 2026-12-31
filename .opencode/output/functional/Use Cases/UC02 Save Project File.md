---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC02 Save Project File

## Description
The Planner writes the whole project (all scenarios) to a `.zpp` file: to the bound file (Save, Ctrl+S) or a newly chosen file (Save As).

## Actor
Planner

## Pre-condition
Desktop app running and no other file command running.

## Post-condition
`.zpp` written atomically, title bound to the file name, Recent list updated, change marks cleared when the plan did not change during the save (recovery copy removed).

## Related Business Process
[[BP01 Manage Project Files.bpmn|BP01 Manage Project Files]]

## System Integration
- [[SI03.01.ProjectFileZpp|SI03.01 ProjectFileZpp]]

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Choose File > Save (Ctrl+S) or Save As;
|System|
if (Title bound to a file?) then (yes)
else (no)
:Show save-file dialog;
|Planner|
:Choose file name;
endif
|System|
:Read revision counters;
:Build project from all scenarios;
:Write .zpp atomically (SI03.01);
if (Write succeeded?) then (yes)
if (Plan unchanged during save?) then (yes)
:Clear change marks;
else (no)
:Keep change marks;
endif
:Bind title, record recent file;
else (no)
:Show error, keep project;
stop
endif
|Planner|
:See project saved;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs` line 1497 `SaveProjectFileAsync`, line 1525 `SaveAsProjectFileAsync`, line 748 `SaveProjectFileInternalAsync`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Files/FileStreamHelper.cs` line 49 `SaveAsync`
- Save As has no keyboard shortcut (only Open Ctrl+O, Save Ctrl+S).
- Save sets no busy state; the Planner can keep editing during the write.
- Side effect: the recovery copy is removed once there are no unsaved changes (UC05, SI03.07).
- The Planner is not told when a save writes in place: `WroteInPlace` only logs a warning and the save finishes like a normal one.

## Acceptance

[[AC-02 Save Project File]] (9 scenarios, 8 with a test)
