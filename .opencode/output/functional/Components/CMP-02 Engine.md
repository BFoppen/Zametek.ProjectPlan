---
id: CMP-02
name: Engine
kind: library
path: src/Zametek.Engine.ProjectPlan
---
# CMP-02 Engine

Overview: [[COMPONENTS]].

## Responsibility
Headless engine that runs one plan job from bytes in to bytes out: reads/imports a project, checks it before load (PlanCheck), selects a scenario, compiles it via the ViewModel layer in a DI scope per job, and hands outputs (project, export, charts, graphs, CSV, simulation) and messages to a host-supplied IJobSink. No console, file paths or command line (those belong to the host, zpp / zpp serve).

## Parts
| Part | Responsibility | Serves |
|---|---|---|
| JobRunner.cs, ProjectPlanEngine.cs, ServiceCollectionExtensions.cs (root) | Job pipeline (open/import, check, select, compile, tracked compile, outputs in JobOutput order, simulation), process init, DI registration (singletons: TimeProvider, VersionMapper, ProjectPlanMapper, dispatchers, MSAGL layout, ScottPlot exporter, ProjectFileSave; scoped: settings, dialogs, clock, services, view models) | [[UC29 Generate Reports from Command Line\|UC29]], [[UC30 Simulate from Command Line\|UC30]], [[SI02.04.OutputOptions\|SI02.04]], [[SI02.05.SimulateCommand\|SI02.05]], [[SI03.05.DataCsvExport\|SI03.05]], [[Limits#BR-044 Compile Timeout\|BR-044]], [[Limits#BR-125 Simulation Iterations Range\|BR-125]], [[Validations#BR-128 Simulation Thread Count\|BR-128]], [[Constraints#BR-135 Simulation Outputs Need A Result\|BR-135]], [[Constraints#BR-040 Calendar Work Stops On Cancel\|BR-040]] |
| Contracts/ | IJobSink: host-side destination of outputs and messages | [[SI02.04.OutputOptions\|SI02.04]], [[UC29 Generate Reports from Command Line\|UC29]] |
| Exceptions/ | ProjectNotReadableException, ScenarioSelectionException, SimulationException | [[UC29 Generate Reports from Command Line\|UC29]], [[UC30 Simulate from Command Line\|UC30]], [[Validations#BR-107 CLI Scenario Selector Match\|BR-107]], [[Constraints#BR-135 Simulation Outputs Need A Result\|BR-135]] |
| Miscellaneous/ | PlanCheck (pre-load validation + limit counts), PlanProblemText, ScenarioSelector (name/id/prefix >=4 hex), SimulationProcessorShare, JobClock, in-memory SettingService, JobDialogService (messages to sink, throws on questions), InlineUIDispatcher, DataGridScrollManager stub | [[SI03.01.ProjectFileZpp\|SI03.01]], [[ENT-01 Project\|ENT-01]], [[ENT-02 Scenario Node\|ENT-02]], [[ENT-03 Scenario\|ENT-03]], [[ENT-09 Holiday\|ENT-09]], [[ENT-13 App Settings\|ENT-13]], [[Validations#BR-033 Project Start Required And In Range\|BR-033]], [[Limits#BR-034 Dates Within Time Limit Of Start\|BR-034]], [[Derivations#BR-092 Scenario To Load\|BR-092]], [[Validations#BR-093 Node Ids Unique And Tree Acyclic\|BR-093]], [[Validations#BR-094 Choice Values Must Be Defined\|BR-094]], [[Validations#BR-095 Scenario Ids Unique\|BR-095]], [[Limits#BR-096 Compiler Count Limits\|BR-096]], [[Validations#BR-097 Unknown Ids And Early Dates Are Warnings\|BR-097]], [[Validations#BR-107 CLI Scenario Selector Match\|BR-107]], [[Validations#BR-128 Simulation Thread Count\|BR-128]], [[Constraints#BR-148 Unique Resource And Work Stream Ids\|BR-148]] |
| Models/ | Job request/result/output/message/metrics/simulation DTOs, problem and failure enums | [[UC29 Generate Reports from Command Line\|UC29]], [[UC30 Simulate from Command Line\|UC30]], [[SI02.04.OutputOptions\|SI02.04]], [[SI02.05.SimulateCommand\|SI02.05]], [[ENT-11 Simulation Settings and Result\|ENT-11]], [[ENT-12 Metrics\|ENT-12]] |

## Dependencies
- Components: [[CMP-11 Graphs Avalonia|CMP-11 Graphs Avalonia]], [[CMP-12 ViewModel|CMP-12 ViewModel]]
- External: Microsoft.Extensions.DependencyInjection.Abstractions 10.0.15; Microsoft.Extensions.Logging 10.0.15

## Public interface
- ProjectPlanEngine: Initialize() once per process (ReactiveUI core + ChartFonts)
- ServiceCollectionExtensions.AddProjectPlanEngine: registers JobRunner and scoped per-job services
- JobRunner: ListScenariosAsync(Stream), RunAsync(JobRequest, IJobSink, CancellationToken)->JobResult
- IJobSink: WriteOutputAsync(JobOutput, write), ReportAsync(JobMessage)
- JobRequest / JobResult / JobStatus / JobOutput / JobMessage / JobMessageKind / JobProgress / JobMetrics / JobSimulationMetrics / JobTrackedScenario / JobCompilationError / ChartOutputRequest / GraphOutputRequest / ScenarioSummary / PlanProblem: job DTOs
- ProjectNotReadableException, ScenarioSelectionException (+ScenarioSelectionFailure), SimulationException (+SimulationFailure): job failures
- PlanProblemText: problem message text
- SimulationProcessorShare: splits processors over concurrent simulations
- InlineUIDispatcher: runs UI work inline

## Serves
- Use cases: [[UC29 Generate Reports from Command Line|UC29]], [[UC30 Simulate from Command Line|UC30]]
- Integrations: [[SI02.04.OutputOptions|SI02.04]], [[SI02.05.SimulateCommand|SI02.05]], [[SI03.01.ProjectFileZpp|SI03.01]], [[SI03.05.DataCsvExport|SI03.05]]
- Entities: [[ENT-01 Project|ENT-01]], [[ENT-02 Scenario Node|ENT-02]], [[ENT-03 Scenario|ENT-03]], [[ENT-06 Resource|ENT-06]], [[ENT-09 Holiday|ENT-09]], [[ENT-11 Simulation Settings and Result|ENT-11]], [[ENT-12 Metrics|ENT-12]], [[ENT-13 App Settings|ENT-13]]
- Rules: [[Validations#BR-033 Project Start Required And In Range|BR-033]], [[Limits#BR-034 Dates Within Time Limit Of Start|BR-034]], [[Constraints#BR-040 Calendar Work Stops On Cancel|BR-040]], [[Derivations#BR-092 Scenario To Load|BR-092]], [[Validations#BR-093 Node Ids Unique And Tree Acyclic|BR-093]], [[Validations#BR-094 Choice Values Must Be Defined|BR-094]], [[Validations#BR-095 Scenario Ids Unique|BR-095]], [[Limits#BR-096 Compiler Count Limits|BR-096]], [[Validations#BR-097 Unknown Ids And Early Dates Are Warnings|BR-097]], [[Validations#BR-107 CLI Scenario Selector Match|BR-107]], [[Limits#BR-125 Simulation Iterations Range|BR-125]], [[Validations#BR-128 Simulation Thread Count|BR-128]], [[Constraints#BR-135 Simulation Outputs Need A Result|BR-135]], [[Constraints#BR-148 Unique Resource And Work Stream Ids|BR-148]], [[Limits#BR-044 Compile Timeout|BR-044]]

## Tests
- test/Zametek.Engine.ProjectPlan.Tests: JobRunner end to end on shared CLI asset plans (outputs, order, errors, cancel, compile tracked, scenario chart, simulation), PlanCheck against every repository plan, ScenarioSelector, SimulationProcessorShare, JobMetrics/JobResult, parallel jobs and per-job scope isolation (ParallelJobTests, JobScopeLeakTests), view-model start state (StartableViewModelTests, UnstartedViewModelTests)

## Source
- `src/Zametek.Engine.ProjectPlan/Zametek.Engine.ProjectPlan.csproj:10-21,24`
- `src/Zametek.Engine.ProjectPlan/ProjectPlanEngine.cs:9-34:Initialize`
- `src/Zametek.Engine.ProjectPlan/ServiceCollectionExtensions.cs:16-71:AddProjectPlanEngine`
- `src/Zametek.Engine.ProjectPlan/JobRunner.cs:16:JobRunner`
- `src/Zametek.Engine.ProjectPlan/JobRunner.cs:65:ListScenariosAsync`
- `src/Zametek.Engine.ProjectPlan/JobRunner.cs:104:RunAsync`
- `src/Zametek.Engine.ProjectPlan/JobRunner.cs:171:CheckProject`
- `src/Zametek.Engine.ProjectPlan/JobRunner.cs:778:ValidateSimulation`
- `src/Zametek.Engine.ProjectPlan/JobRunner.cs:900:WriteReportedOutputAsync`
- `src/Zametek.Engine.ProjectPlan/Contracts/IJobSink.cs:6:IJobSink`
- `src/Zametek.Engine.ProjectPlan/Models/JobOutput.cs:4:JobOutput`
- `src/Zametek.Engine.ProjectPlan/Models/JobStatus.cs:5:JobStatus`
- `src/Zametek.Engine.ProjectPlan/Models/JobRequest.cs:7:JobRequest`
- `src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:20:PlanCheck`
- `src/Zametek.Engine.ProjectPlan/Miscellaneous/ScenarioSelector.cs:6:ScenarioSelector`
- `src/Zametek.Engine.ProjectPlan/Miscellaneous/SimulationProcessorShare.cs:13`
- `test/Zametek.Engine.ProjectPlan.Tests/Zametek.Engine.ProjectPlan.Tests.csproj:24-58`
