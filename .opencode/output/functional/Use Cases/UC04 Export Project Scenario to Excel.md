---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC04 Export Project Scenario to Excel

## Description
The Planner writes the scenario on show, with its resource and tracking chart series, to an Excel workbook (`.xlsx`).

## Actor
Planner

## Pre-condition
Desktop app running, a scenario on show, no other file command running.

## Post-condition
`.xlsx` written at the chosen path; project and change marks unchanged.

## Related Business Process
[[BP01 Manage Project Files.bpmn|BP01 Manage Project Files]]

## System Integration
- [[SI03.03.ExcelScenarioWorkbook|SI03.03 ExcelScenarioWorkbook]]

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Choose File > Export;
|System|
:Build default name <title>-<scenario>;
:Show save-file dialog (.xlsx);
|Planner|
:Choose target file;
|System|
if (File name chosen and .xlsx?) then (yes)
:Build scenario model;
:Write workbook with chart series (SI03.03);
else (no)
:Stop or show error;
stop
endif
|Planner|
:Receive workbook;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs` line 1599 `ExportProjectScenarioFileAsync`, line 565 `ProjectScenarioExport`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Files/FileFormatHelper.cs` line 38 `GetProjectScenarioExportFormat`
- Write failures (IO, too many simulation iteration rows) show an error dialog.
- The export is written to a `.tmp` file, flushed, then swapped in (2 s retries). Only when no `.tmp` can be made or the swap keeps failing it overwrites in place, which can leave a half-written file on failure.

## Acceptance

[[AC-04 Export Project Scenario to Excel]] (10 scenarios, 8 with a test)
