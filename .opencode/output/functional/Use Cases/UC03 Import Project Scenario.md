---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC03 Import Project Scenario

## Description
The Planner replaces the scenario on show with the content of an Excel workbook (`.xlsx`) or a Microsoft Project file (`.mpp` / `.xml`). The imported scenario keeps the id and title of the scenario it replaces and is auto-compiled.

## Actor
Planner

## Pre-condition
Desktop app running, a project with a scenario on show is loaded, no other file command running.

## Post-condition
The scenario on show holds the imported data under the same id and title; auto-compile has run. On failure the scenario is unchanged or restored.

## Related Business Process
[[BP01 Manage Project Files.bpmn|BP01 Manage Project Files]]

## System Integration
- [[SI03.02.MicrosoftProjectImport|SI03.02 MicrosoftProjectImport]]
- [[SI03.03.ExcelScenarioWorkbook|SI03.03 ExcelScenarioWorkbook]]

## Activity Diagram

```plantuml
@startuml
|Planner|
start
:Choose File > Import;
|System|
if (Scenario has unsaved changes?) then (yes)
:Ask to discard scenario changes;
|Planner|
if (Discard confirmed?) then (yes)
else (no)
:Keep scenario;
stop
endif
else (no)
|System|
endif
:Show open-file dialog (.xlsx, .mpp, .xml);
|Planner|
:Pick file;
|System|
:Detect format by extension;
:Read file into import model (SI03.03 / SI03.02);
:Check holiday rules;
if (Import without problems?) then (yes)
:Replace scenario on show (same id and title);
:Run auto-compile;
else (no)
:Show problems; offer CSV report;
stop
endif
|Planner|
:Review imported scenario;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs` line 1550 `ImportProjectScenarioFileAsync`, line 529 `ProjectScenarioImport`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs` line 2460 `ProcessProjectScenarioImport`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Xlsx/ImportProblemsPresenter.cs` line 35 `ShowAsync`
- The discard question uses the scenario flag `IsProjectScenarioUpdated`, not the project-wide `ProjectHasChanges` used by open and close.
- Workbook problems: nothing is imported and no auto-compile runs. The CSV problem report is only offered when the count is above `SummaryLimit`.
- MS Project import gives no problem list, only the library message. Browser host: MS Project import throws `PlatformNotSupportedException`.
- Doc note: SI03.02 / SI03.03 say the import makes a new scenario; the code replaces the scenario on show (agrees with `docs/ARCHITECTURE.md`).
- `SummaryLimit` is 10: the CSV report is offered only for more than 10 problems.
- With auto-compile off, `RunAutoCompileAsync` compiles nothing; the change waits for a later compile (scheduler test confirms).

## Acceptance

[[AC-03 Import Project Scenario]] (11 scenarios, 11 with a test)
