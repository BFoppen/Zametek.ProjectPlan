# Domain model

Entities of the analysed application, as implemented in the code. One file per entity in this folder; persistent formats in [[FORMATS]].

## Entities
| ID | Entity | Kind | Description | Main representation |
|---|---|---|---|---|
| [[ENT-01 Project\|ENT-01 Project]] | Project | aggregate-root | A project = one `.zpp` file: a tree of scenarios (folders + scenarios), the data of each scenario, labels (tags) on nodes, and project-wide display settings (scenario tree sort, scenario chart axes). | `src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectModel.cs` `ProjectModel` |
| [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] | Scenario Node | entity | An item in the project's scenario tree: either a folder (groups items) or a scenario entry (points to one scenario's data). | `src/Zametek.Data.ProjectPlan/v0_6_0/Projects/ProjectScenarioNodeModel.cs` `v0_6_0.ProjectScenarioNodeModel` |
| [[ENT-03 Scenario\|ENT-03 Scenario]] | Scenario | aggregate-root | One version of a project plan: start date, "today", the activity network, the settings that the schedule and the charts use (resources, work streams, holidays, graph formats/severities, display switches), the persisted graph node positions, and the last derived results (metrics, simulation). | `src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectScenarioFileModel.cs` `ProjectScenarioFileModel (NodeId + Scenario)` |
| [[ENT-04 Activity\|ENT-04 Activity]] | Activity | entity | A unit of work in a scenario: it has a name, a duration (from 3 estimates, PERT), dependencies on other activities, optional time constraints, target resources / work streams, cost/billing/effort/risk exclusion flags, an optional own colour, and progress trackers. | `src/Zametek.Data.ProjectPlan/v0_6_2/Dependencies/DependentActivityModel.cs` `v0_6_2.DependentActivityModel (Activity + 4 id lists)` |
| [[ENT-05 Activity Tracker\|ENT-05 Activity Tracker]] | Activity Tracker | value-object | Progress snapshot: the % complete an activity has reached on one project day (time index). | `src/Zametek.Data.ProjectPlan/v0_4_0/Activities/ActivityTrackerModel.cs` `ActivityTrackerModel` |
| [[ENT-06 Resource\|ENT-06 Resource]] | Resource | entity | A person or team that performs activities. | `src/Zametek.Data.ProjectPlan/v0_6_2/Resources/ResourceModel.cs` `ResourceModel` |
| [[ENT-07 Resource Tracker\|ENT-07 Resource Tracker]] | Resource Tracker | value-object | Timesheet day of one resource: which activities the resource worked on on one project day and what share of the day (% worked) per activity. | `src/Zametek.Data.ProjectPlan/v0_4_0/Resources/ResourceTrackerModel.cs` `v0_4_0.ResourceTrackerModel {Time, ResourceId, ActivityTrackers}` |
| [[ENT-08 Work Stream\|ENT-08 Work Stream]] | Work Stream | entity | A named grouping of activities (e.g. | `src/Zametek.Data.ProjectPlan/v0_6_2/Settings/WorkStreamModel.cs` `WorkStreamModel` |
| [[ENT-09 Holiday\|ENT-09 Holiday]] | Holiday | entity | Named rule for non-working days of one scenario: iCalendar RRULE (RFC 5545) from a start date. | `src/Zametek.Data.ProjectPlan/v0_6_0/Holidays/HolidayModel.cs` `HolidayModel` |
| [[ENT-10 Activity Severity\|ENT-10 Activity Severity]] | Activity Severity | value-object | Slack band of a scenario: activities whose total slack ≤ SlackLimit (first band in ascending SlackLimit order) get the band colour in graphs/Gantt and its weights in risk metrics. | `src/Zametek.Data.ProjectPlan/v0_1_0/Settings/ActivitySeverityModel.cs` `v0_1_0.ActivitySeverityModel (ColorFormat nullable) in ArrowGraphSettings` |
| [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]] | Simulation Settings and Result | value-object | Per scenario: the settings of a Monte Carlo schedule simulation (iterations, duration distribution, seed, target finish) and the summary of the last run (finish-time statistics, histogram, critical paths, activity criticality). | `src/Zametek.Data.ProjectPlan/v0_6_2/Simulation/SimulationSettingsModel.cs` `SimulationSettingsModel (v0_6_2)` |
| [[ENT-12 Metrics\|ENT-12 Metrics]] | Metrics | value-object | Derived figures of a compiled scenario: project-level metrics (risk, cost, billing, margin, effort, network, headcount), per-resource financial metrics, and the tracked-metrics set (metrics of every tracked scenario) used by the scenario comparison chart. | `src/Zametek.Data.ProjectPlan/v0_6_2/Metrics/MetricsModel.cs` `MetricsModel v0_6_2 (= v0_5_0 groups + Headcount)` |
| [[ENT-13 App Settings\|ENT-13 App Settings]] | App Settings | aggregate-root | Per-user, per-installation preferences of the desktop app: last project folder, defaults for the display settings of a new scenario, theme, recently opened files, compile time budget, recovery-copy switch and main-window placement. | `src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs` `AppSettingsModel` |
| [[ENT-14 Recovery Copy\|ENT-14 Recovery Copy]] | Recovery Copy | entity | A recovery copy is a project file (`.zpp`) the desktop app keeps apart from user files, so unsaved work survives a run that ends before a save (crash, kill, unhandled error). | `src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs` `RecoveryCopyModel` |

## Class diagram

```plantuml
@startuml
hide methods
hide empty members
class "ENT-01 Project" as ENT01 {

}
class "ENT-02 Scenario Node" as ENT02 {

}
class "ENT-03 Scenario" as ENT03 {

}
class "ENT-04 Activity" as ENT04 {

}
class "ENT-05 Activity Tracker" as ENT05 {

}
class "ENT-06 Resource" as ENT06 {

}
class "ENT-07 Resource Tracker" as ENT07 {

}
class "ENT-08 Work Stream" as ENT08 {

}
class "ENT-09 Holiday" as ENT09 {

}
class "ENT-10 Activity Severity" as ENT10 {

}
class "ENT-11 Simulation Settings and Result" as ENT11 {

}
class "ENT-12 Metrics" as ENT12 {

}
class "ENT-13 App Settings" as ENT13 {

}
class "ENT-14 Recovery Copy" as ENT14 {

}
ENT01 "1" *-- "0..*" ENT02 : nodes
ENT01 "1" *-- "0..*" ENT03 : files .scenario
ENT02 "1" *-- "0..*" ENT02 : children
ENT02 "1" *-- "0..1" ENT03 : scenario data
ENT03 "1" *-- "0..*" ENT04 : dependentActivities
ENT03 "1" *-- "0..*" ENT06 : resourceSettings.resources
ENT03 "1" *-- "0..*" ENT08 : workStreamSettings.workStreams
ENT03 "1" *-- "0..*" ENT09 : holidaySettings.holidays
ENT03 "1" *-- "0..*" ENT10 : graphSettings.activitySeverities
ENT03 "1" *-- "1" ENT11 : simulationSettings simulationSummary
ENT03 "1" *-- "1" ENT12 : metrics resourceMetrics
ENT04 "1" *-- "0..*" ENT05 : trackers
ENT06 "1" *-- "0..*" ENT07 : trackers
ENT14 "0..1" *-- "1" ENT01 : copy of
ENT02 "1" --> "0..1" ENT12 : tracked metrics
ENT03 "0..*" --> ENT14 : copied into
ENT04 "0..*" --> "0..*" ENT04 : dependencies finish to
ENT04 "0..*" --> "0..*" ENT06 : targetResources
ENT04 "0..*" --> "0..*" ENT08 : targetWorkStreams
ENT04 "1" --> "0..*" ENT07 : resource effort per
ENT04 "0..*" --> "1" ENT10 : colour band by
ENT04 "1" --> "0..*" ENT11 : simulation criticality
ENT06 "0..*" --> "0..*" ENT08 : interActivityPhases
ENT06 "0..*" --> ENT01 : shown in earned
ENT06 "1" --> "0..1" ENT12 : metrics per resource
ENT10 --> "1" ENT12 : feeds risk metrics
ENT13 "1" --> "0..*" ENT03 : default display settings
ENT13 "1" --> "0..10" ENT01 : recent project files
ENT13 "1" --> "0..*" ENT14 : recovery copy switch
@enduml
```

## Glossary
| Term | Meaning | Entity |
|---|---|---|
| plan | The data of a project plan, stored in a .zpp file; the HTTP API calls it project. | [[ENT-01 Project\|ENT-01 Project]] |
| scenario | A version of a plan. A plan has one or more scenarios, organised in a tree. | [[ENT-03 Scenario\|ENT-03 Scenario]] |
| scenario node | Item in the scenario tree: a scenario (file) or a folder. | [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] |
| tracked scenario | A scenario that the scenario chart shows as a point; compared with --compile-tracked. | [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] |
| activity | A unit of work with a duration from three estimates (PERT), dependencies and constraints. | [[ENT-04 Activity\|ENT-04 Activity]] |
| milestone | An activity with duration 0. | [[ENT-04 Activity\|ENT-04 Activity]] |
| dependency | A finish-to-start link between activities; planning dependencies behave the same but are kept apart. | [[ENT-04 Activity\|ENT-04 Activity]] |
| constraint | Minimum earliest start, maximum latest finish or minimum free slack of an activity. | [[ENT-04 Activity\|ENT-04 Activity]] |
| progress tracker | The % complete of an activity on one project day. | [[ENT-05 Activity Tracker\|ENT-05 Activity Tracker]] |
| resource | Who or what does the work: person or cost item, with cost, billing and allocation rules. | [[ENT-06 Resource\|ENT-06 Resource]] |
| timesheet / effort tracker | The % of a day a resource worked on each activity. | [[ENT-07 Resource Tracker\|ENT-07 Resource Tracker]] |
| work stream | A grouping of activities; a phase when IsPhase is set. | [[ENT-08 Work Stream\|ENT-08 Work Stream]] |
| holiday | A non-working day rule (iCalendar RRULE) of the custom calendar. | [[ENT-09 Holiday\|ENT-09 Holiday]] |
| activity severity | Slack band that colours the graphs and weighs the risk metrics. | [[ENT-10 Activity Severity\|ENT-10 Activity Severity]] |
| simulation | Monte Carlo run of the schedule with its settings and stored result. | [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]] |
| metrics | Derived figures of a compiled scenario: risk, cost, billing, margin, effort, network, headcount. | [[ENT-12 Metrics\|ENT-12 Metrics]] |
| app settings | Per-user settings of the desktop app (theme, defaults, recent files). | [[ENT-13 App Settings\|ENT-13 App Settings]] |
| recovery copy | Automatic copy of unsaved work, offered at the next start. | [[ENT-14 Recovery Copy\|ENT-14 Recovery Copy]] |
| compile | Computing the schedule (dates, slack, allocations) of the current scenario. | - |
| slack (float) | How many days an activity can move without delaying the finish; total and free slack. | [[ENT-04 Activity\|ENT-04 Activity]] |
