---
id: CMP-03
name: Shell
kind: library
path: src/Zametek.Shell.ProjectPlan
---
# CMP-03 Shell

Overview: [[COMPONENTS]].

## Responsibility
Composition root shared by every UI head: builds the Autofac container (services, view models, views, dock factory), bridges ILogger<T> to Serilog, starts view-model subscriptions on resolve, and defines the default dock layout and the app styles/resources. Takes the platform-specific services (ISettingService, IDialogService, IMicrosoftProjectFileImporter) from a module the head supplies.

## Parts
| Part | Responsibility | Serves |
|---|---|---|
| CompositionRoot.cs | Autofac registrations of engine services (DateTimeCalculator, MsaglGraphLayoutEngine, GraphCompilationService, ResourceSchedulingService, MetricCalculationService), file import/export (Xlsx, ProjectFileOpen/Save), all manager view models + views, DockFactory/DockSerializer, DataGrid layout/scroll managers | [[UC01 Open Project File\|UC01]], [[UC02 Save Project File\|UC02]], [[UC03 Import Project Scenario\|UC03]], [[UC04 Export Project Scenario to Excel\|UC04]], [[UC05 Recover Unsaved Work\|UC05]], [[UC06 Set Project Start and Today\|UC06]], [[UC07 Maintain Activities\|UC07]], [[UC08 Estimate Activities\|UC08]], [[UC09 Define Dependencies and Constraints\|UC09]], [[UC10 Maintain Resources\|UC10]], [[UC11 Maintain Work Streams\|UC11]], [[UC12 Assign Resources and Work Streams\|UC12]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC14 Configure Activity Severities\|UC14]], [[UC15 Compile Schedule\|UC15]], [[UC16 Review Gantt Chart\|UC16]], [[UC17 Review Resource Chart\|UC17]], [[UC18 Review Earned Value Chart\|UC18]], [[UC19 Inspect Arrow and Vertex Graphs\|UC19]], [[UC20 Review Project and Resource Metrics\|UC20]], [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC22 Review and Export Simulation Results\|UC22]], [[UC23 Record Activity Progress\|UC23]], [[UC24 Record Resource Effort\|UC24]], [[UC25 Organise Scenarios\|UC25]], [[UC26 Switch Active Scenario\|UC26]], [[UC27 Compare Tracked Scenarios\|UC27]] (wiring) |
| StartSubscriptionsModule.cs | Autofac middleware: calls IStartSubscriptions.StartSubscriptions after each new instance is activated | - |
| DockFactory.cs | Default dock layout of the 20 manager panes; capability defaults (CanClose/CanFloat/CanPin); locators; host window | [[ENT-13 App Settings\|ENT-13]] (dock layout persisted by head SettingService) |
| Themes/ | AppStyles.axaml, AppResources.axaml (Simple, Dock, Ursa Semi themes) | - |

## Dependencies
- Components: [[CMP-11 Graphs Avalonia|CMP-11 Graphs Avalonia]], [[CMP-09 Resource|CMP-09 Resource]], [[CMP-10 View|CMP-10 View]], [[CMP-12 ViewModel|CMP-12 ViewModel]]
- External: Autofac 9.3.4; Autofac.Extensions.DependencyInjection 11.0.2; Avalonia 12.1.6; Avalonia.Themes.Simple 12.1.6; Dock.Avalonia.Themes.Simple 12.1.0.6; Irihi.Ursa.Themes.Semi 2.2.0; ReactiveUI.Avalonia 12.1.2; Serilog.Extensions.Logging 10.0.0; Splat.Autofac 20.2.0

## Public interface
- CompositionRoot.Configure(Module platformModule): head wires its platform module + Splat/Autofac resolver before UseReactiveUI
- CompositionRoot.Build(): builds container
- CompositionRoot.Container: resolved services
- DockFactory: IFactory for the dock layout (CreateLayout, InitLayout)
- Themes/AppStyles.axaml, Themes/AppResources.axaml: avares styles used by heads and View tests

## Serves
- Use cases: [[UC01 Open Project File|UC01]], [[UC02 Save Project File|UC02]], [[UC03 Import Project Scenario|UC03]], [[UC04 Export Project Scenario to Excel|UC04]], [[UC05 Recover Unsaved Work|UC05]], [[UC06 Set Project Start and Today|UC06]], [[UC07 Maintain Activities|UC07]], [[UC08 Estimate Activities|UC08]], [[UC09 Define Dependencies and Constraints|UC09]], [[UC10 Maintain Resources|UC10]], [[UC11 Maintain Work Streams|UC11]], [[UC12 Assign Resources and Work Streams|UC12]], [[UC13 Maintain Holidays and Working Days|UC13]], [[UC14 Configure Activity Severities|UC14]], [[UC15 Compile Schedule|UC15]], [[UC16 Review Gantt Chart|UC16]], [[UC17 Review Resource Chart|UC17]], [[UC18 Review Earned Value Chart|UC18]], [[UC19 Inspect Arrow and Vertex Graphs|UC19]], [[UC20 Review Project and Resource Metrics|UC20]], [[UC21 Run Monte Carlo Simulation|UC21]], [[UC22 Review and Export Simulation Results|UC22]], [[UC23 Record Activity Progress|UC23]], [[UC24 Record Resource Effort|UC24]], [[UC25 Organise Scenarios|UC25]], [[UC26 Switch Active Scenario|UC26]], [[UC27 Compare Tracked Scenarios|UC27]]

## Tests
- test/Zametek.View.ProjectPlan.Tests: headless Avalonia app composed through CompositionRoot.Configure(TestPlatformModule) - views, dock layout commands, Gantt/graph views, activity add, chart filters, scenario load failure, tracker revisions

## Source
- `src/Zametek.Shell.ProjectPlan/CompositionRoot.cs:17:CompositionRoot`
- `src/Zametek.Shell.ProjectPlan/CompositionRoot.cs:41:Configure`
- `src/Zametek.Shell.ProjectPlan/CompositionRoot.cs:49:RegisterModule<StartSubscriptionsModule>`
- `src/Zametek.Shell.ProjectPlan/CompositionRoot.cs:54:RegisterModule(platformModule)`
- `src/Zametek.Shell.ProjectPlan/CompositionRoot.cs:69:SerilogLoggerFactory`
- `src/Zametek.Shell.ProjectPlan/CompositionRoot.cs:80-230:service+VM registrations`
- `src/Zametek.Shell.ProjectPlan/CompositionRoot.cs:239-299:view registrations`
- `src/Zametek.Shell.ProjectPlan/CompositionRoot.cs:323:Build`
- `src/Zametek.Shell.ProjectPlan/StartSubscriptionsModule.cs:16:StartSubscriptionsModule`
- `src/Zametek.Shell.ProjectPlan/DockFactory.cs:12:DockFactory`
- `src/Zametek.Shell.ProjectPlan/DockFactory.cs:161:CreateLayout`
- `src/Zametek.Shell.ProjectPlan/DockFactory.cs:403:InitLayout`
- `src/Zametek.Shell.ProjectPlan/Zametek.Shell.ProjectPlan.csproj:11-14 (no platform-specific code)`
- `test/Zametek.View.ProjectPlan.Tests/ApplicationFixture.cs:35:TestAppBuilder.BuildAvaloniaApp`

## Notes
- Doc note: .opencode/output/functional/INVENTORY.md:22 says Shell = "Dock layout (DockFactory)"; code shows it is also the full composition root (CompositionRoot.cs:17-327).
