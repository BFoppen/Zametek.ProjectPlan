---
id: CMP-08
name: Contract
kind: library
path: src/Zametek.Contract.ProjectPlan
---
# CMP-08 Contract

Overview: [[COMPONENTS]].

## Responsibility
Interfaces only: view-model contracts per dock/manager and service contracts (file open/save/import/export, compilation, metrics, scheduling, settings, recovery, dialogs, UI dispatch, date calculation). Lets View/Shell/hosts bind to ViewModel without concrete types.

## Parts
| Part | Responsibility | Serves |
|---|---|---|
| (root) | ICoreViewModel, IMainViewModel, display-settings VMs, subscription/mute lifecycle, recent-file menu item, IScottPlotViewModel | [[ENT-01 Project\|ENT-01]], [[ENT-13 App Settings\|ENT-13]] |
| ActivityManagement/ | Activities manager, activity edit, managed activity, dependent activity, trackers, resource selector | [[ENT-04 Activity\|ENT-04]], [[ENT-05 Activity Tracker\|ENT-05]] |
| ArrowGraphManagement/ | IArrowGraphManagerViewModel | [[ENT-03 Scenario\|ENT-03]] |
| EarnedValueChartManagement/ | IEarnedValueChartManagerViewModel | [[ENT-12 Metrics\|ENT-12]] |
| GanttChartManagement/ | Gantt manager, activity selector | [[ENT-04 Activity\|ENT-04]] |
| GraphSettingsManagement/ | Graph settings manager, managed severity | [[ENT-10 Activity Severity\|ENT-10]] |
| HolidaySettingsManagement/ | Holiday settings manager, holiday edit, managed holiday | [[ENT-09 Holiday\|ENT-09]] |
| MetricManagement/ | IMetricManagerViewModel | [[ENT-12 Metrics\|ENT-12]] |
| Miscellaneous/ | Service contracts: file IO, import/export, compile, schedule, metrics, settings, recovery, dialogs, dispatcher, date calc, data-grid layout/scroll | [[ENT-01 Project\|ENT-01]], [[ENT-13 App Settings\|ENT-13]], [[ENT-14 Recovery Copy\|ENT-14]] |
| OutputManagement/ | IOutputManagerViewModel | - |
| ProjectScenarioManagement/ | Scenario manager, managed node, node name, add/remove tag | [[ENT-02 Scenario Node\|ENT-02]], [[ENT-03 Scenario\|ENT-03]] |
| ResourceChartManagement/ | IResourceChartManagerViewModel | [[ENT-06 Resource\|ENT-06]] |
| ResourceMetricManagement/ | IResourceMetricManagerViewModel | [[ENT-12 Metrics\|ENT-12]] |
| ResourceSettingsManagement/ | Resource settings manager, managed resource, resource edit, tracker set, activity selector | [[ENT-06 Resource\|ENT-06]], [[ENT-07 Resource Tracker\|ENT-07]] |
| ScenarioChartManagement/ | IScenarioChartManagerViewModel | [[ENT-12 Metrics\|ENT-12]] |
| SimulationChartManagement/ | ISimulationChartManagerViewModel | [[ENT-11 Simulation Settings and Result\|ENT-11]] |
| SimulationManagement/ | ISimulationManagerViewModel | [[ENT-11 Simulation Settings and Result\|ENT-11]] |
| SimulationMetricManagement/ | ISimulationMetricManagerViewModel | [[ENT-11 Simulation Settings and Result\|ENT-11]] |
| TrackingManagement/ | Tracking, effort/progress tracking, timesheet rows/cells/day totals | [[ENT-05 Activity Tracker\|ENT-05]], [[ENT-07 Resource Tracker\|ENT-07]] |
| VertexGraphManagement/ | IVertexGraphManagerViewModel | [[ENT-03 Scenario\|ENT-03]] |
| WorkStreamSettingsManagement/ | Work stream settings manager, edit, managed, selector | [[ENT-08 Work Stream\|ENT-08]] |

## Dependencies
- Components: [[CMP-07 Common|CMP-07 Common]]
- External: -

## Public interface
- ICoreViewModel: shared plan state (project, scenarios, compile)
- IMainViewModel: main window
- ISettingService: app/project settings
- IProjectFileOpen / IProjectFileSave: .zpp file IO
- IProjectScenarioFileImport / IProjectScenarioFileExport, IXlsxScenarioFileImporter / IXlsxScenarioFileExporter, IMicrosoftProjectFileImporter: import/export
- IGraphCompilationService, IResourceSchedulingService, IMetricCalculationService: engine calls
- IDateTimeCalculator: working-day dates
- IProjectRecovery / IRecoveryStore: recovery copies
- IDialogService, IUIDispatcher, IFileFilter: platform UI
- IStartSubscriptions / IKillSubscriptions, IMuteEdits: lifecycle
- I*ManagerViewModel: one per dock (activities, Gantt, arrow/vertex graph, resource chart, EV chart, scenario chart, simulation, metrics, tracking, settings)

## Serves
- Entities: [[ENT-01 Project|ENT-01]], [[ENT-04 Activity|ENT-04]], [[ENT-10 Activity Severity|ENT-10]], [[ENT-13 App Settings|ENT-13]], [[ENT-14 Recovery Copy|ENT-14]]

## Tests
-

## Source
- `src/Zametek.Contract.ProjectPlan/Zametek.Contract.ProjectPlan.csproj:11:ProjectReference`
- `src/Zametek.Contract.ProjectPlan/ICoreViewModel.cs:7:ICoreViewModel`
- `src/Zametek.Contract.ProjectPlan/IMainViewModel.cs:6:IMainViewModel`
- `src/Zametek.Contract.ProjectPlan/IStartSubs.cs:24:IStartSubscriptions`
- `src/Zametek.Contract.ProjectPlan/Miscellaneous/ISettingService.cs:5:ISettingService`
- `src/Zametek.Contract.ProjectPlan/Miscellaneous/IRecoveryStore.cs:9:IRecoveryStore`
- `src/Zametek.Contract.ProjectPlan/Miscellaneous/IProjectRecovery.cs:9:IProjectRecovery`
- `src/Zametek.Contract.ProjectPlan/Miscellaneous/IGraphCompilationService.cs:11`
- `src/Zametek.Contract.ProjectPlan/Miscellaneous/IDialogService.cs:3`
- `src/Zametek.Contract.ProjectPlan/ActivityManagement/IManagedActivityViewModel.cs`
- `src/Zametek.Contract.ProjectPlan/ActivityManagement/IDependentActivity.cs`
- `src/Zametek.Contract.ProjectPlan/GraphSettingsManagement/IManagedActivitySeverityViewModel.cs`

## Notes
- Doc note: .opencode/output/functional/INVENTORY.md says "Contracts / DTOs / interfaces"; code has interfaces only, DTOs live in Common.
