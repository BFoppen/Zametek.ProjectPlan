---
id: CMP-07
name: Common
kind: library
path: src/Zametek.Common.ProjectPlan
---
# CMP-07 Common

Overview: [[COMPONENTS]].

## Responsibility
Shared plain data model (records + enums) of project, scenarios, activities, resources, work streams, holidays, settings, metrics, simulation and graphs; plus app version text, import-issue codes and two exceptions. No logic besides small helpers.

## Parts
| Part | Responsibility | Serves |
|---|---|---|
| Activities/ | ActivityModel, edge/node, trackers, scheduled + target activity | [[ENT-04 Activity\|ENT-04]], [[ENT-05 Activity Tracker\|ENT-05]], [[Derivations#BR-078 Own Estimate Follows Most Likely\|BR-078]] |
| Assessment/ | Resource series, tracking points/series sets (EV/charts data) | [[ENT-12 Metrics\|ENT-12]] |
| Dependencies/ | DependentActivityModel, UpdateDependentActivityModel | [[ENT-04 Activity\|ENT-04]] |
| Display/ | Node/edge types, dash/weight styles, color + default formats | [[ENT-03 Scenario\|ENT-03]], [[ENT-04 Activity\|ENT-04]], [[ENT-10 Activity Severity\|ENT-10]] |
| Events/ | Event node/edge models (arrow graph) | [[ENT-03 Scenario\|ENT-03]] |
| Exceptions/ | GraphCompilationTimeoutException, ScenarioImportException | [[Limits#BR-044 Compile Timeout\|BR-044]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] |
| Graphs/ | Arrow/vertex graph, compilation (+errors), layout models | [[ENT-03 Scenario\|ENT-03]] |
| Holidays/ | HolidayModel, recurrence rule/day/frequency, set-by models | [[ENT-09 Holiday\|ENT-09]] |
| Metrics/ | Costs, billings, efforts, margins, risks, headcount, curve fit, scenario chart, tracked metrics | [[ENT-12 Metrics\|ENT-12]] |
| Other/ | Enums (NonWorkingDayMode, ScheduleMode, formats, themes, sort/group...), AppVersion, TimesheetDayLoad | [[ENT-01 Project\|ENT-01]], [[ENT-03 Scenario\|ENT-03]], [[ENT-06 Resource\|ENT-06]], [[ENT-09 Holiday\|ENT-09]], [[ENT-13 App Settings\|ENT-13]], [[Derivations#BR-019 Non-Working Day Mode Selects Calendar\|BR-019]] |
| Projects/ | ProjectModel, scenario node/file/tag/import models, RecoveryCopyModel, ImportIssue(+Codes) | [[ENT-01 Project\|ENT-01]], [[ENT-02 Scenario Node\|ENT-02]], [[ENT-03 Scenario\|ENT-03]], [[ENT-14 Recovery Copy\|ENT-14]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]], [[SI03.07.RecoveryCopies\|SI03.07]], [[Limits#BR-098 Workbook Size Limits\|BR-098]] |
| Resources/ | ResourceModel, schedule, trackers, target, update models | [[ENT-06 Resource\|ENT-06]], [[ENT-07 Resource Tracker\|ENT-07]], [[Calculations#BR-142 Target Resource Operator Semantics\|BR-142]] |
| Services/ | ArrowGraphType enum | [[ENT-03 Scenario\|ENT-03]] |
| Settings/ | AppSettingsModel, display settings, graph/holiday/resource/work-stream settings, severity, data grid, window placement | [[ENT-10 Activity Severity\|ENT-10]], [[ENT-13 App Settings\|ENT-13]], [[Derivations#BR-020 Default Non-Working Day Mode\|BR-020]], [[Limits#BR-044 Compile Timeout\|BR-044]], [[Limits#BR-110 Settings Defaults And Limits\|BR-110]] |
| Simulation/ | SimulationSettings/Input/Summary/Statistic models, SimulationCsvFile | [[ENT-11 Simulation Settings and Result\|ENT-11]] |
| WorkStreams/ | WorkStreamModel, target + update models | [[ENT-08 Work Stream\|ENT-08]] |

## Dependencies
- Components: -
- External: Zametek.Maths.Graphs.Primitives 4.2.0

## Public interface
- ProjectModel: project file root (ENT-01)
- ProjectScenarioNodeModel / ProjectScenarioModel / ProjectScenarioFileModel: scenario tree + content
- ActivityModel, ActivityTrackerModel, ResourceModel, ResourceTrackerModel, WorkStreamModel, HolidayModel, ActivitySeverityModel: plan entities
- SimulationSettingsModel / SimulationSummaryModel: Monte Carlo input/result
- MetricsModel + Metrics/*: metric results
- AppSettingsModel: app settings + defaults/limits
- RecoveryCopyModel / RecoveryCopyReasons: recovery copy meta
- ImportIssue / ImportIssueCodes: xlsx import problems (21 codes)
- AppVersion: Text/Numeric/Read from AssemblyInformationalVersion
- GraphCompilationTimeoutException, ScenarioImportException
- DefaultFormatCollections: default node/edge formats

## Serves
- Integrations: [[SI03.03.ExcelScenarioWorkbook|SI03.03]], [[SI03.07.RecoveryCopies|SI03.07]]
- Entities: [[ENT-01 Project|ENT-01]], [[ENT-02 Scenario Node|ENT-02]], [[ENT-03 Scenario|ENT-03]], [[ENT-04 Activity|ENT-04]], [[ENT-05 Activity Tracker|ENT-05]], [[ENT-06 Resource|ENT-06]], [[ENT-07 Resource Tracker|ENT-07]], [[ENT-08 Work Stream|ENT-08]], [[ENT-09 Holiday|ENT-09]], [[ENT-10 Activity Severity|ENT-10]], [[ENT-11 Simulation Settings and Result|ENT-11]], [[ENT-12 Metrics|ENT-12]], [[ENT-13 App Settings|ENT-13]], [[ENT-14 Recovery Copy|ENT-14]]
- Rules: [[Derivations#BR-019 Non-Working Day Mode Selects Calendar|BR-019]], [[Derivations#BR-020 Default Non-Working Day Mode|BR-020]], [[Calculations#BR-022 Effective Project Start|BR-022]], [[Limits#BR-044 Compile Timeout|BR-044]], [[Derivations#BR-078 Own Estimate Follows Most Likely|BR-078]], [[Limits#BR-098 Workbook Size Limits|BR-098]], [[Limits#BR-110 Settings Defaults And Limits|BR-110]], [[Calculations#BR-142 Target Resource Operator Semantics|BR-142]]

## Tests
- covered indirectly
- test/Zametek.ProjectPlan.CommandLine.Tests/AppVersionTests.cs:14:AppVersionTests checks AppVersion.Text vs Directory.Build.props, MSIX manifests, MSI, docs examples, notices

## Source
- `src/Zametek.Common.ProjectPlan/Zametek.Common.ProjectPlan.csproj:11:PackageReference`
- `src/Zametek.Common.ProjectPlan/Projects/ProjectModel.cs:4:ProjectModel`
- `src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:4:ProjectScenarioModel`
- `src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs:8,28:RecoveryCopyModel/RecoveryCopyReasons`
- `src/Zametek.Common.ProjectPlan/Projects/ImportIssue.cs:13:ImportIssue`
- `src/Zametek.Common.ProjectPlan/Projects/ImportIssueCodes.cs:7:ImportIssueCodes`
- `src/Zametek.Common.ProjectPlan/Other/AppVersion.cs:10-29:AppVersion`
- `src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs:4:AppSettingsModel`
- `src/Zametek.Common.ProjectPlan/Simulation/SimulationSummaryModel.cs:16:SimulationSummaryModel`
- `src/Zametek.Common.ProjectPlan/Exceptions/GraphCompilationTimeoutException.cs:16`
- `src/Zametek.Common.ProjectPlan/Exceptions/ScenarioImportException.cs:9`
- `src/Zametek.Common.ProjectPlan/Display/DefaultFormatCollections.cs:3`
