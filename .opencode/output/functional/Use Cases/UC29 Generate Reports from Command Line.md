---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC29 Generate Reports from Command Line

## Description
A script or CI pipeline publishes a plan as files: the project, the Excel scenario workbook, chart and graph images and the CSV data, all named after the input file.

## Actor
Automation Client

## Pre-condition
Valid input file (SI02.01 / SI02.02); output directories exist.

## Post-condition
Requested files written (temp file, then swap); metrics printed; exit code 0, or 1 when an output failed.

## Related Business Process
[[BP07 Run Schedule Job from Command Line.bpmn|BP07 Run Schedule Job from Command Line]]

## System Integration
- [[SI02.04.OutputOptions|SI02.04 OutputOptions]]
- [[SI03.01.ProjectFileZpp|SI03.01 ProjectFileZpp]]
- [[SI03.03.ExcelScenarioWorkbook|SI03.03 ExcelScenarioWorkbook]]
- [[SI03.04.ChartAndGraphExport|SI03.04 ChartAndGraphExport]]
- [[SI03.05.DataCsvExport|SI03.05 DataCsvExport]]

## Activity Diagram

```plantuml
@startuml
|Automation Client|
start
:Run zpp with -o, -x, chart, graph or data directories;
|System|
:Check sizes and directories;
if (Options valid?) then (yes)
else (no)
:Usage error (exit 2) or missing directory (exit 1);
stop
endif
:Build output file names <title><suffix>.<fmt>;
:Compile scenario;
:Save project -o (SI03.01) and workbook -x (SI03.03);
if (-o / -x written?) then (yes)
:Write charts and graphs (SI03.04);
:Write scenario chart and data CSVs (SI03.05);
if (All outputs written?) then (yes)
:Print metrics, exit 0;
else (no)
:Print metrics, exit 1;
endif
else (no)
:Stop without metrics (exit 1);
stop
endif
|Automation Client|
:Collect files and exit code;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ProjectPlan.CommandLine/Program.cs` line 236 `RunAsync` (requests), line 458 `BuildOutputFilenames`
- Implementation: `src/Zametek.Engine.ProjectPlan/JobRunner.cs` line 410-603 (outputs), line 900 `WriteReportedOutputAsync`
- Doc note: `docs/COMMAND-LINE.md` does not say that a failed -o or -x stops the run without metrics, while a failed chart does not.
- The scenario name is never part of a file name; existing files are replaced without asking.
- File names are `{title}{suffix}.{format}` with the format in lower case (charts jpeg|png|bmp|webp|svg, graphs jpeg|png|pdf|svg|graphml|dot); default `.jpeg`.

## Acceptance

[[AC-29 Generate Reports from Command Line]] (10 scenarios, 10 with a test)
