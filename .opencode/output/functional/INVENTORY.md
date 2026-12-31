# Functional Documentation Inventory
Status: APPROVED
Generated: 2026-12-27

## Project Profile

| Setting | Value |
|---------|-------|
| output_dir | `.opencode/output/functional` |
| language | English |
| stack | C# / .NET, Avalonia, ReactiveUI, DynamicData, ScottPlot, MPXJ.Net, ASP.NET Core (Kestrel) |
| code roots | `src/`, `test/` |

### Layout
| Folder | Role |
|--------|------|
| `src/Zametek.Contract.ProjectPlan` | Contracts / DTOs / interfaces |
| `src/Zametek.Data.ProjectPlan` | .zpp data model, versions + converters |
| `src/Zametek.Engine.ProjectPlan` | Scheduling engine, `JobRunner` |
| `src/Zametek.ViewModel.ProjectPlan` | View models (`*Management/`, `Core/`, `Files/`, `Xlsx/`, `Simulation/`, `Recovery/`) |
| `src/Zametek.View.ProjectPlan` | Avalonia views, `MainView.axaml` menu |
| `src/Zametek.Shell.ProjectPlan` | Dock layout (`DockFactory`) |
| `src/Zametek.ProjectPlan.Desktop` / `.Browser` | Desktop and (experimental) WASM hosts |
| `src/Zametek.ProjectPlan.CommandLine` | `zpp` CLI (`Console/`, `Options/`), server (`Server/`), client (`Client/`), `Sockets/` |
| `src/Zametek.Graphs.Avalonia` | Arrow/vertex graph rendering + export |
| `test/` | Test projects |

### Evidence documents
- `docs/openapi.yaml` - REST contract (OpenAPI 3.1)
- `docs/API.md`, `docs/CLIENT-SERVER-QUICK-START.md` - server/client usage
- `docs/COMMAND-LINE.md` - CLI options, exit codes, serve
- `docs/PROJECT-FILE.md`, `docs/zpp.schema.json` - .zpp format
- `docs/ARCHITECTURE.md` - reactive compile pipeline
- `docs/GLOSSARY.md`, `docs/ROADMAP.md` - terms, browser-head status

### Actors
| Actor | Trigger |
|-------|---------|
| Planner | Uses the Desktop (or Browser) UI |
| Automation Client | Runs `zpp` from a script / CI |
| API Client | Calls the `zpp serve` HTTP API (incl. `zpp --server` client mode) |
| Operator | Starts and configures `zpp serve` |

### SI kinds
| Kind # | Type value | Numbering | Evidence sources |
|--------|------------|-----------|------------------|
| 01 | REST API Endpoint | SI01.nn | `docs/openapi.yaml`, `CommandLine/Server/JobServer.cs:CreateApp`, `ProjectEndpoints.cs` |
| 02 | CLI Command | SI02.nn | `docs/COMMAND-LINE.md`, `CommandLine/Program.cs`, `Options/Options.cs`, `Console/ExitCode.cs` |
| 03 | File | SI03.nn | `docs/PROJECT-FILE.md`, `ViewModel/Files/*`, `ViewModel/Xlsx/*`, `ViewModel/Simulation/*`, `Graphs.Avalonia/Export/*` |

Sockets: not a separate kind - Unix socket and HTTPS are transports of the REST API (SI01.08).

### Functional areas
Files & Recovery - Scenarios - Planning - Compile & Analysis - Simulation - Tracking - Automation (CLI / server)

## System Integrations
| ID | Name | Kind | Source (path:symbol) | Notes |
|----|------|------|----------------------|-------|
| SI01.01 | CompileProject | REST | `CommandLine/Server/ProjectEndpoints.cs:CompileAsync` | POST /v1/projects/compile, JSON or zip, rate-limited |
| SI01.02 | ListScenarios | REST | `ProjectEndpoints.cs:ListScenariosAsync` | POST /v1/projects/scenarios |
| SI01.03 | GetJob | REST | `ProjectEndpoints.cs:GetJobAsync` | GET /v1/jobs/{requestId}; missing from COMMAND-LINE.md table |
| SI01.04 | GetInfo | REST | `ProjectEndpoints.cs:GetInfoAsync` | GET/HEAD /v1/info |
| SI01.05 | GetOpenApi | REST | `ProjectEndpoints.cs:GetDescriptionAsync` | GET/HEAD /v1/openapi, no key |
| SI01.06 | GetProjectSchema | REST | `ProjectEndpoints.cs:GetProjectSchemaAsync` | GET/HEAD /v1/schemas/project, no key |
| SI01.07 | HealthChecks | REST | `JobServer.cs:CreateApp` (MapHealthChecks), `WarmUpHealthCheck` | /health/live, /health/ready |
| SI01.08 | ServerTransportAndSecurity | REST | `JobServer.ConfigureKestrel`, `Sockets/UnixSocketFileHelper`, `ApiKeyMiddleware`, `LocalRequestMiddleware` | HTTP/HTTPS/unix socket, API key, local-only, limits, OPTIONS |
| SI02.01 | CompileCommand | CLI | `CommandLine/Program.cs:RunAsync`, `Console/JobConsoleHelper.WriteResultAsync` | `zpp -i`, metrics to stdout, exit codes |
| SI02.02 | ImportCommand | CLI | `Program.cs:RunAsync`, `FileFormatHelper.GetProjectScenarioImportFormat` | `zpp -m` .mpp/.xml/.xlsx |
| SI02.03 | ListScenariosCommand | CLI | `JobConsoleHelper.WriteScenariosAsync` | `-l`, `-s` scenario selection |
| SI02.04 | OutputOptions | CLI | `Program.cs:BuildOutputFilenames`, `ToChartOutputRequest`, `ToGraphOutputRequest` | `-o`, `-x`, chart/graph/data dirs |
| SI02.05 | SimulateCommand | CLI | `JobRequest.RunSimulation`, `BuildOutputFilenames` | `--run-simulation`, simulation outputs/workbook |
| SI02.06 | ClientMode | CLI | `Client/ClientSettingsHelper.Resolve`, `Client/JobClient.RunAsync` | `--server`/ZPP_SERVER; calls SI01.01-04 |
| SI02.07 | ServeCommand | CLI | `Server/JobServer.RunAsync`, `ServeOptions`, `ServeSettingsHelper.Resolve` | `zpp serve`, zpp-serve.json, ZPP_* env |
| SI03.01 | ProjectFileZpp | File | `ViewModel/Files/ProjectFileOpen.cs:OpenProjectFileAsync`, `ProjectFileSave.cs:SaveProjectFileAsync` | JSON, v0.1.0-v0.6.2 upgrade |
| SI03.02 | MicrosoftProjectImport | File | `ViewModel/Files/MicrosoftProjectFileImporter.cs:ImportMicrosoftProjectFile` | .mpp/.xml via MPXJ; desktop only |
| SI03.03 | ExcelScenarioWorkbook | File | `ViewModel/Xlsx/XlsxScenarioFileImporter.cs`, `XlsxScenarioFileExporter.cs` | .xlsx import+export; import-problems CSV |
| SI03.04 | ChartAndGraphExport | File | `ViewModel/Charts/ScottPlotImageExporter.cs:WritePlotImageAsync`, `Graphs.Avalonia/Export/ImageExporter.cs` | img/svg/pdf, GraphML, Dot |
| SI03.05 | DataCsvExport | File | `ViewModel/Files/ScheduleCsvWriter.cs`, `ScenarioChartCsvWriter.cs` | schedule/resources/EV/scenario CSV |
| SI03.06 | SimulationExport | File | `ViewModel/Simulation/SimulationCsvWriter.cs`, `SimulationWorkbook.cs` | 5 CSVs + .xlsx workbook |
| SI03.07 | RecoveryCopies | File | `ViewModel/Recovery/ProjectRecovery.cs`, `RecoveryStore.cs` | 5-min copies, .zpp/.json/.lock; desktop only |
| SI03.08 | AppSettingsFiles | File | `ViewModel/Miscellaneous/SettingServiceBase.cs`, `Desktop/Miscellaneous/SettingService.cs` | UserSettings/DockLayout/DataGridLayout.json |

## Business Processes
| ID | Title | Actor | SIs used | Source |
|----|-------|-------|----------|--------|
| BP01 | Manage Project Files | Planner | SI03.01, SI03.02, SI03.03, SI03.07 | `MainViewModel` File menu, `Recovery/ProjectRecovery` |
| BP02 | Plan Project | Planner | - | `ActivitiesManagerViewModel`, `*SettingsManagerViewModel`, `MainViewModel.ProjectStart` |
| BP03 | Compile and Analyse Schedule | Planner | SI03.04, SI03.05 | `MainViewModel.CompileCommand`, `Core/CoreViewModel`, chart/graph/metric managers |
| BP04 | Simulate Schedule | Planner | SI03.06 | `SimulationManagerViewModel`, `SimulationChartManagerViewModel` |
| BP05 | Track Progress and Effort | Planner | - | `ProgressTrackingManagerViewModel`, `EffortTrackingManagerViewModel` |
| BP06 | Compare Scenarios | Planner | SI03.04, SI03.05 | `ProjectScenarioManagerViewModel`, `ScenarioChartManagerViewModel` |
| BP07 | Run Schedule Job from Command Line | Automation Client | SI02.01-SI02.06, SI03.01-SI03.06 | `CommandLine/Program.cs:RunAsync`, `Engine/JobRunner` |
| BP08 | Serve Schedule Jobs over HTTP | API Client | SI01.01-SI01.08, SI02.07 | `Server/JobServer.cs`, `ProjectEndpoints.cs` |

## Use Cases
Paths relative to `src/Zametek.ViewModel.ProjectPlan/` unless noted. MVM = `MainViewModel`.

| ID | Title | Actor | BP | SIs | Source (entry point) |
|----|-------|-------|----|-----|----------------------|
| UC01 | Open Project File | Planner | BP01 | SI03.01 | `MVM:OpenProjectFileCommand`, `OpenRecentProjectFileCommand` |
| UC02 | Save Project File | Planner | BP01 | SI03.01 | `MVM:SaveProjectFileCommand`, `SaveAsProjectFileCommand` |
| UC03 | Import Project Scenario | Planner | BP01 | SI03.02, SI03.03 | `MVM:ImportProjectScenarioFileCommand`, `Xlsx/ImportProblemsPresenter` |
| UC04 | Export Project Scenario to Excel | Planner | BP01 | SI03.03 | `MVM:ExportProjectScenarioFileCommand` |
| UC05 | Recover Unsaved Work | Planner | BP01 | SI03.07 | `Recovery/ProjectRecovery:OfferLeftCopiesAsync`, `MVM:ToggleKeepRecoveryCopyCommand` |
| UC06 | Set Project Start and Today | Planner | BP02 | - | `MVM.ProjectStart`, `MVM.Today`, `SyncTodayCommand` |
| UC07 | Maintain Activities | Planner | BP02 | - | `ActivityManagement/ActivitiesManagerViewModel` (*ManagedActivit*Command, AddMilestoneCommand) |
| UC08 | Estimate Activities | Planner | BP02 | - | `ActivityManagement/ActivityEditViewModel`, `ActivitiesManagerViewModel:ResetEstimatesCommand` |
| UC09 | Define Dependencies and Constraints | Planner | BP02 | - | `ActivityManagement/DependenciesStringValidationRule`, `ConstraintsValidationRule`; `MVM:TransitiveReductionCommand` |
| UC10 | Maintain Resources | Planner | BP02 | - | `ResourceSettingsManagement/ResourceSettingsManagerViewModel` |
| UC11 | Maintain Work Streams | Planner | BP02 | - | `WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel` |
| UC12 | Assign Resources and Work Streams | Planner | BP02 | - | `ActivityManagement/ResourceSelectorViewModel`, `WorkStreamSelectorViewModel` |
| UC13 | Maintain Holidays and Working Days | Planner | BP02 | - | `HolidaySettingsManagement/HolidaySettingsManagerViewModel`, `MVM:ChangeNonWorkingDayModeCommand` |
| UC14 | Configure Activity Severities | Planner | BP02 | - | `GraphSettingsManagement/GraphSettingsManagerViewModel` |
| UC15 | Compile Schedule | Planner | BP03 | - | `MVM:CompileCommand`, `ToggleAutoCompileCommand`, `OutputManagement/OutputManagerViewModel` |
| UC16 | Review Gantt Chart | Planner | BP03 | SI03.04 | `GanttChartManagement/GanttChartManagerViewModel` |
| UC17 | Review Resource Chart | Planner | BP03 | SI03.04 | `ResourceChartManagement/ResourceChartManagerViewModel` |
| UC18 | Review Earned Value Chart | Planner | BP03 | SI03.04 | `EarnedValueChartManagement/EarnedValueChartManagerViewModel` |
| UC19 | Inspect Arrow and Vertex Graphs | Planner | BP03 | SI03.04 | `GraphManagement/ArrowGraphManagerViewModel`, `VertexGraphManagerViewModel` |
| UC20 | Review Project and Resource Metrics | Planner | BP03 | - | `MetricManagement/MetricManagerViewModel`, `ResourceMetricManagement/ResourceMetricManagerViewModel` |
| UC21 | Run Monte Carlo Simulation | Planner | BP04 | - | `SimulationManagement/SimulationManagerViewModel`, `SimulationChartManagerViewModel:RunSimulationCommand` |
| UC22 | Review and Export Simulation Results | Planner | BP04 | SI03.04, SI03.06 | `SimulationChartManagerViewModel:ExportCsvFilesCommand`, `ExportWorkbookCommand`; `SimulationMetricManagerViewModel` |
| UC23 | Record Activity Progress | Planner | BP05 | - | `TrackingManagement/ProgressTrackingManagerViewModel` |
| UC24 | Record Resource Effort | Planner | BP05 | - | `TrackingManagement/EffortTrackingManagerViewModel`, `ResourceTimesheetViewModel` |
| UC25 | Organise Scenarios | Planner | BP06 | - | `ProjectScenarioManagement/ProjectScenarioManagerViewModel` (Create/Rename/Remove/Copy/Paste/Tag) |
| UC26 | Switch Active Scenario | Planner | BP06 | SI03.01 | `ProjectScenarioManagerViewModel:LoadProjectScenarioFileCommand` |
| UC27 | Compare Tracked Scenarios | Planner | BP06 | SI03.04, SI03.05 | `ScenarioChartManagement/ScenarioChartManagerViewModel`, `ManagedNodeViewModel.IsTracked` |
| UC28 | Compile Project from Command Line | Automation Client | BP07 | SI02.01, SI02.02, SI02.03, SI03.01, SI03.02, SI03.03 | `CommandLine/Program.cs:RunAsync` |
| UC29 | Generate Reports from Command Line | Automation Client | BP07 | SI02.04, SI03.03, SI03.04, SI03.05 | `CommandLine/Program.cs:BuildOutputFilenames` |
| UC30 | Simulate from Command Line | Automation Client | BP07 | SI02.05, SI03.06 | `Engine/JobRunner`, `JobRequest.RunSimulation` |
| UC31 | Run Job on Remote Server | Automation Client | BP07 | SI02.06, SI01.01, SI01.02, SI01.03, SI01.04 | `CommandLine/Client/JobClient.RunAsync` |
| UC32 | Start and Configure Job Server | Operator | BP08 | SI02.07, SI01.07, SI01.08 | `CommandLine/Server/JobServer.RunAsync`, `ServeSettingsHelper.Resolve` |
| UC33 | Submit Compile Job via API | API Client | BP08 | SI01.01, SI01.02, SI01.03 | `CommandLine/Server/ProjectEndpoints.cs` |
| UC34 | Discover API and Server Limits | API Client | BP08 | SI01.04, SI01.05, SI01.06 | `ProjectEndpoints.cs:GetInfoAsync`, `GetDescriptionAsync`, `GetProjectSchemaAsync` |

Unused SIs: SI03.08 AppSettingsFiles (automatic background persistence, referenced from BP01 notes only).

## Decisions (at approval, 2026-12-27)
1. Sockets/TLS are transports of REST, documented as SI01.08.
2. Operator stays a separate actor (UC32).
3. Browser-host limits are recorded as notes per UC, not as a separate BP.
4. App settings (theme, layout, display toggles, defaults) and Help links are out of scope as UCs.

## Open Questions
1. ~~TBD from research~~ Resolved in SI pass (2026-12-27): `zpp serve` accepts `.xlsx` as `import` part (SI01.01); no UI trigger for schedule CSVs, CLI/API only (SI03.05); no CSV-only flag, scenario-chart CSVs come with `--scenario-chart-directory` (SI03.05); xlsx import has no versioning, column titles only (SI03.03).