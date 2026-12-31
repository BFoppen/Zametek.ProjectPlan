# Persistent and exchanged formats

Which entities and attributes each format holds. The **latest** version is the import contract for a rebuild.

## .zpp project file ([[SI03.01.ProjectFileZpp|SI03.01]])

- Latest written version: **v0.6.2 (src/Zametek.Data.ProjectPlan/Versions.cs:22:ProjectLatest; src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectModel.cs:6:Version)**
- Versions read: 16: `0.1.0`, `v0.1.0` .. `v0.6.2` (src/Zametek.Data.ProjectPlan/Versions.cs:5-20)
- Structure: Top level (v0.6.2, src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectModel.cs:4): `Version`, `Id`, `Root`, `Current`, `Nodes[]`, `Files[]` (`NodeId` + `Scenario`), `Tags[]`, `DisplaySettings`. JSON via Newtonsoft; nulls ignored on read, not written; always saved as v0.6.2 (SI03.01 Save; src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileSave.cs:11:SaveProjectFileAsync).

| Format element | Entity / attribute | Read | Write | Notes |
|---|---|---|---|---|
| `Version` | [[ENT-01 Project\|ENT-01 Project]].version | yes | yes | getter-only, const v0.6.2 (ProjectModel.cs:6) |
| `Id` | [[ENT-01 Project\|ENT-01 Project]].id | yes | yes | Guid (ProjectModel.cs:8) |
| `Root` | [[ENT-01 Project\|ENT-01 Project]].root -> [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] | yes | yes | Guid (ProjectModel.cs:10) |
| `Current` | [[ENT-01 Project\|ENT-01 Project]].current -> [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] | yes | yes | Guid; no match -> last node's scenario (SI03.01 Structure) (ProjectModel.cs:12) |
| `Nodes[]` | [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] (id, parentId, nodeType, name, createdOn, modifiedOn, isTracked) | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_0/Projects/ProjectScenarioNodeModel.cs:6-20; NodeType 0 scenario, 1 folder |
| `Tags[]` | [[ENT-02 Scenario Node\|ENT-02 Scenario Node]].tags (nodeId, label) | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_0/Projects/ProjectScenarioTagModel.cs:4-8 |
| `DisplaySettings` | [[ENT-01 Project\|ENT-01 Project]].displaySettings (scenario sort, scenario chart axes / curve fit) | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_1/Settings/ProjectDisplaySettingsModel.cs:6-34 |
| `Files[].NodeId` | [[ENT-03 Scenario\|ENT-03 Scenario]].id (= [[ENT-02 Scenario Node\|ENT-02 Scenario Node]].id) | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectScenarioFileModel.cs:6 |
| `Scenario.ProjectStart`, `EffectiveProjectStart`, `Today` | [[ENT-03 Scenario\|ENT-03 Scenario]].projectStart / effectiveProjectStart / today | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectScenarioModel.cs:9,12,14 |
| `Scenario.DependentActivities[].Activity` | [[ENT-04 Activity\|ENT-04 Activity]] (all attributes) + `Trackers[]` = [[ENT-05 Activity Tracker\|ENT-05 Activity Tracker]] | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_2/Activities/ActivityModel.cs:6-70; tracker src/Zametek.Data.ProjectPlan/v0_4_0/Activities/ActivityTrackerModel.cs:4-10 |
| `Scenario.DependentActivities[].Dependencies / PlanningDependencies / ResourceDependencies / Successors` | [[ENT-04 Activity\|ENT-04 Activity]].dependencies etc. (id lists) | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_2/Dependencies/DependentActivityModel.cs:8-14; resource deps / successors are compiled |
| `Scenario.GraphSettings.ActivitySeverities[]` | [[ENT-10 Activity Severity\|ENT-10 Activity Severity]] (slackLimit, criticalityWeight, fibonacciWeight, colorFormat) | yes | yes | src/Zametek.Data.ProjectPlan/v0_3_0/Settings/ActivitySeverityModel.cs:4-12; also `EdgeTypeFormats`, `NodeTypeFormats` (src/Zametek.Data.ProjectPlan/v0_5_0/Settings/GraphSettingsModel.cs:8,10) |
| `Scenario.ResourceSettings` | [[ENT-03 Scenario\|ENT-03 Scenario]].defaultUnitCost / defaultUnitBilling / resourcesDisabled | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_2/Settings/ResourceSettingsModel.cs:9-13 |
| `Scenario.ResourceSettings.Resources[]` | [[ENT-06 Resource\|ENT-06 Resource]] (all attributes) + `Trackers[]` = [[ENT-07 Resource Tracker\|ENT-07 Resource Tracker]] | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_2/Resources/ResourceModel.cs:8-43; tracker src/Zametek.Data.ProjectPlan/v0_4_0/Resources/ResourceTrackerModel.cs:4-10, ResourceActivityTrackerModel.cs:4-12 |
| `Scenario.WorkStreamSettings.WorkStreams[]` | [[ENT-08 Work Stream\|ENT-08 Work Stream]] | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_2/Settings/WorkStreamModel.cs:5-18 |
| `Scenario.HolidaySettings.Holidays[]` | [[ENT-09 Holiday\|ENT-09 Holiday]] | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_0/Holidays/HolidayModel.cs:4-14 |
| `Scenario.Metrics`, `ResourceMetrics[]` | [[ENT-12 Metrics\|ENT-12 Metrics]] | yes | yes | derived, stored; src/Zametek.Data.ProjectPlan/v0_6_2/Metrics/MetricsModel.cs:5-19, src/Zametek.Data.ProjectPlan/v0_6_1/Metrics/ResourceMetricsModel.cs:4-18 |
| `Scenario.SimulationSettings` | [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]].settings | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_2/Simulation/SimulationSettingsModel.cs:9-24 (defaults 5000, BetaPert, 4.0, 1, true) |
| `Scenario.SimulationSummary` | [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]].result (nullable) | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_2/Simulation/SimulationSummaryModel.cs:12-112; ProjectScenarioModel.cs:32 |
| `Scenario.DisplaySettings` | [[ENT-03 Scenario\|ENT-03 Scenario]].displaySettings | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_2/Settings/ProjectScenarioDisplaySettingsModel.cs:7-87 |
| `Scenario.ArrowGraphLayout`, `VertexGraphLayout` | [[ENT-03 Scenario\|ENT-03 Scenario]].graphLayouts (node id, x, y) | yes | yes | src/Zametek.Data.ProjectPlan/v0_6_1/Graphs/GraphLayoutModel.cs:6, NodeLayoutModel.cs:6-10 |


## Excel scenario workbook (.xlsx) ([[SI03.03.ExcelScenarioWorkbook|SI03.03]])

- Latest written version: **no version stamp (SI03.03 Structure)**
- Versions read: any, by sheet name + column title (src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:12-21)
- Structure: -

| Format element | Entity / attribute | Read | Write | Notes |
|---|---|---|---|---|
| `General`: ProjectStart, Today | [[ENT-03 Scenario\|ENT-03 Scenario]].projectStart / today | yes | yes | Importer.cs:29-32, 600-623; ProjectStart required (outOfRange) |
| `Display Settings`: ShowDates, UseClassicDates, NonWorkingDayMode, HideCost, HideBilling | [[ENT-03 Scenario\|ENT-03 Scenario]].displaySettings (5 of them) | yes | yes | Importer.cs:42-48, 634-642; other display settings not in workbook |
| `Resource Settings`: DefaultUnitCost, DefaultUnitBilling, AreDisabled | [[ENT-03 Scenario\|ENT-03 Scenario]] resource defaults | yes | yes | Importer.cs:35-39, 651-657 |
| `Activities`: Id, DisplayOrder, Name, TargetWorkStreams, TargetResources, TargetResourceOperator, HasNoCost/Billing/Effort/Risk, IsHiddenFromCharts, Duration, Most likely / Optimistic / Pessimistic duration, MinimumFreeSlack, MinimumEarliestStart(Time/DateTime), MaximumLatestFinish(Time/DateTime), OverrideColor, ColorFormat, Notes, Dependencies, PlanningDependencies | [[ENT-04 Activity\|ENT-04 Activity]] input attributes + dependencies | yes | yes | Importer.cs:51-78, 197-246; Id required, duplicate -> duplicateId |
| `Activities`: AllocatedToResources, ExpectedDuration, StandardDeviation, FreeSlack, TotalSlack, Earliest/Latest Start/Finish time, ResourceDependencies, Successors | [[ENT-04 Activity\|ENT-04 Activity]] compiled values | no | yes | Exporter.cs:65-108; ExpectedDuration / StandardDeviation computed (Exporter.cs:43-60), ignored on import |
| `Resources`: Id, Name, Notes, IsExplicitTarget, IsInactive, IsHiddenFromCharts, ActivityAllocationType, InterActivityAllocationType, InterActivityPhases, UnitCost, UnitBilling, FixedCost, FixedBilling, DisplayOrder, AllocationOrder, ColorFormat | [[ENT-06 Resource\|ENT-06 Resource]] | yes | yes | Importer.cs:81-98, 281-300 (16 columns) |
| `Activity Severities`: SlackLimit, CriticalityWeight, FibonacciWeight, ColorFormat | [[ENT-10 Activity Severity\|ENT-10 Activity Severity]] | yes | yes | Importer.cs:101-106, 327-330 |
| `Work Streams`: Id, Name, IsPhase, IsHiddenFromCharts, DisplayOrder, ColorFormat | [[ENT-08 Work Stream\|ENT-08 Work Stream]] | yes | yes | Importer.cs:109-116, 353-362 |
| `Non-Working Days`: Id, Name, StartDateTime, RecurrencePattern, Notes | [[ENT-09 Holiday\|ENT-09 Holiday]] | yes | yes | Importer.cs:119-125, 392-417; bad rule -> notAllowed |
| `Activity Tracker`: Id + one column per time (by position, first = time 0) | [[ENT-05 Activity Tracker\|ENT-05 Activity Tracker]] (activityId, time, percentageComplete) | yes | yes | Importer.cs:128-133, 470-505 |
| `Resource Tracker (<resourceId>)`: Id (= activity id) + time columns | [[ENT-07 Resource Tracker\|ENT-07 Resource Tracker]] (resourceId, time, activityId, percentageWorked) | yes | yes | one sheet per resource; Importer.cs:514-548; Exporter.cs:632 |
| `Resource Chart (Activity / Cost / Effort)`, `Earned-Value Chart (Plan / Effort / Progress)` | [[ENT-12 Metrics\|ENT-12 Metrics]]-like chart series (derived) | no | yes | Exporter.cs:920-964 |
| `Simulation Settings`: Iterations, Distribution, ModifiedBetaShape, Seed, UseRandomSeed, TargetFinishTime | [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]].settings | yes | yes | src/Zametek.ViewModel.ProjectPlan/Simulation/XlsxSimulationSheets.cs:43-48, 387-402; only when the scenario has a simulation (SI03.03) |
| `Simulation Statistics` / `Percentiles` / `Histogram` / `Paths` / `Criticalities` | [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]].result (summary, percentiles, bins, paths, activity criticality) | yes | yes | XlsxSimulationSheets.cs:53-105, 143-211, 410-493 |
| `Simulation Iterations` | [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]] per-iteration rows | no | yes | XlsxSimulationSheets.cs:254 |
| `Not in workbook` | [[ENT-01 Project\|ENT-01 Project]], [[ENT-02 Scenario Node\|ENT-02 Scenario Node]], [[ENT-03 Scenario\|ENT-03 Scenario]] tags / name, graph layouts, other display settings, [[ENT-12 Metrics\|ENT-12 Metrics]] metrics, TargetFinishDateTime | - | - | importer builds `ProjectScenarioImportModel` (Importer.cs:606-679) |


## MS Project (.mpp / .xml) - read only ([[SI03.02.MicrosoftProjectImport|SI03.02]])

- Latest written version: **-**
- Versions read: any MPXJ reads (src/Zametek.ViewModel.ProjectPlan/Files/MicrosoftProjectFileImporter.cs:156:UniversalProjectReader)
- Structure: Top level: MPXJ `ProjectFile` (properties, resources, tasks with predecessors) read by `UniversalProjectReader` from an in-memory copy (src/Zametek.ViewModel.ProjectPlan/Files/MicrosoftProjectFileImporter.cs:146-158). Result = new ENT-03 (`ProjectScenarioImportModel`, :262-275).

| Format element | Entity / attribute | Read | Write | Notes |
|---|---|---|---|---|
| `ProjectProperties.StartDate` | [[ENT-03 Scenario\|ENT-03 Scenario]].projectStart | yes | no | missing -> local now (:159) |
| `(none)` | [[ENT-03 Scenario\|ENT-03 Scenario]].today | - | - | local today (:265) |
| `Resource.ID` | [[ENT-06 Resource\|ENT-06 Resource]].id, displayOrder | yes | no | ID 0 skipped (:17, :170, :181) |
| `Resource.Name` | [[ENT-06 Resource\|ENT-06 Resource]].name | yes | no | :180; IsExplicitTarget true, IsInactive false, preset colour (:178-182) |
| `Task.ID` | [[ENT-04 Activity\|ENT-04 Activity]].id | yes | no | ID 0 / null skipped (:15, :81) |
| `Task.Name` | [[ENT-04 Activity\|ENT-04 Activity]].name | yes | no | :132 |
| `Task.Duration` | [[ENT-04 Activity\|ENT-04 Activity]].duration | yes | no | working days, rounded up (:59-74, :87); summary task -> 0 (:245) |
| `Task.ConstraintType StartNoEarlierThan + ConstraintDate` | [[ENT-04 Activity\|ENT-04 Activity]].minimumEarliestStartDateTime | yes | no | with project start offset (:90-97) |
| `Task.ResourceAssignments[].Resource.ID` | [[ENT-04 Activity\|ENT-04 Activity]].targetResources | yes | no | :101-104 |
| `Task.Predecessors[].PredecessorTask.ID` | [[ENT-04 Activity\|ENT-04 Activity]] dependencies | yes | no | all finish-to-start; summary parent / predecessor expanded to descendants (:112-137, :199-246) |
| `(settings)` | [[ENT-03 Scenario\|ENT-03 Scenario]].displaySettings (5) | - | - | from ENT-13 defaults, not from file (:256-275) |
| `Lags, other link / constraint types, calendars, costs, work, % complete, notes` | - | no | no | dropped (SI03.02 Dropped) |


## App settings files (desktop only) ([[SI03.08.AppSettingsFiles|SI03.08]])

- Latest written version: **v0.6.1 (src/Zametek.Data.ProjectPlan/Versions.cs:23:AppSettingsLatest); DockLayout.json, DataGridLayout.json: unversioned**
- Versions read: v0.3.0, v0.4.1, v0.4.4, v0.6.0, v0.6.1 (src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:77-104); DockLayout.json, DataGridLayout.json: same
- Structure: -

| Format element | Entity / attribute | Read | Write | Notes |
|---|---|---|---|---|
| `Version` | [[ENT-13 App Settings\|ENT-13 App Settings]].version | yes | yes | const v0.6.1 (AppSettingsModel.cs:8) |
| `ProjectDirectory` | [[ENT-13 App Settings\|ENT-13 App Settings]].projectDirectory | yes | yes | default "" (:10) |
| `DefaultShowDates`, `DefaultUseClassicDates`, `DefaultNonWorkingDayMode`, `DefaultHideCost`, `DefaultHideBilling` | [[ENT-13 App Settings\|ENT-13 App Settings]] display defaults | yes | yes | default false / enum default (:12-20); seed ENT-03.displaySettings of new / imported scenarios (MicrosoftProjectFileImporter.cs:256-260) |
| `SelectedTheme` | [[ENT-13 App Settings\|ENT-13 App Settings]].selectedTheme | yes | yes | default "" (:22) |
| `MaxRecentProjectFilePaths` | [[ENT-13 App Settings\|ENT-13 App Settings]].maxRecentProjectFilePaths | yes | yes | default 10 (:24) |
| `RecentProjectFilePaths` | [[ENT-13 App Settings\|ENT-13 App Settings]].recentProjectFilePaths | yes | yes | list<string> (:26) |
| `CompilationTimeoutMilliseconds` | [[ENT-13 App Settings\|ENT-13 App Settings]].compilationTimeoutMilliseconds | yes | yes | default 5000 (:28) |
| `KeepRecoveryCopy` | [[ENT-13 App Settings\|ENT-13 App Settings]].keepRecoveryCopy | yes | yes | default true (:30); switches SI03.07 |
| `MainWindowPlacement` (X, Y, Width, Height, IsMaximized) | [[ENT-13 App Settings\|ENT-13 App Settings]].mainWindowPlacement | yes | yes | nullable; src/Zametek.Data.ProjectPlan/v0_6_1/Settings/WindowPlacementModel.cs:4-14; written on window close |
| `DockLayout.json` (raw Dock serializer JSON) | [[ENT-13 App Settings\|ENT-13 App Settings]].dockLayout (opaque string) | yes | yes | Desktop/Miscellaneous/SettingService.cs:58-62, 95-102; only on Save Layout |
| `DataGridLayout.json` `[]{Name, Columns[]{Name, PositionIndex, DisplayIndex, PixelWidth}}` | [[ENT-13 App Settings\|ENT-13 App Settings]].dataGridLayouts | yes | yes | src/Zametek.Common.ProjectPlan/Settings/DataGridModel.cs:4-8, DataGridColumnModel.cs:4-12; SettingService.cs:65-85, 107-114 |


## Recovery copies ([[SI03.07.RecoveryCopies|SI03.07]])

- Latest written version: **zpp v0.6.2; info unversioned**
- Versions read: same
- Structure: -

| Format element | Entity / attribute | Read | Write | Notes |
|---|---|---|---|---|
| `<id>.zpp` | [[ENT-14 Recovery Copy\|ENT-14 Recovery Copy]].copy = full [[ENT-01 Project\|ENT-01 Project]] (same format as SI03.01, v0.6.2) | yes | yes | RecoveryStore.cs:32, 69-83:WriteCopyAsync; opened like a `.zpp` |
| `<id>.json` `ProjectFile` | [[ENT-14 Recovery Copy\|ENT-14 Recovery Copy]].projectFile | yes | yes | RecoveryStore.cs:209, 243; src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs:14 |
| `<id>.json` `Title` | [[ENT-14 Recovery Copy\|ENT-14 Recovery Copy]].title | yes | yes | RecoveryStore.cs:210, 244; RecoveryCopyModel.cs:17 |
| `<id>.json` `WrittenAt` | [[ENT-14 Recovery Copy\|ENT-14 Recovery Copy]].writtenAt | yes | yes | ISO "o" (RecoveryStore.cs:211); bad / missing -> copy file last write time UTC (:226, 246-248) |
| `<id>.json` `Reason` | [[ENT-14 Recovery Copy\|ENT-14 Recovery Copy]].reason | yes | yes | `interval` / `error` / `opened` (RecoveryCopyModel.cs:28-37) |
| `(file name)` | [[ENT-14 Recovery Copy\|ENT-14 Recovery Copy]].filename | derived | - | RecoveryCopyModel.cs:11; not in json |
| `<id>.lock` | [[ENT-14 Recovery Copy\|ENT-14 Recovery Copy]] session liveness | probed | yes | held `FileShare.None`, DeleteOnClose (RecoveryStore.cs:38-52, 192); not held -> left copy (:110-133) |


## Export-only formats (write only) ([[SI03.04.ChartAndGraphExport|SI03.04]])

- Latest written version: **-**
- Versions read: -
- Structure: one file per export; nothing is read back

| Format element | Entity / attribute | Read | Write | Notes |
|---|---|---|---|---|
| `Charts / graphs` | [[ENT-03 Scenario\|ENT-03 Scenario]] | no | yes | (SI03.04) Gantt, resource, earned-value, scenario charts + arrow / vertex graph as jpeg/png/bmp/webp/svg/pdf/graphml/dot; data from ENT-03/04/06/08/12 compiled schedule; W only. |
| `Data CSV` | [[ENT-04 Activity\|ENT-04 Activity]], [[ENT-06 Resource\|ENT-06 Resource]], [[ENT-12 Metrics\|ENT-12 Metrics]], [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] | no | yes | (SI03.05) `*-schedule.csv`, `*-resources.csv`, `*-earned-value.csv`, `*-scenario-*.csv` (RFC 4180, invariant, UTF-8 BOM); ENT-04 schedule, ENT-06 allocations, ENT-12 / tracked ENT-02 metrics; W only. |
| `Simulation` | [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]].result | no | yes | (SI03.06) five `*-simulation-*.csv` + `*-simulation.xlsx` (sheets as SI03.03 simulation sheets); ENT-11.result; W only. |
| `import problems CSV` | - | no | yes | (SI03.03) see SI03.03 section; W only. |

