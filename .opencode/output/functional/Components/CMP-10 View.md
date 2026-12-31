---
id: CMP-10
name: View
kind: library
path: src/Zametek.View.ProjectPlan
---
# CMP-10 View

Overview: [[COMPONENTS]].

## Responsibility
Avalonia views (`.axaml` + code-behind) for every docked tool and edit dialog of the desktop and browser apps: main menu shell with Dock layout, data grids, ScottPlot chart views, graph views hosting the Graphs Avalonia control. Also the Avalonia `IDialogService` (message boxes, file pickers) for the desktop head, the `ViewLocator` (ViewModel -> View by name) and the theme mapping.

## Parts
| Part | Responsibility | Serves |
|---|---|---|
| MainView.axaml(.cs) | Main menu (file, settings, theme, recovery toggle), Dock host | [[UC01 Open Project File\|UC01]], [[UC02 Save Project File\|UC02]], [[UC03 Import Project Scenario\|UC03]], [[UC04 Export Project Scenario to Excel\|UC04]], [[UC05 Recover Unsaved Work\|UC05]], [[UC06 Set Project Start and Today\|UC06]], [[UC09 Define Dependencies and Constraints\|UC09]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC15 Compile Schedule\|UC15]], [[ENT-13 App Settings\|ENT-13]] |
| ViewLocator.cs, ProjectPlanMapper.cs, ScottPlotUserControl.cs | VM->View resolution; file filter mapping; base chart control (plot container, drag threshold 5, context menu, clipboard) | [[UC16 Review Gantt Chart\|UC16]], [[UC17 Review Resource Chart\|UC17]], [[UC18 Review Earned Value Chart\|UC18]], [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC22 Review and Export Simulation Results\|UC22]], [[UC27 Compare Tracked Scenarios\|UC27]], [[SI03.04.ChartAndGraphExport\|SI03.04]] |
| ActivityManagement/ | Activities grid, activity edit dialog, drag-drop reorder, sort | [[UC07 Maintain Activities\|UC07]], [[UC08 Estimate Activities\|UC08]], [[UC09 Define Dependencies and Constraints\|UC09]], [[UC12 Assign Resources and Work Streams\|UC12]], [[UC23 Record Activity Progress\|UC23]], [[ENT-04 Activity\|ENT-04]], [[ENT-05 Activity Tracker\|ENT-05]] |
| Behaviors/ | Fade-in, caret-to-end behaviours | - |
| Controls/ | SyncedMultiComboBox (chart filters) | [[UC16 Review Gantt Chart\|UC16]], [[UC18 Review Earned Value Chart\|UC18]] |
| Converters/ | Color format, enum, length, busy cursor, string converters | [[ENT-10 Activity Severity\|ENT-10]] |
| DataGrid/ | Commit-edit, layout/scroll persistence behaviours, sort comparer base, drop handler base | [[UC07 Maintain Activities\|UC07]], [[UC10 Maintain Resources\|UC10]], [[UC11 Maintain Work Streams\|UC11]] |
| EarnedValueChartManagement/ | Earned value chart view | [[UC18 Review Earned Value Chart\|UC18]] |
| GanttChartManagement/ | Gantt chart view, bar drag to change estimates | [[UC16 Review Gantt Chart\|UC16]], [[Calculations#BR-082 Gantt Drag Shifts All Estimates\|BR-082]], [[Limits#BR-083 Shortest Drag Duration\|BR-083]], [[State#BR-084 Gantt Drag Cancel\|BR-084]], [[Calculations#BR-074 PERT Standard Deviation\|BR-074]] |
| GraphManagement/ | Arrow / vertex graph views hosting `InteractiveGraphView` | [[UC19 Inspect Arrow and Vertex Graphs\|UC19]], [[SI03.04.ChartAndGraphExport\|SI03.04]] |
| GraphSettingsManagement/ | Activity severity settings view | [[UC14 Configure Activity Severities\|UC14]], [[ENT-10 Activity Severity\|ENT-10]] |
| HolidaySettingsManagement/ | Holiday list + holiday edit dialog (input bounds) | [[UC13 Maintain Holidays and Working Days\|UC13]], [[ENT-09 Holiday\|ENT-09]], [[Limits#BR-032 Holiday Dialog Input Bounds\|BR-032]] |
| MetricManagement/ | Project metrics view | [[UC20 Review Project and Resource Metrics\|UC20]] |
| Miscellaneous/ | DialogService, ThemeHelper | [[UC01 Open Project File\|UC01]], [[UC02 Save Project File\|UC02]], [[ENT-13 App Settings\|ENT-13]] |
| OutputManagement/ | Compile output view | [[UC15 Compile Schedule\|UC15]] |
| ProjectScenarioManagement/ | Scenario tree, node name, add/remove tag dialogs | [[UC03 Import Project Scenario\|UC03]], [[UC25 Organise Scenarios\|UC25]], [[UC26 Switch Active Scenario\|UC26]], [[UC27 Compare Tracked Scenarios\|UC27]], [[ENT-02 Scenario Node\|ENT-02]] |
| ResourceChartManagement/ | Resource chart view | [[UC17 Review Resource Chart\|UC17]] |
| ResourceMetricManagement/ | Resource metrics view | [[UC20 Review Project and Resource Metrics\|UC20]] |
| ResourceSettingsManagement/ | Resource grid + edit dialog | [[UC10 Maintain Resources\|UC10]], [[UC24 Record Resource Effort\|UC24]], [[ENT-06 Resource\|ENT-06]], [[Constraints#BR-147 Phases Only For Indirect Resources\|BR-147]] |
| ScenarioChartManagement/ | Scenario comparison chart view | [[UC27 Compare Tracked Scenarios\|UC27]], [[SI03.05.DataCsvExport\|SI03.05]] |
| SimulationChartManagement/ | Simulation chart view | [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC22 Review and Export Simulation Results\|UC22]], [[SI03.06.SimulationExport\|SI03.06]] |
| SimulationManagement/ | Simulation settings/run view | [[UC21 Run Monte Carlo Simulation\|UC21]] |
| SimulationMetricManagement/ | Simulation metrics view | [[UC22 Review and Export Simulation Results\|UC22]] |
| TrackingManagement/ | Progress / effort tracking grids, timesheet day columns | [[UC23 Record Activity Progress\|UC23]], [[UC24 Record Resource Effort\|UC24]], [[ENT-05 Activity Tracker\|ENT-05]], [[ENT-07 Resource Tracker\|ENT-07]], [[Limits#BR-152 Progress Percentage Range\|BR-152]], [[Limits#BR-153 Effort Percentage Range\|BR-153]] |
| WorkStreamSettingsManagement/ | Work stream grid + edit dialog | [[UC11 Maintain Work Streams\|UC11]] |

## Dependencies
- Components: [[CMP-07 Common|CMP-07 Common]], [[CMP-09 Resource|CMP-09 Resource]], [[CMP-12 ViewModel|CMP-12 ViewModel]], [[CMP-11 Graphs Avalonia|CMP-11 Graphs Avalonia]]
- External: Avalonia 12.1.6; Avalonia.Controls.ColorPicker 12.1.6; Avalonia.Controls.DataGrid 12.1.2; Avalonia.Fonts.Inter 12.1.6; Dock.Avalonia 12.1.0.6; Irihi.Ursa 2.2.0; MessageBox.Avalonia 12.1.0; ReactiveUI.Avalonia 12.1.2; ScottPlot.Avalonia 5.1.59; Semi.Avalonia 12.1.0.1; Semi.Avalonia.ColorPicker 12.1.0.1; Semi.Avalonia.DataGrid 12.1.0.1; Xaml.Behaviors.Avalonia 12.0.7; Xaml.Behaviors.Interactions.DragAndDrop.DataGrid 12.0.7 (Riok.Mapperly used by ProjectPlanMapper comes transitively via Data -> 4.3.1)

## Public interface
- MainView: root control, hosts `DockControl` bound to `Layout` (used by Desktop MainWindow and Browser App)
- ViewLocator: `IDataTemplate` mapping `*ViewModel` type name to `*View`, resolved from Splat locator or `Activator`
- DialogService: `IDialogService` with MessageBox.Avalonia + storage provider, `Parent` = window (registered by Desktop only)
- ProjectPlanMapper: Mapperly mapper `FilePickerFileType` <-> `FileFilter`
- ThemeHelper: theme resource name -> `ThemeVariant` (Default/Light/Dark/Aquatic/Desert/Dusk/NightSky)
- *ManagerView classes: registered by Shell as transient for Dock

## Serves
- Use cases: [[UC01 Open Project File|UC01]], [[UC02 Save Project File|UC02]], [[UC03 Import Project Scenario|UC03]], [[UC04 Export Project Scenario to Excel|UC04]], [[UC05 Recover Unsaved Work|UC05]], [[UC06 Set Project Start and Today|UC06]], [[UC07 Maintain Activities|UC07]], [[UC08 Estimate Activities|UC08]], [[UC09 Define Dependencies and Constraints|UC09]], [[UC10 Maintain Resources|UC10]], [[UC11 Maintain Work Streams|UC11]], [[UC12 Assign Resources and Work Streams|UC12]], [[UC13 Maintain Holidays and Working Days|UC13]], [[UC14 Configure Activity Severities|UC14]], [[UC15 Compile Schedule|UC15]], [[UC16 Review Gantt Chart|UC16]], [[UC17 Review Resource Chart|UC17]], [[UC18 Review Earned Value Chart|UC18]], [[UC19 Inspect Arrow and Vertex Graphs|UC19]], [[UC20 Review Project and Resource Metrics|UC20]], [[UC21 Run Monte Carlo Simulation|UC21]], [[UC22 Review and Export Simulation Results|UC22]], [[UC23 Record Activity Progress|UC23]], [[UC24 Record Resource Effort|UC24]], [[UC25 Organise Scenarios|UC25]], [[UC26 Switch Active Scenario|UC26]], [[UC27 Compare Tracked Scenarios|UC27]]
- Integrations: [[SI03.04.ChartAndGraphExport|SI03.04]], [[SI03.05.DataCsvExport|SI03.05]], [[SI03.06.SimulationExport|SI03.06]]
- Entities: [[ENT-02 Scenario Node|ENT-02]], [[ENT-04 Activity|ENT-04]], [[ENT-05 Activity Tracker|ENT-05]], [[ENT-06 Resource|ENT-06]], [[ENT-07 Resource Tracker|ENT-07]], [[ENT-09 Holiday|ENT-09]], [[ENT-10 Activity Severity|ENT-10]], [[ENT-13 App Settings|ENT-13]]
- Rules: [[Limits#BR-032 Holiday Dialog Input Bounds|BR-032]], [[Calculations#BR-074 PERT Standard Deviation|BR-074]], [[Validations#BR-076 Out Of Range Estimate Error|BR-076]], [[Calculations#BR-082 Gantt Drag Shifts All Estimates|BR-082]], [[Limits#BR-083 Shortest Drag Duration|BR-083]], [[State#BR-084 Gantt Drag Cancel|BR-084]], [[Constraints#BR-147 Phases Only For Indirect Resources|BR-147]], [[Limits#BR-152 Progress Percentage Range|BR-152]], [[Limits#BR-153 Effort Percentage Range|BR-153]]

## Tests
- test/Zametek.View.ProjectPlan.Tests (references Shell, not View directly): headless app tests of activity labels/add, chart filters, DataGrid scroll persistence, Gantt drag, graph routing mode, scenario load failure, tracker revisions, layout commands, ScottPlotUserControl

## Source
- `src/Zametek.View.ProjectPlan/Zametek.View.ProjectPlan.csproj:9-30`
- `src/Zametek.View.ProjectPlan/MainView.axaml:389:DockControl`
- `src/Zametek.View.ProjectPlan/ViewLocator.cs:9-50:ViewLocator.BuildView/Match`
- `src/Zametek.View.ProjectPlan/Miscellaneous/DialogService.cs:18-31:DialogService`
- `src/Zametek.View.ProjectPlan/ProjectPlanMapper.cs:11-24:ProjectPlanMapper`
- `src/Zametek.View.ProjectPlan/Miscellaneous/ThemeHelper.cs:8-25:GetThemeVariant`
- `src/Zametek.View.ProjectPlan/ScottPlotUserControl.cs:20-58:ScottPlotUserControl`
- `src/Zametek.Shell.ProjectPlan/CompositionRoot.cs:232-262 (views transient), :305 (View ProjectPlanMapper)`
- `src/Zametek.ProjectPlan.Desktop/DesktopPlatformModule.cs:34-36 (DialogService as IDialogService)`
- `src/Zametek.ProjectPlan.Browser/BrowserPlatformModule.cs:24-26 (browser uses own BrowserDialogService)`
- `src/Zametek.ProjectPlan.Desktop/Views/MainWindow.axaml:16`
- `src/Zametek.ProjectPlan.Browser/App.axaml.cs:88-101`
