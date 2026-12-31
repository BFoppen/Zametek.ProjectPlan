---
id: ENT-04
name: Activity
kind: entity
representations:
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Dependencies/DependentActivityModel.cs
    symbol: v0_6_2.DependentActivityModel (Activity + 4 id lists)
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Activities/ActivityModel.cs
    symbol: v0_6_2.ActivityModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/VersionMapper.cs
    symbol: Current<->v0_6_2 (Target-required one way)
    role: storage
  - file: src/Zametek.Common.ProjectPlan/Dependencies/DependentActivityModel.cs
    symbol: DependentActivityModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Activities/ActivityModel.cs
    symbol: ActivityModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Dependencies/UpdateDependentActivityModel.cs
    symbol: UpdateDependentActivityModel (value + IsXEdited flag pairs)
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Activities/ScheduledActivityModel.cs
    symbol: ScheduledActivityModel (Id, Name, HasNoCost/Billing/Effort, Duration, Start/FinishTime)
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/ActivityManagement/DependentActivity.cs
    symbol: "DependentActivity : Maths.Graphs.DependentActivity<int,int,int>, IDependentActivity"
    role: api
  - file: src/Zametek.Contract.ProjectPlan/ActivityManagement/IDependentActivity.cs
    symbol: IDependentActivity
    role: api
  - file: src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs
    symbol: ManagedActivityViewModel (grid row, edit/validate)
    role: ui
  - file: src/Zametek.Contract.ProjectPlan/ActivityManagement/IManagedActivityViewModel.cs
    symbol: IManagedActivityViewModel
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityEditViewModel.cs
    symbol: ActivityEditViewModel
    role: ui
  - file: src/Zametek.View.ProjectPlan/ActivityManagement/ActivitiesManagerView.axaml.cs
    symbol: ActivitiesManagerView (columns)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ProjectPlanMapper.cs
    symbol: ProjectPlanMapper ToDependentActivity / ToDependentActivityModel
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs
    symbol: XlsxScenarioFileImporter activity rows
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Simulation/SimulationInputModel.cs
    symbol: SimulationInputModel.Activities + Estimates (DurationEstimate)
    role: domain
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-04 Activity

## Description
A unit of work in a scenario: it has a name, a duration (from 3 estimates, PERT), dependencies on other activities, optional time constraints, target resources / work streams, cost/billing/effort/risk exclusion flags, an optional own colour, and progress trackers. The compiler calculates its schedule values (start/finish, slack, allocated resources, successors). Duration 0 = milestone/dummy.

## Identity
-

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| id | integer (int) | yes | — | unique per scenario; read-only in UI | CA:8:Id; M:669:Id; docs/zpp.schema.json:113,311 |
| displayOrder | integer | no | 0 (new: max+1) | renumbered 0..n-1 in grid order after add/remove | CA:10; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivitiesManagerViewModel.cs:141-146; src/Zametek.ViewModel.ProjectPlan/Core/PlanGraph.cs:387-393:SetDisplayOrders |
| name | text | no | "" (storage null allowed) | free text | CA:12; src/Zametek.Data.ProjectPlan/v0_6_2/Activities/ActivityModel.cs:12 (string?); M:673 |
| notes | text | no | "" | free text | CA:14; M:686 |
| targetWorkStreams | set of WorkStream id | no | [] | ids not in current work-stream settings pruned on build and on settings change | CA:16; M:105-106,500-532,1265 |
| targetResources | set of Resource id | no | [] (= any non-explicit-target resource) | pruned like work streams | CA:18; M:464-498,1255; NuGet IActivity`3.TargetResources |
| targetResourceOperator | enum LogicalOperator {AND=0, OR=1, ACTIVE_AND=2} | no | AND (0) | AND: all targets needed; OR: any one; ACTIVE_AND: all of those actually available | CA:20; docs/zpp.schema.json:145-153; NuGet LogicalOperator.AND/OR, IActivity`3.TargetResourceOperator; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:208 |
| allocatedToResources | set of Resource id | no | [] | calc: resources the compile put it on | CA:22; M:1420-1421:SetCompiledValues; docs/zpp.schema.json:159 |
| canBeRemoved | bool | no | false (user activities) / true (compiler dummy) | engine flag: may be deleted in graph clean-up (transitive reduction); not user-editable; ids shown on graph only when false | CA:24; M:671,1230-1244; src/Zametek.ViewModel.ProjectPlan/GraphCompilers/ArrowGraphBuilder.cs:77; NuGet ICanBeRemoved; src/Zametek.ViewModel.ProjectPlan/GraphManagement/GraphSerializer/VertexGraphDiagramBuilder.cs:163 |
| hasNoCost | bool | no | false | excluded from cost allocation | CA:26; M:737; NuGet IActivity`3.HasNoCost; ToolTip_HasNoCost "Ignore Cost" |
| hasNoBilling | bool | no | false | excluded from billing allocation | CA:28; M:755; NuGet IActivity`3.HasNoBilling |
| hasNoEffort | bool | no | false | excluded from effort allocation, tracking series, and effort metric | CA:30; M:773; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:258; src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:552 |
| hasNoRisk | bool | no | false | excluded from risk metrics | CA:32; M:791; MetricsHelper.cs:231 |
| isHiddenFromCharts | bool | no | false | only Gantt + resource chart hide it; no compile, not an edit (no recompile) | CA:34-35; M:809-832; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/HiddenFromCharts.cs:7-20; docs/zpp.schema.json:176-179 |
| duration | integer days ≥0 | no (calc) | = mostLikely | = PERT (O+4ML+P+3)/6 integer (round half up, 64-bit sum); setter sets mostLikely | CA:37-40; EH:30-33:ExpectedDuration; M:846-850; docs/zpp.schema.json:180-184 |
| estimate.mostLikely | integer days | no | null → duration | <0 → 0; moving it past own O/P pulls them to ML | CA:46; M:857-861; EH:70-83:PullToMostLikely; src/Zametek.ViewModel.ProjectPlan/ProjectPlanMapper.cs:163-164:MostLikelyOrDuration; docs/zpp.schema.json:185-192 |
| estimate.optimistic | integer days, nullable | no | null (= ML) | 0 ≤ O ≤ ML; out of range clamped + error; ML=0 ⇒ O=0 | CA:48; M:875-895; EH:48-62:Effective |
| estimate.pessimistic | integer days, nullable | no | null (= ML) | P ≥ ML; below clamped + error; ML=0 ⇒ P=0 | CA:50; M:897-917; EH:48-62 |
| standardDeviation (derived, ui) | decimal | — | — | (P−O)/6; not stored | M:919-927; EH:38-41 |
| hasOwnEstimates (derived) | bool | — | — | O or P set | M:929 |
| freeSlack | integer, nullable | no | null | calc | CA:52; M:947; docs/zpp.schema.json:209-215 |
| totalSlack | integer, nullable | — | null | calc; not stored in file (domain only) | CA:54; src/Zametek.Data.ProjectPlan/VersionMapper.cs:926-928 |
| interferingSlack (derived) | integer, nullable | — | — | total − free; not stored | M:965; NuGet IActivity`3.InterferingSlack |
| earliestStartTime | integer days from effective start, nullable | no | null | calc | CA:56; M:969; docs/zpp.schema.json:216-222 |
| latestStartTime | integer, nullable | — | null | calc; not stored in file | CA:58; VersionMapper.cs:926-928 |
| earliestFinishTime | integer, nullable | — | null | calc; not stored in file | CA:60; VersionMapper.cs:926-928 |
| latestFinishTime | integer, nullable | no | null | calc | CA:62; M:1057; docs/zpp.schema.json:223-229 |
| isCritical (derived) | bool | — | — | totalSlack == 0 (engine: ≤0) | src/Zametek.ViewModel.ProjectPlan/GraphManagement/GraphSerializer/ModelExtensions.cs:12-16; NuGet IActivity`3.IsCritical |
| isDummy (derived) | bool | — | — | duration == 0 (milestone) | ModelExtensions.cs:7-11; M:735 |
| constraint.minimumFreeSlack | integer days, nullable | no | null | <0 → 0; not together with maximumLatestFinish (error) | CA:64; M:1097-1115; CV:5-15 |
| constraint.minimumEarliestStartTime | integer days, nullable | no | null | ≥0 (schema); MLF−MES ≥ duration (error) | CA:66; M:1117-1121; CV:17-28; docs/zpp.schema.json:238-245 |
| constraint.minimumEarliestStartDateTime | date-time, nullable | no | null | wins over the int when both in file; non-working day → next working day; date before project start → warning, day 0 used | CA:68; M:108-115,220-243,433-453; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:784-811; docs/zpp.schema.json:246-253 |
| constraint.maximumLatestFinishTime | integer days, nullable | no | null | ≥0 (schema); see MES; exclusive with minimumFreeSlack | CA:70; M:1135-1139; docs/zpp.schema.json:254-261 |
| constraint.maximumLatestFinishDateTime | date-time, nullable | no | null | wins over int; stored = first day after last work day; UI shows display-mode date | CA:72; M:117-124,1141-1176; src/Zametek.ViewModel.ProjectPlan/ProjectPlanMapper.cs:195-197 |
| overrideColor | bool | no | false | true → own colour; false → colour by total-slack severity band | CA:74; M:1182; src/Zametek.ViewModel.ProjectPlan/GraphManagement/GraphSerializer/GraphPresentationBuilder.cs:86-92; src/Zametek.ViewModel.ProjectPlan/GanttChartManagement/GanttChartManagerViewModel.cs:1189 |
| colorFormat | ARGB (4 bytes A,R,G,B) | no | A=R=G=B=0 (None) | byte 0..255 | CA:76; src/Zametek.Common.ProjectPlan/Display/ColorFormatModel.cs:4-12; src/Zametek.ViewModel.ProjectPlan/Charts/ColorHelper.cs:61-69:None; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/DependentActivity.cs:14 |
| trackers | list of ActivityTracker ([[ENT-05 Activity Tracker\|ENT-05 Activity Tracker]]) | no | [] | see ENT-05 | CA:78; M:126-127,1218-1220 |
| dependencies | set of Activity id | no | [] | no self id; format `n,n,..` digits only; distinct, sorted; must fit int | DA:8; M:615-639; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/DependenciesStringValidationRule.cs:28-72 |
| planningDependencies | set of Activity id | no | [] | same rules; planning-only links kept separate from compiled dependencies | DA:10; M:641-663; NuGet IDependentActivity`3.PlanningDependencies |
| resourceDependencies | set of Activity id | no | [] | calc: added by resource scheduling; read-only | DA:12; M:665,1423-1424; docs/zpp.schema.json:328-334 |
| successors | set of Activity id | no | [] | calc; read-only | DA:14; M:667,1426-1427; docs/zpp.schema.json:335-341 |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| scenario has activities | [[ENT-03 Scenario\|ENT-03 Scenario]] | 1 : 0..* | owns | C ProjectScenarioModel.DependentActivities; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1918; docs/zpp.schema.json:105 |
| dependencies (finish-to-start) | [[ENT-04 Activity\|ENT-04 Activity]] | 0..* : 0..* | references | DA:8; NuGet IDependentActivity`3.Dependencies |
| planningDependencies | [[ENT-04 Activity\|ENT-04 Activity]] | 0..* : 0..* | references | DA:10 |
| resourceDependencies (calc) | [[ENT-04 Activity\|ENT-04 Activity]] | 0..* : 0..* | references | DA:12 |
| successors (calc, inverse of deps) | [[ENT-04 Activity\|ENT-04 Activity]] | 0..* : 0..* | references | DA:14 |
| targetResources | [[ENT-06 Resource\|ENT-06 Resource]] | 0..* : 0..* | references | CA:18 |
| allocatedToResources (calc) | [[ENT-06 Resource\|ENT-06 Resource]] | 0..* : 0..* | references | CA:22 |
| targetWorkStreams | [[ENT-08 Work Stream\|ENT-08 Work Stream]] | 0..* : 0..* | references | CA:16 |
| trackers | [[ENT-05 Activity Tracker\|ENT-05 Activity Tracker]] | 1 : 0..* | owns | CA:78 |
| resource effort per activity | [[ENT-07 Resource Tracker\|ENT-07 Resource Tracker]] | 1 : 0..* | references | src/Zametek.Common.ProjectPlan/Resources/ResourceActivityTrackerModel.cs |
| colour band by slack | [[ENT-10 Activity Severity\|ENT-10 Activity Severity]] | 0..* : 1 (lookup on totalSlack, when !overrideColor) | references | GraphPresentationBuilder.cs:86-92 |
| simulation criticality | [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]] | 1 : 0..* | references | src/Zametek.Common.ProjectPlan/Simulation/SimulationSummaryModel.cs:102 |
| estimates for simulation | [[ENT-11 Simulation Settings and Result\|ENT-11 Simulation Settings and Result]] | 1 : 1 per run | references | src/Zametek.ViewModel.ProjectPlan/Core/PlanGraph.cs:572-599; src/Zametek.Common.ProjectPlan/Simulation/SimulationInputModel.cs:24 |

## Invariants
- 0 ≤ O ≤ ML ≤ P; ML=0 ⇒ O=P=0 (enforced by clamping, not rejection) - EH:3-11,48-62; M:875-917
- duration = (O + 4ML + P + 3) div 6 — always recomputed from estimates (on build, on each estimate edit) - EH:30-33; M:306-321:ApplyEstimates; M:352-369:NormaliseEstimates
- File with only Duration ⇒ ML = Duration, no uncertainty - src/Zametek.ViewModel.ProjectPlan/ProjectPlanMapper.cs:160-164; CA:42-45
- mostLikely < 0 ⇒ 0 - M:356,860
- minimumFreeSlack and maximumLatestFinishTime not both set (UI error; compiler error too) - CV:5-15; NuGet Compilers Message_CannotSetMinimumFreeSlackAndMaximumLatestFinishTime
- maximumLatestFinishTime − minimumEarliestStartTime ≥ duration (UI error) - CV:17-28
- minimumFreeSlack ≥ 0 - M:1102-1105
- constraint date wins over integer time; integer recomputed when calendar/project start changes - M:108-124,599-613,1296-1301
- An activity never depends on itself - DependenciesStringValidationRule.cs:62-65 (Label_SelfDependency)
- Dependency ids distinct, sorted on save - DependenciesStringValidationRule.cs:43; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioHelper.cs:696-707
- Target resource / work-stream ids exist in current settings (pruned) - M:98-106,1255-1270
- Calculated values (times, slack, allocation, resource deps, successors) only written by compile; compile never changes user inputs - M:1377-1435:SetCompiledValues
- Id unique in scenario (duplicate rejected by compiler / Excel import) - PlanGraph.cs:166-179; XlsxScenarioFileImporter.cs:152-166
- Ids of a duplicated activity: new id, trackers emptied - ActivitiesManagerViewModel.cs:218-228
- Cycles in dependencies ⇒ compile error, not prevented at input - NuGet Compilers Message_CircularDependencies (UC15)

## Lifecycle
- **Created: Add (end), Insert (before selected), Duplicate, Add Milestone (dep on selection)**: UC07 (ActivitiesManagerViewModel.cs:137-148,169-188,207-240; CoreViewModel.cs:1939-1966,2052-2119)
- **Created: load file / import (zpp, Excel, MS Project) / paste**: UC01, UC03 (CoreViewModel.cs:1645,1768; XlsxScenarioFileImporter.cs:195-244; MicrosoftProjectFileImporter.cs:191)
- **Changed: name, notes, flags, colour, targets, bulk edit dialog**: UC07, UC12 (M:673-832,1182-1216; PlanGraph.cs:217-295:UpdateActivities)
- **Changed: estimates, reset estimates, Gantt drag**: UC08, UC16 (M:857-943; CoreViewModel.cs:2231-2263)
- **Changed: dependencies, constraints**: UC09 (M:615-663,1097-1171)
- **Changed: renumber ids / display order**: UC07 (ActivitiesManagerViewModel.cs:379-399)
- **Changed (calc): schedule values**: UC15 (M:1407-1435)
- **Changed: progress**: UC23 ([[ENT-05 Activity Tracker|ENT-05 Activity Tracker]])
- **Removed: Remove selected**: UC07 (CoreViewModel.cs:1991-2009; PlanGraph.cs:188-211)
- **Copied: per scenario switch / save**: UC02, UC25, UC26 (CoreViewModel.cs:1883-1937)

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC07 Maintain Activities\|UC07]] | add/insert/duplicate/remove/renumber/milestone, edit fields |
| [[UC08 Estimate Activities\|UC08]] | O/ML/P, reset, PERT duration |
| [[UC09 Define Dependencies and Constraints\|UC09]] | dependencies, planning deps, MFS/MES/MLF |
| [[UC12 Assign Resources and Work Streams\|UC12]] | targetResources, operator, targetWorkStreams |
| [[UC15 Compile Schedule\|UC15]] | input; writes times, slack, allocation, resource deps, successors |
| [[UC16 Review Gantt Chart\|UC16]] | Gantt / resource chart bars, colour, isHiddenFromCharts, drag moves estimates |
| [[UC17 Review Resource Chart\|UC17]] | Gantt / resource chart bars, colour, isHiddenFromCharts, drag moves estimates |
| [[UC18 Review Earned Value Chart\|UC18]] | hasNoEffort/Cost/Billing/Risk in tracking series and metrics |
| [[UC20 Review Project and Resource Metrics\|UC20]] | hasNoEffort/Cost/Billing/Risk in tracking series and metrics |
| [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] | arrow/vertex graph nodes/edges, dummy, critical, colour |
| [[UC21 Run Monte Carlo Simulation\|UC21]] | estimates → DurationEstimate per activity |
| [[UC22 Review and Export Simulation Results\|UC22]] | estimates → DurationEstimate per activity |
| [[UC30 Simulate from Command Line\|UC30]] | estimates → DurationEstimate per activity |
| [[UC23 Record Activity Progress\|UC23]] | owns Activity Trackers |
| [[UC24 Record Resource Effort\|UC24]] | target of resource effort trackers |
| [[UC01 Open Project File\|UC01]] | persisted in .zpp / recovery copy |
| [[UC02 Save Project File\|UC02]] | persisted in .zpp / recovery copy |
| [[UC05 Recover Unsaved Work\|UC05]] | persisted in .zpp / recovery copy |
| [[UC03 Import Project Scenario\|UC03]] | Excel/MS Project import, Excel export |
| [[UC04 Export Project Scenario to Excel\|UC04]] | Excel/MS Project import, Excel export |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | `DependentActivities[]` (docs/zpp.schema.json:105-347) |
| [[SI03.02.MicrosoftProjectImport\|SI03.02]] | tasks → activities, predecessors → dependencies |
| [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] | activity sheet columns = ActivityModel names |
| [[SI01.01.CompileProject\|SI01.01]] | compile via API / CLI reads activities from scenario |
| [[SI02.01.CompileCommand\|SI02.01]] | compile via API / CLI reads activities from scenario |
| [[SI02.05.SimulateCommand\|SI02.05]] | simulate CLI uses estimates |

## Notes
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Dependencies/DependentActivityModel.cs` `v0_6_2.DependentActivityModel (Activity + 4 id lists)`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Activities/ActivityModel.cs` `v0_6_2.ActivityModel`
- Implementation: `src/Zametek.Data.ProjectPlan/VersionMapper.cs` `Current<->v0_6_2 (Target-required one way)`
- Doc note: docs/zpp.schema.json:183 calls Duration "Calculated"; code agrees (recomputed at build, src/Zametek.ViewModel.ProjectPlan/ProjectPlanMapper.cs:163 + M:367), but it is still the fallback ML when MostLikelyDuration absent.
- Doc note: docs/zpp.schema.json:230-237 MinimumFreeSlack `minimum: 0`; code does not reject negatives, it clamps to 0 (M:1102-1105). Same for MostLikelyDuration (docs/zpp.schema.json:191 says so).
- Doc note: docs/zpp.schema.json:274-288 ColorFormat A/R/G/B plain integer; code type is byte 0..255 (src/Zametek.Common.ProjectPlan/Display/ColorFormatModel.cs:6-12).
- Doc note: S has no TotalSlack/LatestStartTime/EarliestFinishTime; domain model has them, not stored (src/Zametek.Data.ProjectPlan/VersionMapper.cs:926-928) — consistent.
- isCritical: app helper uses `TotalSlack == 0` (ModelExtensions.cs:12-16), engine doc says "≤ 0" (NuGet IActivity`3.IsCritical). Minor difference.
- Constraint warnings (date before project start) are warnings only; the schedule uses day 0 (Label_ConstraintDateBeforeProjectStart; M:21-24).
- Error texts (Labels.resx): Label_OptimisticMustBeBetweenZeroAndMostLikely, Label_PessimisticMustBeGreaterThanOrEqualToMostLikely, Label_OptimisticAndPessimisticMustBeZeroWhenMostLikelyIsZero, Label_CannotSetMinimumFreeSlackAndMaximumLatestFinishTimeAtSameTime ("Cannot set Minimum FS and Maximum LFT at the same time"), Label_MinimumEarliestStartTimeToMaximumLatestFinishTimeMustBeGreaterThanOrEqualToDuration ("Minimum EST to Maximum LFT must be >= Duration"), Label_SelfDependency, Label_InvalidFormat.
