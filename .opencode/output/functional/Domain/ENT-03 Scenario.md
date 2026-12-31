---
id: ENT-03
name: Scenario
kind: aggregate-root
representations:
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectScenarioFileModel.cs
    symbol: ProjectScenarioFileModel (NodeId + Scenario)
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectScenarioModel.cs
    symbol: ProjectScenarioModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Settings/ProjectScenarioDisplaySettingsModel.cs
    symbol: ProjectScenarioDisplaySettingsModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Settings/ResourceSettingsModel.cs
    symbol: ResourceSettingsModel / WorkStreamSettingsModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_5_0/Settings/GraphSettingsModel.cs
    symbol: GraphSettingsModel / HolidaySettingsModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_1/Graphs/GraphLayoutModel.cs
    symbol: GraphLayoutModel / NodeLayoutModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/VersionMapper.cs
    symbol: VersionMapper FromV0_6_0ToCurrent / FromV0_6_1ToCurrent
    role: storage
  - file: src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioFileModel.cs
    symbol: ProjectScenarioFileModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs
    symbol: ProjectScenarioModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Settings/ProjectScenarioDisplaySettingsModel.cs
    symbol: ProjectScenarioDisplaySettingsModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Settings/ResourceSettingsModel.cs
    symbol: ResourceSettingsModel, WorkStreamSettingsModel, HolidaySettingsModel, GraphSettingsModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Display/EdgeTypeFormatModel.cs
    symbol: EdgeTypeFormatModel, NodeTypeFormatModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Graphs/GraphLayoutModel.cs
    symbol: GraphLayoutModel, NodeLayoutModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioImportModel.cs
    symbol: ProjectScenarioImportModel (xlsx / MS Project import)
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Graphs/GraphCompilationModel.cs
    symbol: GraphCompilationModel
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs
    symbol: CoreViewModel (RequestedProjectStart, ProjectStart, Today, *Settings, ArrowGraphLayout, VertexGraphLayout, GraphCompilation, ArrowGraph, VertexGraph)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/Core/ProjectScenarioDisplaySettingsViewModel.cs
    symbol: ProjectScenarioDisplaySettingsViewModel (SetValues/GetValues)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs
    symbol: ResourceSettingsManagerViewModel, GraphSettingsManagerViewModel
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs
    symbol: "ProjectScenarioManagerViewModel (m_FileScenarioLookup: NodeId -> file)"
    role: ui
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-03 Scenario

## Description
One version of a project plan: start date, "today", the activity network, the settings that the schedule and the charts use (resources, work streams, holidays, graph formats/severities, display switches), the persisted graph node positions, and the last derived results (metrics, simulation). A project holds 1 scenario per scenario node of type File; exactly one is loaded ("current") into the core at a time.

## Identity
No own id field. Key = `ProjectScenarioFileModel.NodeId` (Guid) = Id of its ENT-02 Scenario Node of type File (src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioFileModel.cs:6; schema:80-83 "The id of the node of the scenario"). Assigned: `Guid.NewGuid()` on the node at create (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1104,:1115); new project: node Id = `m_SettingService.ScenarioId` (:2334), which `ResetProjectScenario` sets to `Guid.NewGuid()` (src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:378-382). Paste clones get new Guids (ProjectScenarioManagerViewModel.cs:1573-1580 CloneSubtrees(..., Guid.NewGuid, ...)). Uniqueness: one file per NodeId within a project — lookup is a dictionary keyed by NodeId, later entry overwrites (ProjectScenarioManagerViewModel.cs:453). Currently loaded scenario id = `ISettingService.ScenarioId`, set only after load completes (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1829, :1680; SettingServiceBase.cs:283).

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| nodeId | id (Guid) | yes (schema) | new Guid of node | = ENT-02 Id, File node | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioFileModel.cs:6; schema:1556-1558 |
| projectStart | date-time (DateTimeOffset) | yes for zpp/serve (PlanCheck) | new scenario: local today | not default; day in 1900-01-01..2999-12-31 (PlanDateCheck); converted to local via DateTimeCalculator on set; kept as given (requested start) | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:6; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:793-828; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:172-182; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/PlanDateCheck.cs:17,22,27; xlsx import check src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:606-620 |
| effectiveProjectStart | date-time, nullable | no | null (older versions) | Calculated: first working day on/after projectStart = day 0; falls back to projectStart when calendar has no working day; value in file ignored on load (recomputed) | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:8-10; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:851-867 UpdateProjectStart, :1916 written from ProjectStart; src/Zametek.Data.ProjectPlan/VersionMapper.cs:862-868 |
| today | date-time | no | new scenario: local today | converted to local (GetLocal(value.DateTime)); "Sync today" sets DateTime.Today; changing it does not mark outputs stale | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:12; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:870-886; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:524 |
| dependentActivities | list<[[ENT-04 Activity\|ENT-04 Activity]]> | no | [] | count <= GraphLimits.MaximumActivityCount; dependency lists sorted by id on build | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:14; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:504; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1934 SortDependencies |
| graphSettings | value object (4d) | no | defaults (4d) | lists that are empty/missing replaced by defaults on load (CompleteGraphSettings) | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:16; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioHelper.cs:668-691; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1760 |
| resourceSettings | value object (4c) | no | (4c) |  | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:18 |
| workStreamSettings.workStreams | list<[[ENT-08 Work Stream\|ENT-08 Work Stream]]> | no | [] | count <= GraphLimits.MaximumWorkStreamCount | src/Zametek.Common.ProjectPlan/Settings/WorkStreamSettingsModel.cs:6; SettingServiceBase.cs:338; PlanCheck.cs:506 |
| holidaySettings.holidays | list<[[ENT-09 Holiday\|ENT-09 Holiday]]> | no | new scenario: 3 holidays (Id 1 weekends `FREQ=WEEKLY;BYDAY=SA,SU`, Id 2 Christmas `FREQ=YEARLY;BYMONTH=12;BYMONTHDAY=25`, Id 3 New Year `FREQ=YEARLY;BYMONTH=1;BYMONTHDAY=1`); type default [] | count <= HolidayRuleCheck.MaximumHolidayCount (1000) | src/Zametek.Common.ProjectPlan/Settings/HolidaySettingsModel.cs:6; SettingServiceBase.cs:340-370; PlanCheck.cs:510; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:26 |
| metrics | [[ENT-12 Metrics\|ENT-12 Metrics]] (derived) | no | new() | Calculated by compile; on load the file value is kept (trusted) and overrides compiled; file without headcount (Peak null) keeps compiled headcount | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:24; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1802-1812 |
| resourceMetrics | list<[[ENT-12 Metrics\|ENT-12 Metrics]] resource metrics> (derived) | no | [] | on load only restored when non-empty, else compiled values kept | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:26; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1814-1821 |
| simulationSettings | [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]] | no | new() | Normalized (target date -> number in current calendar) on build | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:28; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1926 |
| simulationSummary | [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]] result, nullable | no | null | null = no run; file value trusted on load | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:30-31; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1823-1826 |
| displaySettings | value object (4e) | no | (4e) |  | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:33 |
| arrowGraphLayout.nodes | list<NodeLayout> (4f) | no | [] |  | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:35 |
| vertexGraphLayout.nodes | list<NodeLayout> (4f) | no | [] |  | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:37 |
| Attribute | Type | Required | Default | Constraints | Source |
| resourceSettings.resources | list<[[ENT-06 Resource\|ENT-06 Resource]]> | no | [] | active (non-IsInactive) count <= GraphLimits.MaximumResourceCount, counted 0 when areDisabled | src/Zametek.Common.ProjectPlan/Settings/ResourceSettingsModel.cs:6; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:500-505 |
| resourceSettings.defaultUnitCost | decimal (double) | no | new scenario 1.0; type default 0 | >= 0 in UI, else DataValidationException Message_UnitCostMustBeZeroOrGreater; used as UnitCost of a new resource | src/Zametek.Common.ProjectPlan/Settings/ResourceSettingsModel.cs:8; SettingServiceBase.cs:333; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:603-619, :195 |
| resourceSettings.defaultUnitBilling | decimal (double) | no | new scenario 1.0; type default 0 | >= 0 in UI (Message_UnitBillingMustBeZeroOrGreater); UnitBilling of new resource | src/Zametek.Common.ProjectPlan/Settings/ResourceSettingsModel.cs:10; SettingServiceBase.cs:334; ResourceSettingsManagerViewModel.cs:622-638, :196 |
| resourceSettings.areDisabled | boolean | no | false | true = schedule ignores resources (compile uses unlimited/spare resources); UI name DisableResources | src/Zametek.Common.ProjectPlan/Settings/ResourceSettingsModel.cs:12; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:185, :447; ResourceSettingsManagerViewModel.cs:480, :641 |
| Attribute | Type | Required | Default | Constraints | Source |
| graphSettings.activitySeverities | list<[[ENT-10 Activity Severity\|ENT-10 Activity Severity]]> | no | 4 bands: SlackLimit 1 (Black, CriticalityWeight 4, FibonacciWeight phi^3), 9 (Red, 3, phi^2), 25 (Gold, 2, phi), int.MaxValue (Green, 1, 1) | empty -> defaults on load/import | src/Zametek.Common.ProjectPlan/Settings/GraphSettingsModel.cs:6; SettingServiceBase.cs:293-327; ProjectScenarioHelper.cs:643-663, :687 |
| graphSettings.edgeTypeFormats[].edgeType | enum EdgeType {Activity, CriticalActivity, Dummy, CriticalDummy} |  | per list |  | src/Zametek.Common.ProjectPlan/Display/EdgeTypeFormatModel.cs:6; src/Zametek.Common.ProjectPlan/Display/EdgeType.cs |
| graphSettings.edgeTypeFormats[].edgeDashStyle | enum {Normal, Dashed} |  | Activity/CriticalActivity Normal; Dummy/CriticalDummy Dashed |  | src/Zametek.Common.ProjectPlan/Display/EdgeTypeFormatModel.cs:8; src/Zametek.Common.ProjectPlan/Display/DefaultFormatCollections.cs:7-33 |
| graphSettings.edgeTypeFormats[].edgeWeightStyle | enum {Normal, Bold} |  | Critical* Bold, others Normal |  | src/Zametek.Common.ProjectPlan/Display/EdgeTypeFormatModel.cs:10; DefaultFormatCollections.cs:7-33 |
| graphSettings.nodeTypeFormats[].nodeType / nodeBorderDashStyle / nodeBorderWeightStyle | enum NodeType {Activity, CriticalActivity, Dummy, CriticalDummy} / {Normal, Dashed} / {Normal, Bold} |  | DefaultFormatCollections.NodeTypeFormats (built fresh each read) | empty -> defaults on load | src/Zametek.Common.ProjectPlan/Display/NodeTypeFormatModel.cs:6-10; DefaultFormatCollections.cs:5-6, :35 |
| (node default detail) |  |  | Activity: Normal/Normal; CriticalActivity: Normal/Bold; Dummy: Dashed/Normal; CriticalDummy: Dashed/Normal (unlike the CriticalDummy edge, which is Bold) |  | src/Zametek.Common.ProjectPlan/Display/DefaultFormatCollections.cs:35-60 |
| Attribute | Type | Default | Constraints / effect | Source | Source |
| showDates | boolean | AppSettings.DefaultShowDates (false) | show dates instead of day numbers | src/Zametek.Common.ProjectPlan/Settings/ProjectScenarioDisplaySettingsModel.cs:6; src/Zametek.ViewModel.ProjectPlan/Core/ProjectScenarioDisplaySettingsViewModel.cs:71 | src/Zametek.Common.ProjectPlan/Settings/ProjectScenarioDisplaySettingsModel.cs:6; src/Zametek.ViewModel.ProjectPlan/Core/ProjectScenarioDisplaySettingsViewModel.cs:71 |
| useClassicDates | boolean | AppSettings.DefaultUseClassicDates (false) | switches DateTimeCalculator.DisplayMode Classic/Default; on load/import applied only after activities are added | :8; DisplaySettingsVM:85-105; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1742-1782 | :8; DisplaySettingsVM:85-105; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1742-1782 |
| nonWorkingDayMode | enum {0 None, 1 Weekends, 2 CustomCalendar} | AppSettings.DefaultNonWorkingDayMode (None) | not display-only: sets calculator calendar, recounts activity dates, marks outputs stale, requests compile; applied before activities on load | :10; DisplaySettingsVM:108-132; CoreViewModel.cs:1736-1748; schema:1360-1367 | :10; DisplaySettingsVM:108-132; CoreViewModel.cs:1736-1748; schema:1360-1367 |
| hideCost / hideBilling | boolean | AppSettings.DefaultHideCost / DefaultHideBilling (false) | setter does not mark scenario updated | :12, :14; DisplaySettingsVM:135-160 | :12, :14; DisplaySettingsVM:135-160 |
| arrowGraphShowNames / vertexGraphShowNames | boolean | false |  | :17, :20; DisplaySettingsVM:165, :181 | :17, :20; DisplaySettingsVM:165, :181 |
| arrowGraphEdgeRoutingMode / vertexGraphEdgeRoutingMode | enum EdgeRoutingMode {0 None, Spline, SplineBundling, StraightLine, SugiyamaSplines, Rectilinear, RectilinearToCenter} | None | mapped by name to graph library mode; set from interactive viewer | :24, :26; src/Zametek.Common.ProjectPlan/Other/EdgeRoutingMode.cs:3-18; src/Zametek.ViewModel.ProjectPlan/GraphManagement/ArrowGraphManagerViewModel.cs:291-294 | :24, :26; src/Zametek.Common.ProjectPlan/Other/EdgeRoutingMode.cs:3-18; src/Zametek.ViewModel.ProjectPlan/GraphManagement/ArrowGraphManagerViewModel.cs:291-294 |
| ganttChartGroupByMode | enum {None, Resource, WorkStream} | None |  | :30; src/Zametek.Common.ProjectPlan/Other/GroupByMode.cs | :30; src/Zametek.Common.ProjectPlan/Other/GroupByMode.cs |
| ganttChartAnnotationStyle | enum {None, Plain, Color} | None |  | :32; src/Zametek.Common.ProjectPlan/Other/AnnotationStyle.cs | :32; src/Zametek.Common.ProjectPlan/Other/AnnotationStyle.cs |
| ganttChartShowGroupLabels / ShowProjectFinish / ShowTracking / ShowToday / ShowMilestones / ShowSlack / ShowNonWorkingDays | boolean | false |  | :34-46 | :34-46 |
| ganttChartShowConnections | list<id of [[ENT-04 Activity\|ENT-04 Activity]]> | [] | activity ids whose connections are drawn; remapped when activity ids change | :48; src/Zametek.ViewModel.ProjectPlan/GanttChartManagement/GanttActivitySelectorViewModel.cs:175; ProjectScenarioHelper.cs:275,:300 | :48; src/Zametek.ViewModel.ProjectPlan/GanttChartManagement/GanttActivitySelectorViewModel.cs:175; ProjectScenarioHelper.cs:275,:300 |
| ganttChartShowHidden | boolean | false | show parts with IsHiddenFromCharts; new in v0.6.2 | :51; src/Zametek.Data.ProjectPlan/v0_6_2/Settings/ProjectScenarioDisplaySettingsModel.cs:55-57 | :51; src/Zametek.Data.ProjectPlan/v0_6_2/Settings/ProjectScenarioDisplaySettingsModel.cs:55-57 |
| resourceChartAllocationMode | enum {Resource, Cost, Billing, Effort, Activity} | Resource |  | :54; src/Zametek.Common.ProjectPlan/Other/AllocationMode.cs | :54; src/Zametek.Common.ProjectPlan/Other/AllocationMode.cs |
| resourceChartScheduleMode | enum {Combined, Scheduled, Unscheduled} | Combined |  | :56; src/Zametek.Common.ProjectPlan/Other/ScheduleMode.cs | :56; src/Zametek.Common.ProjectPlan/Other/ScheduleMode.cs |
| resourceChartDisplayStyle | enum {Slanted, Block} | Slanted |  | :58; src/Zametek.Common.ProjectPlan/Other/DisplayStyle.cs | :58; src/Zametek.Common.ProjectPlan/Other/DisplayStyle.cs |
| resourceChartShowToday / ShowMilestones / ShowHidden | boolean | false | ShowHidden new in v0.6.2 | :60-65 | :60-65 |
| earnedValueShowProjections / ShowToday / ShowMilestones / CombineResources / ScaleToOwnPlan | boolean | false |  | :68-76 | :68-76 |
| earnedValueShowResources | list<id of [[ENT-06 Resource\|ENT-06 Resource]]> | [] | resources shown in EV chart; remapped when resource ids change | :78; ProjectScenarioHelper.cs:412 | :78; ProjectScenarioHelper.cs:412 |
| Attribute | Type | Required | Default | Constraints | Source |
| *GraphLayout.nodes[].id | integer | no | 0 | vertex: activity id; arrow event: lowest non-dummy incoming activity id, 0 = Start, unanchored event = transient compiler id (not reliably restored) | src/Zametek.Common.ProjectPlan/Graphs/NodeLayoutModel.cs:3-10 |
| *GraphLayout.nodes[].x / .y | decimal (double) | no | 0 | layout space (control re-applies scaling/margin) | src/Zametek.Common.ProjectPlan/Graphs/NodeLayoutModel.cs:12-14; src/Zametek.Common.ProjectPlan/Graphs/GraphLayoutModel.cs:3-8 |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| belongs to project (Files list) | [[ENT-01 Project\|ENT-01 Project]] | 1 project : 0..* scenarios | owns | src/Zametek.Common.ProjectPlan/Projects/ProjectModel.cs:16 Files, :12 Current (loaded scenario); schema:75 |
| identified by / is content of node | [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] | 1 : 1 by NodeId | references | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioFileModel.cs:6; ProjectScenarioManagerViewModel.cs:1113-1116 |
| dependentActivities | [[ENT-04 Activity\|ENT-04 Activity]] | 1 : 0..* | owns | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:14 |
| resourceSettings.resources | [[ENT-06 Resource\|ENT-06 Resource]] | 1 : 0..* | owns | src/Zametek.Common.ProjectPlan/Settings/ResourceSettingsModel.cs:6 |
| workStreamSettings.workStreams | [[ENT-08 Work Stream\|ENT-08 Work Stream]] | 1 : 0..* | owns | src/Zametek.Common.ProjectPlan/Settings/WorkStreamSettingsModel.cs:6 |
| holidaySettings.holidays | [[ENT-09 Holiday\|ENT-09 Holiday]] | 1 : 0..* | owns | src/Zametek.Common.ProjectPlan/Settings/HolidaySettingsModel.cs:6 |
| graphSettings.activitySeverities | [[ENT-10 Activity Severity\|ENT-10 Activity Severity]] | 1 : 0..* (defaults fill empty) | owns | src/Zametek.Common.ProjectPlan/Settings/GraphSettingsModel.cs:6 |
| simulationSettings / simulationSummary | [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]] | 1 : 1 / 1 : 0..1 | owns | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:28,:31 |
| metrics / resourceMetrics | [[ENT-12 Metrics\|ENT-12 Metrics]] | 1 : 1 / 1 : 0..* | owns | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:24,:26 |
| displaySettings.ganttChartShowConnections | [[ENT-04 Activity\|ENT-04 Activity]] | 0..* ids | references | src/Zametek.Common.ProjectPlan/Settings/ProjectScenarioDisplaySettingsModel.cs:48 |
| displaySettings.earnedValueShowResources | [[ENT-06 Resource\|ENT-06 Resource]] | 0..* ids | references | src/Zametek.Common.ProjectPlan/Settings/ProjectScenarioDisplaySettingsModel.cs:78 |
| graph layout node ids | [[ENT-04 Activity\|ENT-04 Activity]] | 0..* ids | references | src/Zametek.Common.ProjectPlan/Graphs/NodeLayoutModel.cs:3-6 |
| new-scenario defaults from | [[ENT-13 App Settings\|ENT-13 App Settings]] | copied at create | references | ProjectScenarioHelper.cs:545-552; src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs:14-22 |
| copied into | [[ENT-14 Recovery Copy\|ENT-14 Recovery Copy]] | 0..* | references | ProjectScenarioManagerViewModel.cs:2604-2615; CoreViewModel.cs:1883-1891 |

## Invariants
- Scenario has no id of its own; NodeId = Id of a File node; one file per NodeId (dictionary) (ProjectScenarioFileModel.cs:6; ProjectScenarioManagerViewModel.cs:453).
- Exactly one scenario loaded into the core at a time; ScenarioId names no node from ResetProjectScenario until a load ends, so a half-load is never written over a scenario (CoreViewModel.cs:1500-1503, :1829; ProjectScenarioManagerViewModel.cs:2523-2527).
- effectiveProjectStart = first working day >= projectStart (or projectStart if none); always recomputed, never trusted from file; projectStart stays as the user gave it (CoreViewModel.cs:837-867; ProjectScenarioModel.cs:8-9).
- Activity times are working-day counts from effectiveProjectStart; any change of calendar (nonWorkingDayMode, holidays) or start recounts activity dates before compile (DisplaySettingsVM:120-130; CoreViewModel.cs:1094-1101, :851-867).
- On load: nonWorkingDayMode applied before activities; showDates/useClassicDates applied after (CoreViewModel.cs:1736-1782; import :1634-1648).
- graphSettings lists never empty after load/import: empty severities/edge/node formats replaced by defaults (ProjectScenarioHelper.cs:668-691, :643-663).
- Default format/severity lists are built fresh each read, so scenarios never share list instances (DefaultFormatCollections.cs:5-6; build clones settings CoreViewModel.cs:1919-1930).
- Stored metrics / resourceMetrics / simulationSummary are trusted on load (not recomputed over); file metrics without headcount keep compiled headcount; empty stored resourceMetrics keep compiled (CoreViewModel.cs:1802-1826).
- Limits (zpp/serve load, import): activities <= GraphLimits.MaximumActivityCount, active resources <= MaximumResourceCount (0 if areDisabled), work streams <= MaximumWorkStreamCount, holidays <= 1000 (PlanCheck.cs:493-513).
- projectStart required and day in 1900-01-01..2999-12-31 for zpp/serve; activity constraint dates not further than GraphLimits.MaximumTimeValue days from start (PlanCheck.cs:168-211; PlanDateCheck.cs:17-36).
- defaultUnitCost, defaultUnitBilling >= 0 (UI) (ResourceSettingsManagerViewModel.cs:608-611, :627-630).
- Build writes dependency lists sorted by id (ProjectScenarioHelper.cs:693-699; CoreViewModel.cs:1934).
- Activity/resource id renumbering remaps ids in activities, trackers, ganttChartShowConnections, earnedValueShowResources and graph layouts consistently (ProjectScenarioHelper.cs:173-307, :323+).

## Lifecycle
- No explicit state enum. Runtime flags: loaded / not loaded (node.IsLoaded), IsProjectScenarioUpdated (unsaved edits), HasStaleOutputs (outputs no longer match plan, e.g. compile timeout) (ProjectScenarioManagerViewModel.cs:981; CoreViewModel.cs:1686-1690, :1832-1839).
- Created: new project -> one empty scenario named Label_BaseNode ("Base", src/Zametek.Resource.ProjectPlan/Labels.resx:819-820) under Root (ResetProject ProjectScenarioManagerViewModel.cs:2309-2366; also when an opened file has no nodes :2394-2398); new scenario in tree via CreateEmptyProjectScenarioFile (UC25) (:1090-1124 + ProjectScenarioHelper.CreateEmptyProjectScenario :528-556); copy/paste of node clones scenario (UC25, :1523-1591); import of MS Project / xlsx replaces the loaded scenario content (UC03, CoreViewModel.cs:1596-1701, ProjectScenarioManagerViewModel.cs:2460-2477); file open (UC01) loads Files into lookup.
- Loaded / switched: ProcessProjectScenario, the single funnel for every switch (UC26, UC01, UC05) (CoreViewModel.cs:1703-1862); before switching, current scenario is written back via BuildProject (ProjectScenarioManagerViewModel.cs:954). Failed load restores previous (:1001-1029).
- Changed: UC06 (projectStart, today), UC07-09 (activities), UC10/UC12 (resources, resource settings), UC11 (work streams), UC13 (holidays, nonWorkingDayMode), UC14 (severities), UC15 (compile -> metrics), UC16-19 (display settings, layouts), UC21 (simulation), UC23-24 (trackers). Each setter marks IsProjectScenarioUpdated and most request compile (CoreViewModel.cs:1000-1104).
- Persisted: BuildProjectScenario -> ProjectScenarioFileModel on save (UC02) and on scenario switch (ProjectScenarioManagerViewModel.cs:2513-2568; CoreViewModel.cs:1864-1937); recovery copy (UC05) via BuildProjectScenarioCopy.
- Removed: remove node (UC25) removes its file; if loaded, most recently modified remaining scenario loads, else a new blank one (ProjectScenarioManagerViewModel.cs:1305-1345); cut+paste moves (clone then remove source, :1596-1611).
- Reset: ResetProjectScenario clears activities, settings back to defaults, metrics, simulation, compilation, graphs and layouts (CoreViewModel.cs:1489-1534; ClearSettings :1462-1481).

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC01 Open Project File\|UC01]] | Files[] read; older versions upgraded by VersionMapper; Current scenario loaded via ProcessProjectScenario |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | Files[] read; older versions upgraded by VersionMapper; Current scenario loaded via ProcessProjectScenario |
| [[UC02 Save Project File\|UC02]] | BuildProjectScenario writes the loaded scenario back into Files (v0.6.2) |
| [[UC03 Import Project Scenario\|UC03]] | ProjectScenarioImportModel -> ProcessProjectScenarioImport: replaces content, import lists override defaults |
| [[SI03.02.MicrosoftProjectImport\|SI03.02]] | ProjectScenarioImportModel -> ProcessProjectScenarioImport: replaces content, import lists override defaults |
| [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] | ProjectScenarioImportModel -> ProcessProjectScenarioImport: replaces content, import lists override defaults |
| [[UC04 Export Project Scenario to Excel\|UC04]] | XlsxScenarioFileExporter writes ProjectStart, Today, ResourceSettings (incl. AreDisabled) etc. (src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileExporter.cs:17-25, :323-386) |
| [[UC05 Recover Unsaved Work\|UC05]] | BuildProjectScenarioCopy into recovery copy |
| [[SI03.07.RecoveryCopies\|SI03.07]] | BuildProjectScenarioCopy into recovery copy |
| [[UC06 Set Project Start and Today\|UC06]] | projectStart (requested) / today; effective start shown as WorkStart (src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:887-910) |
| [[UC07 Maintain Activities\|UC07]] | edit owned activities, resources (incl. default unit cost/billing, disable), work streams |
| [[UC12 Assign Resources and Work Streams\|UC12]] | edit owned activities, resources (incl. default unit cost/billing, disable), work streams |
| [[UC13 Maintain Holidays and Working Days\|UC13]] | holidays + nonWorkingDayMode |
| [[UC14 Configure Activity Severities\|UC14]] | graphSettings.activitySeverities |
| [[UC15 Compile Schedule\|UC15]] | compile the scenario -> graphCompilation, metrics; zpp/serve check scenario first (PlanCheck) and select scenario by id/name (src/Zametek.Engine.ProjectPlan/JobRunner.cs:278) |
| [[UC28 Compile Project from Command Line\|UC28]] | compile the scenario -> graphCompilation, metrics; zpp/serve check scenario first (PlanCheck) and select scenario by id/name (src/Zametek.Engine.ProjectPlan/JobRunner.cs:278) |
| [[SI02.01.CompileCommand\|SI02.01]] | compile the scenario -> graphCompilation, metrics; zpp/serve check scenario first (PlanCheck) and select scenario by id/name (src/Zametek.Engine.ProjectPlan/JobRunner.cs:278) |
| [[SI01.01.CompileProject\|SI01.01]] | compile the scenario -> graphCompilation, metrics; zpp/serve check scenario first (PlanCheck) and select scenario by id/name (src/Zametek.Engine.ProjectPlan/JobRunner.cs:278) |
| [[UC16 Review Gantt Chart\|UC16]] | Gantt / resource / EV chart display settings |
| [[UC18 Review Earned Value Chart\|UC18]] | Gantt / resource / EV chart display settings |
| [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] | arrow/vertex show names, edge routing, graph layouts; graph formats |
| [[UC20 Review Project and Resource Metrics\|UC20]] | metrics, resourceMetrics |
| [[UC21 Run Monte Carlo Simulation\|UC21]] | simulationSettings / simulationSummary |
| [[UC30 Simulate from Command Line\|UC30]] | simulationSettings / simulationSummary |
| [[SI02.05.SimulateCommand\|SI02.05]] | simulationSettings / simulationSummary |
| [[UC25 Organise Scenarios\|UC25]] | create/copy/paste/remove scenario with its node |
| [[UC26 Switch Active Scenario\|UC26]] | write back current, ProcessProjectScenario for selected |
| [[UC27 Compare Tracked Scenarios\|UC27]] | stored metrics of each tracked scenario used |
| [[SI01.02.ListScenarios\|SI01.02]] | File nodes listed (scenario identity) |
| [[SI02.03.ListScenariosCommand\|SI02.03]] | File nodes listed (scenario identity) |

## Notes
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectScenarioFileModel.cs` `ProjectScenarioFileModel (NodeId + Scenario)`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectScenarioModel.cs` `ProjectScenarioModel`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Settings/ProjectScenarioDisplaySettingsModel.cs` `ProjectScenarioDisplaySettingsModel`
- Implementation: `src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs` ProjectScenarioModel; live state `src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs` CoreViewModel.
- Doc note: none conflicting found. docs/PROJECT-FILE.md:13 (missing/empty GraphSettings get default lists) matches ProjectScenarioHelper.cs:668-691; docs/PROJECT-FILE.md:82 (EffectiveProjectStart, Metrics, ResourceMetrics calculated) — note code keeps stored Metrics/ResourceMetrics after load rather than the compiled ones (CoreViewModel.cs:1802-1821); docs/PROJECT-FILE.md:86 states the same ("trusted"/stale), so consistent.
- Doc note: docs/PROJECT-FILE.md:172 says a scenario that does not give NonWorkingDayMode has None; code: type default None (src/Zametek.Common.ProjectPlan/Settings/ProjectScenarioDisplaySettingsModel.cs:10), but a NEW scenario in the app takes AppSettings.DefaultNonWorkingDayMode (ProjectScenarioHelper.cs:549). Consistent for files.
- Type default vs new-scenario default differ for resourceSettings.defaultUnitCost/Billing (0 vs 1.0) and holidays ([] vs 3 defaults): a file that omits them loads 0 / [] (ProcessProjectScenario assigns as-is, CoreViewModel.cs:1751-1757); only GraphSettings is completed with defaults.
- GraphCompilationModel exists in Common but is not part of ProjectScenarioModel; mapper sets CyclomaticComplexity and Duration to 0 (src/Zametek.ViewModel.ProjectPlan/ProjectPlanMapper.cs:331-332). Older storage versions (v0_2_1..v0_4_x) had GraphCompilationModel (src/Zametek.Data.ProjectPlan/VersionMapper.cs:167-536) - not in v0.6.2 scenario.
- hideCost/hideBilling setters do not set IsProjectScenarioUpdated (DisplaySettingsVM:135-160), unlike all other display switches.
