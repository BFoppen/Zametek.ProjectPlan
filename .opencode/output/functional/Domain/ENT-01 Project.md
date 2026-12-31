---
id: ENT-01
name: Project
kind: aggregate-root
representations:
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectModel.cs
    symbol: ProjectModel
    role: storage
  - file: src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileOpen.cs
    symbol: v0_1_0..v0_6_1 ProjectModel, upgraded on read
    role: storage
  - file: src/Zametek.Common.ProjectPlan/Projects/ProjectModel.cs
    symbol: ProjectModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Settings/ProjectDisplaySettingsModel.cs
    symbol: ProjectDisplaySettingsModel
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs
    symbol: ProjectScenarioManagerViewModel (Build/ProcessProject)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ProjectDisplaySettingsViewModel.cs
    symbol: ProjectDisplaySettingsViewModel
    role: ui
  - file: src/Zametek.Contract.ProjectPlan/Miscellaneous/ISettingService.cs
    symbol: ISettingService.ProjectId / ScenarioId
    role: ui
  - file: src/Zametek.Engine.ProjectPlan/JobRunner.cs
    symbol: OpenProjectAsync
    role: api
  - file: src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileOpen.cs
    symbol: ProjectFileOpen / ProjectFileSave
    role: domain
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-01 Project

## Description
A project = one `.zpp` file: a tree of scenarios (folders + scenarios), the data of each scenario, labels (tags) on nodes, and project-wide display settings (scenario tree sort, scenario chart axes). Exactly one scenario is "current" (the one loaded/shown).

## Identity
Key `Id` (GUID) src/Zametek.Common.ProjectPlan/Projects/ProjectModel.cs:8. Assigned: on load = file `Id` (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2378 SetProjectId); `SettingServiceBase.ProjectId` setter replaces `Guid.Empty` with new GUID (SettingServiceBase.cs:171); new project -> `ResetProject` gives `Guid.NewGuid()` (SettingServiceBase.cs:375, called src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2324); upgrade from <=v0.5.0 -> new GUID (src/Zametek.Data.ProjectPlan/v0_6_0/Converter.cs:15). Written on save from `m_SettingService.ProjectId` (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2640). Uniqueness: none checked (global GUID only).

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| version | string | yes (schema) | domain "" ; storage const "v0.6.2" | schema const "v0.6.2"; read selects upgrade path, unknown -> InvalidDataException Message_UnknownProjectFileVersion; save always ProjectLatest=v0.6.2 | src/Zametek.Common.ProjectPlan/Projects/ProjectModel.cs:6; src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectModel.cs:6; src/Zametek.Data.ProjectPlan/Versions.cs:20,22; ProjectFileOpen.cs:38-46; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2639; schema:8-12 |
| id | GUID | not in schema required list | Guid.Empty -> new GUID | - | src/Zametek.Common.ProjectPlan/ProjectModel.cs:8; SettingServiceBase.cs:171 |
| root | GUID (id of virtual root, not a node) | no | new GUID if empty/new | Guid.Empty -> NewGuid (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:391-394); root itself never in Nodes | src/Zametek.Common.ProjectPlan/ProjectModel.cs:10; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:383-413,2625,2641; schema:18-22 |
| current | GUID (node id of loaded scenario) | no | runtime ScenarioId | if no Files item -> last node's file loaded; none -> P "hasNoData" | src/Zametek.Common.ProjectPlan/ProjectModel.cs:12; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2423-2447,2642; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:44-62,77-85; schema:23-27 |
| nodes | list of [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] | no | [] | empty -> one new "Base" scenario, Files ignored; unique Id; no parent cycle | src/Zametek.Common.ProjectPlan/ProjectModel.cs:14; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2395-2421; PlanCheck.cs:95-150 |
| files | list of {nodeId GUID, scenario [[ENT-03 Scenario\|ENT-03 Scenario]]} | no | [] | items: NodeId+Scenario required (schema:1556-1559); one per File-node; last item wins for duplicate NodeId (PlanCheck.cs:380-393) | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioFileModel.cs:6,8; src/Zametek.Common.ProjectPlan/ProjectModel.cs:16 |
| tags | list of {nodeId GUID, label string} | no | [] | tags of root dropped on save (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2627-2635) | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioTagModel.cs:6,8; src/Zametek.Common.ProjectPlan/ProjectModel.cs:18 |
| displaySettings.projectScenarioSortMode | enum SortMode {Name=0,CreatedOn=1,ModifiedOn=2} | no | 0 Name (enum default) | enum value must exist (PlanCheck FindChoices :75) | src/Zametek.Common.ProjectPlan/Settings/ProjectDisplaySettingsModel.cs:6; src/Zametek.Common.ProjectPlan/Other/SortMode.cs:4; schema:1583-1591 |
| displaySettings.projectScenarioSortDirection | enum {Ascending=0,Descending=1} | no | 0 | as above | ProjectDisplaySettingsModel.cs:8; src/Zametek.Common.ProjectPlan/Other/SortDirection.cs:4 |
| displaySettings.scenarioChartTrackedMetricXAxis / Y1Axis / Y2Axis | enum TrackedMetrics (None=0, RisksCriticality, ...) | no | 0 None | as above | ProjectDisplaySettingsModel.cs:11,13,15; src/Zametek.Common.ProjectPlan/Metrics/TrackedMetrics.cs:5 |
| displaySettings.scenarioChartCurveFittingTypeY1 / Y2 | enum CurveFittingType {None,Linear,Exponential,Logarithmic,Power,PolynomialOrder2..4} | no | None | as above | ProjectDisplaySettingsModel.cs:17,19; src/Zametek.Common.ProjectPlan/Other/CurveFittingType.cs:4 |
| displaySettings.scenarioChartShowNamesY1 / Y2 | bool | no | false | - | ProjectDisplaySettingsModel.cs:21,23 |
| displaySettings.scenarioChartShowDerivativeY1 / Y2 | bool | no | false | - | ProjectDisplaySettingsModel.cs:25,27 |
| displaySettings.scenarioChartAbsoluteCurveFittingY1 / Y2 | bool | no | false | - | ProjectDisplaySettingsModel.cs:29,31 |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| nodes | [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] | 1 : 0..* (file); 1 : 1..* at runtime (empty -> Base created) | owns | src/Zametek.Common.ProjectPlan/ProjectModel.cs:14; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2395-2421 |
| files[].scenario | [[ENT-03 Scenario\|ENT-03 Scenario]] | 1 : 0..* (one per File node) | owns | src/Zametek.Common.ProjectPlan/ProjectModel.cs:16; ProjectScenarioFileModel.cs:8; schema:1561 |
| current | [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] | 1 : 0..1 | references | src/Zametek.Common.ProjectPlan/ProjectModel.cs:12; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2423 |
| (none) | [[ENT-13 App Settings\|ENT-13 App Settings]] | - | references | src/Zametek.Data.ProjectPlan/v0_6_0/Converter.cs:67 |
| (indirect) | [[ENT-14 Recovery Copy\|ENT-14 Recovery Copy]] | 1 : 0..* | references | src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2589:BuildProjectCopy |

## Invariants
- Saved file always has `Version` = v0.6.2 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2639; ProjectFileSave.cs:27; src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectModel.cs:6 getter-only).
- Project id, root id, scenario id never `Guid.Empty` at runtime (SettingServiceBase.cs:171,197; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:391-394).
- At runtime project has >= 1 scenario: load of empty Nodes, new project, and delete of last scenario all create "Base" scenario (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2395-2421, 2309-2366, 1349-1383). Label_BaseNode = "Base" (src/Zametek.Resource.ProjectPlan/Labels.resx:819).
- Current = id of loaded scenario at save (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2642); before save, loaded scenario is written into Files and its node ModifiedOn = now (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2555-2570).
- Nodes saved ordered by CreatedOn (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2574-2576).
- Root tags never saved (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2627-2635), although upgrade writes a root tag "Root" (src/Zametek.Data.ProjectPlan/v0_6_0/Converter.cs:47-51) that the app drops on next save.
- Pre-load check (engine/CLI/API, not desktop): duplicate node Id -> duplicateId; parent cycle -> notAllowed at ParentId; enum value not defined anywhere in Nodes/Tags/DisplaySettings -> notAllowed; nodes present but no Files item for scenario to load -> hasNoData (PlanCheck.cs:68-150; messages src/Zametek.Resource.ProjectPlan/Messages.resx:243,246,258).
- Read: JSON null = member default (ProjectFileOpen.cs:17-20); texts kept as text (no date re-parsing) (ProjectFileOpen.cs:175-187).

## Lifecycle
- **created (new)**: ResetProject: new ProjectId, new Root, one Base scenario, default display settings, not dirty UC01 (new/close) / app start (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2309-2366; SettingServiceBase.cs:372-376)
- **created (from import)**: CLI/API import: ResetProject then import into Base UC03, UC28-UC31 (src/Zametek.Engine.ProjectPlan/JobRunner.cs:241-263)
- **loaded**: ProcessProject: set id, display settings, root, tags, files, nodes, load Current (else last node) UC01, UC05, UC26 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2368-2458)
- **upgraded**: older version read -> converted to current; <=v0.5.0 gets new ids + single Base node + tag "Converted from previous version" UC01 (ProjectFileOpen.cs:53-166; src/Zametek.Data.ProjectPlan/v0_6_0/Converter.cs:7-59; src/Zametek.Resource.ProjectPlan/Messages.resx:339)
- **changed**: any node/tag/display edit sets IsProjectUpdated; dirty = IsProjectUpdated OR scenario updated UC25, UC26, UC27 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2014-2030, 263-268)
- **saved**: BuildProject -> Converter.Format v0_6_2 -> indented JSON, nulls omitted UC02, CLI output (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2513-2587; ProjectFileSave.cs:11-29)
- **recovery snapshot**: BuildProjectCopy (no state change) UC05 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2589-2617)
- **removed**: not deleted by app; closed by ResetProject - (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2309)

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC01 Open Project File\|UC01]] | ProjectFileOpen + ProcessProject |
| [[UC02 Save Project File\|UC02]] | BuildProject + ProjectFileSave |
| [[UC05 Recover Unsaved Work\|UC05]] | BuildProjectCopy snapshot, reopened as project |
| [[UC25 Organise Scenarios\|UC25]] | tree, Current, display settings (sort, scenario chart axes) |
| [[UC26 Switch Active Scenario\|UC26]] | tree, Current, display settings (sort, scenario chart axes) |
| [[UC27 Compare Tracked Scenarios\|UC27]] | tree, Current, display settings (sort, scenario chart axes) |
| [[UC28 Compile Project from Command Line\|UC28]] | project file is job input; `--scenario` repoints Current (src/Zametek.Engine.ProjectPlan/JobRunner.cs:273-279) |
| [[UC31 Run Job on Remote Server\|UC31]] | project file is job input; `--scenario` repoints Current (src/Zametek.Engine.ProjectPlan/JobRunner.cs:273-279) |
| [[UC33 Submit Compile Job via API\|UC33]] | project file is job input; `--scenario` repoints Current (src/Zametek.Engine.ProjectPlan/JobRunner.cs:273-279) |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | file format of the project |
| [[SI01.01.CompileProject\|SI01.01]] | compile input, PlanCheck pre-load |
| [[SI02.01.CompileCommand\|SI02.01]] | compile input, PlanCheck pre-load |
| [[SI01.02.ListScenarios\|SI01.02]] | scenario listing from project nodes |
| [[SI02.03.ListScenariosCommand\|SI02.03]] | scenario listing from project nodes |
| [[SI01.06.GetProjectSchema\|SI01.06]] | schema of the file (docs/zpp.schema.json) |

## Notes
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectModel.cs` `ProjectModel`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileOpen.cs` `v0_1_0..v0_6_1 ProjectModel, upgraded on read`
- Implementation: `src/Zametek.Common.ProjectPlan/Projects/ProjectModel.cs` `ProjectModel`
- Doc note: schema:13-17 lists `Id` without `required`; docs/PROJECT-FILE.md:13 says schema requires "the version, and the ids of the nodes, the files...". Code: missing project Id -> Guid.Empty -> replaced by new GUID (SettingServiceBase.cs:171). Consistent.
- Doc note: PROJECT-FILE.md:154 "puts the first node of the cycle ... at the top of the tree". Code puts EVERY node found in a cycle at top level (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:759-765, IsInCycle :797-810) in processing order; a second node of a 2-cycle may already have been re-parented when checked. Behaviour on desktop = all cycle members whose walk returns to themselves get ParentId=Root.
- Desktop load does NOT run PlanCheck (only engine JobRunner CheckProject, src/Zametek.Engine.ProjectPlan/JobRunner.cs:283).
