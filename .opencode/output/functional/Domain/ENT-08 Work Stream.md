---
id: ENT-08
name: Work Stream
kind: entity
representations:
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Settings/WorkStreamModel.cs
    symbol: WorkStreamModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Settings/WorkStreamSettingsModel.cs
    symbol: WorkStreamSettingsModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_3_2/Settings/WorkStreamModel.cs
    symbol: v0_3_2 WorkStreamModel / WorkStreamSettingsModel (introduced)
    role: storage
  - file: src/Zametek.Data.ProjectPlan/VersionMapper.cs
    symbol: VersionMapper
    role: storage
  - file: src/Zametek.Common.ProjectPlan/WorkStreams/WorkStreamModel.cs
    symbol: WorkStreamModel (record)
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Settings/WorkStreamSettingsModel.cs
    symbol: WorkStreamSettingsModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/WorkStreams/UpdateWorkStreamModel.cs
    symbol: UpdateWorkStreamModel (IsPhase, IsHiddenFromCharts, ColorFormat + flags)
    role: domain
  - file: src/Zametek.Common.ProjectPlan/WorkStreams/TargetWorkStreamModel.cs
    symbol: TargetWorkStreamModel (Id, Name, IsPhase)
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/ProjectPlanMapper.cs
    symbol: Lib WorkStream<int> (id, name, isPhase)
    role: api
  - file: src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/ManagedWorkStreamViewModel.cs
    symbol: ManagedWorkStreamViewModel / IManagedWorkStreamViewModel
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamEditViewModel.cs
    symbol: WorkStreamEditViewModel (bulk edit)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ActivityManagement/WorkStreamSelectorViewModel.cs
    symbol: WorkStreamSelectorViewModel (phaseOnly for resources)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs
    symbol: WorkStreams worksheet
    role: domain
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-08 Work Stream

## Description
A named grouping of activities (e.g. team, stream) used to group the Gantt chart and colour. A work stream flagged as phase is a sequential project phase; indirect resources can be tied to phases (ENT-06 interActivityPhases). Lives in the scenario's work stream settings.

## Identity
-

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| id | integer | yes | next id | unique in scenario | WorkStreamModel.cs:6 |
| name | text | no | "" | free text; inline edit only (not in bulk edit) | :8; src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/ManagedWorkStreamViewModel.cs:41-46; UpdateWorkStreamModel.cs:4-16 |
| isPhase | boolean | no | false | phase = selectable as resource interActivityPhase; sent to engine | :10; src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/ManagedWorkStreamViewModel.cs:48-62; ProjectPlanMapper.cs:284 |
| isHiddenFromCharts | boolean | no | false | Gantt + resource chart hide it (no compile); activity hidden when all its target work streams hidden (since v0.6.2) | :12-13; src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/ManagedWorkStreamViewModel.cs:64-83; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/HiddenFromCharts.cs:116-117 |
| displayOrder | integer | no | -1 on add, recalculated | grid position, set by system | :15; src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:152, src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:428-438 |
| colorFormat.a/r/g/b | integer x4 | no | random on add; Excel: None | Gantt group colour | :17; src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:153; XlsxScenarioFileImporter.cs:362 |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| work stream settings of | [[ENT-03 Scenario\|ENT-03 Scenario]] | 1 : 0..* | owns | src/Zametek.Common.ProjectPlan/Settings/WorkStreamSettingsModel.cs:6 |
| targeted by (TargetWorkStreams) | [[ENT-04 Activity\|ENT-04 Activity]] | 0..* : 0..* | references | src/Zametek.Common.ProjectPlan/Activities/ActivityModel.cs:16 |
| phase of indirect resource (InterActivityPhases) | [[ENT-06 Resource\|ENT-06 Resource]] | 0..* : 0..* | references | src/Zametek.Common.ProjectPlan/Resources/ResourceModel.cs:37 |

## Invariants
- Id unique in scenario - PlanCheck.cs:232-236
- Unknown TargetWorkStreams / InterActivityPhases id in file = warning notFound - PlanCheck.cs:300,316-324
- After any work stream change resources reconcile phases synchronously before resource settings republished - src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:410-423; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:696-714
- Removed / un-phased work stream disappears from resource phase selection (phaseOnly filter) - WorkStreamSelectorViewModel.cs:139-152
- Activity with no target work stream grouped under default group in Gantt - src/Zametek.ViewModel.ProjectPlan/GanttChartManagement/GanttChartManagerViewModel.cs:714-716
- HasPhases (core) = any work stream IsPhase; drives enabling of resource phase picker - CoreViewModel.cs:194-198; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:75-77
- Count <= GraphLimits.MaximumWorkStreamCount - PlanCheck.cs:506
- isHiddenFromCharts only change -> no compile; other change -> RequestCompilation - src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:238-249; CoreViewModel.cs:741-764,1049-1070

## Lifecycle
- **Created: add (next id, random colour)**: UC11 (src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:137-168)
- **Created: duplicate (new id, DisplayOrder -1)**: UC11 (src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:260-302)
- **Created: open/import file, Excel import**: UC01, UC03 (XlsxScenarioFileImporter.cs:340-365)
- **Changed: inline edit (name, phase, hidden, colour, drag order) or bulk dialog (phase, hidden, colour)**: UC11 (src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:206-258,344-378)
- **Changed: renumber**: UC11 (src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:322-342)
- **Removed: remove selected (no confirm); activities drop the id via selector**: UC11 (src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:170-204)

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC11 Maintain Work Streams\|UC11]] | CRUD, renumber |
| [[UC12 Assign Resources and Work Streams\|UC12]] | activity TargetWorkStreams; resource phases |
| [[UC15 Compile Schedule\|UC15]] | mapped to Lib WorkStream (phase info for indirect resources) |
| [[UC16 Review Gantt Chart\|UC16]] | grouping, colour, hidden |
| [[UC17 Review Resource Chart\|UC17]] | grouping, colour, hidden |
| [[UC01 Open Project File\|UC01]] | stored in WorkStreamSettings |
| [[UC02 Save Project File\|UC02]] | stored in WorkStreamSettings |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | stored in WorkStreamSettings |
| [[UC03 Import Project Scenario\|UC03]] | Excel WorkStreams sheet |
| [[UC04 Export Project Scenario to Excel\|UC04]] | Excel WorkStreams sheet |
| [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] | Excel WorkStreams sheet |
| [[UC28 Compile Project from Command Line\|UC28]] | read by engine; PlanCheck duplicates/limits |
| [[UC33 Submit Compile Job via API\|UC33]] | read by engine; PlanCheck duplicates/limits |
| [[SI01.01.CompileProject\|SI01.01]] | read by engine; PlanCheck duplicates/limits |
| [[SI02.01.CompileCommand\|SI02.01]] | read by engine; PlanCheck duplicates/limits |

## Notes
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Settings/WorkStreamModel.cs` `WorkStreamModel`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Settings/WorkStreamSettingsModel.cs` `WorkStreamSettingsModel`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_3_2/Settings/WorkStreamModel.cs` `v0_3_2 WorkStreamModel / WorkStreamSettingsModel (introduced)`
- Doc note: docs/zpp.schema.json:617 Name is `string` (not nullable) unlike Resource Name; domain default "".
- Schema gives no description for IsPhase; Lib doc: "Whether the work stream represents a sequential phase of the project."
- MS Project import creates no work streams (MicrosoftProjectFileImporter.cs only builds resources/activities).
