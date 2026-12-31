# Calculations

Business rules of category **calculation**. Overview: [[RULES]].

## BR-022 Effective Project Start

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Day 0 of the schedule is the first working day on or after the requested ProjectStart. The requested start is kept as given and saved as ProjectStart; the effective start is saved as EffectiveProjectStart but always recomputed on load. In mode None, or for dates at the .NET range ends, the effective start equals the requested start. When no working day is found in 367 tries the requested start is kept (and compile fails, R7). |
| Formula / condition | effectiveStart = first d in [requested, requested+366] with !IsNonWorkingDay(d), else requested |
| Enforced in | UI (start picker); calendar change; file load; import; zpp/serve load |
| On violation | - |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[UC06 Set Project Start and Today\|UC06]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:851-867:UpdateProjectStart; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:851-877:FirstWorkingDayOnOrAfter; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1913-1917:BuildProjectScenario; src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:6-10 |

- Doc note: docs/PROJECT-FILE.md:110-114 matches.

## BR-035 Date To Working Day Conversion

| Field | Value |
|---|---|
| Category | calculation |
| Rule | A day number n is the date reached by counting n working days forward from the effective start (day 0). A date converts to the number of working days after the start up to and including that date. Negative numbers become 0; a date before the start becomes the start (day 0); the time of day and offset of the start are put on the result. Days are compared as calendar dates, not moments. |
| Formula / condition | date(n) = AddDays(start, max(n,0)); n(date) = max(0, count of working d with start.Date < d <= date.Date); date < start.Date -> start |
| Enforced in | calendar (all date/number fields, charts, metrics, tracking) |
| On violation | silent clamp to day 0 |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[ENT-04 Activity\|ENT-04]], [[UC06 Set Project Start and Today\|UC06]], [[UC07 Maintain Activities\|UC07]], [[UC16 Review Gantt Chart\|UC16]], [[UC23 Record Activity Progress\|UC23]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:152-207:AddNonWorkingDays; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:209-244:CountNonWorkingDays; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:487-550:CalculateTime/CalculateDateTime; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:750-782:CalculateTimeAndDateTime; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:200-218:SetMinimumEarliestStartTimes(int) |

- Doc note: docs/PROJECT-FILE.md:110,124 matches.

## BR-036 Constraint Date On Non-Working Day

| Field | Value |
|---|---|
| Category | calculation |
| Rule |  Also:  |
| Formula / condition | t = n(date); if date.Date > start.Date AND IsNonWorkingDay(date) then t = t + 1 |
| Enforced in | UI (activity grid date entry); file load; import; UI |
| On violation | -; date before start: warning "The date is before the start of the project ({0}), and so the schedule uses the start in its place." on time and date fields (warning only) |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC07 Maintain Activities\|UC07]]; [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:784-812:CalculateConstraintTimeAndDateTime; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:845-849:IsNonWorkingDay; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:220-243,265-270; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:200-288:SetMinimumEarliestStartTimes/SetMaximumLatestFinishTimes; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:433-453:SetDateBeforeStartWarning; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:599-613:ProjectStart; src/Zametek.Resource.ProjectPlan/Labels.resx:Label_ConstraintDateBeforeProjectStart |

## BR-037 Target Date Finish Time

| Field | Value |
|---|---|
| Category | calculation |
| Rule |  Also:  |
| Formula / condition | targetTime = CalculateConstraintTime(start, date + 1 day) ?? 0 |
| Enforced in | simulation (desktop, zpp); UI; save; run |
| On violation | - |
| Applies to | [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC30 Simulate from Command Line\|UC30]]; [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC02 Save Project File\|UC02]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Simulation/SimulationTargetHelper.cs:13-32:FinishTimeByEndOf; src/Zametek.ViewModel.ProjectPlan/Simulation/SimulationTargetHelper.cs:24-46:FinishTimeByEndOf,Resolve; :52-66:Normalize; src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:875-887:TargetFinishTime; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1926 |

- Doc note: docs/PROJECT-FILE.md:128 matches.

## BR-051 Slack And Critical Path

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Compile computes earliest start (EST), latest finish (LFT) and free slack per activity. Derived: EFT = EST + duration; LST = LFT - duration; total slack = LFT - EFT; interfering slack = total - free. Free slack = min(successor EST, own LFT, MaximumLatestFinishTime) - EST - duration. An activity is critical when total slack is set and <= 0 (engine); app graph/presentation helpers use total slack == 0. Minimum free slack pushes the activity's finish out by that many days. |
| Formula / condition | TS = LFT - EFT; FS = min(minSuccEST, LFT, MaxLFT) - EST - D; IS = TS - FS; critical: TS <= 0 (engine) / TS == 0 (app helper) |
| Enforced in | compile |
| On violation | - |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC15 Compile Schedule\|UC15]], [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] |
| Source | G Zametek.Maths.Graphs.Primitives/Entities/Activity.cs:163-246:TotalSlack/InterferingSlack/IsCritical/LatestStartTime/EarliestFinishTime; G Zametek.Maths.Graphs.Compilers/Engines/VertexCriticalPathEngine.cs:969-997:FreeSlackFromSuccessors; :917-940 (MinimumFreeSlack); src/Zametek.ViewModel.ProjectPlan/GraphManagement/GraphSerializer/ModelExtensions.cs:12-16:IsCritical; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:967:IsCritical |

- Doc note: ENT-04 says engine "= 0"; engine code is `<= 0` (Activity.cs:207). App helper `== 0`, so a negative total slack is critical in the activity grid but not in graph presentation.

## BR-061 Planning Dependencies Schedule Like Dependencies

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Planning dependencies are kept in a separate list but the compiler links them into the graph exactly like dependencies (finish-to-start wait). Resource dependencies added by resource scheduling are kept apart from both. |
| Formula / condition | graph edges of activity = Dependencies ∪ PlanningDependencies (∪ ResourceDependencies after scheduling) |
| Enforced in | compile; simulation |
| On violation | - |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]], [[UC15 Compile Schedule\|UC15]], [[UC21 Run Monte Carlo Simulation\|UC21]] |
| Source | G Compilers/VertexGraphCompiler.cs:120-127:AddActivity; G Builders/VertexGraphBuilder.cs:1389-1394; G Engines/SimulationIterationRunner.cs:78,205; src/Zametek.ViewModel.ProjectPlan/GraphCompilers/VertexGraphCompiler.cs:107-119:SetUserDependencies |

- Doc note: docs/zpp.schema.json gives no meaning of PlanningDependencies (UC09 Notes:67).

## BR-067 Constraints Shift Schedule Times

| Field | Value |
|---|---|
| Category | calculation |
| Rule | The critical-path pass raises the earliest start to the minimum earliest start, lowers it so the activity can still finish by the maximum latest finish, caps the latest finish at the maximum latest finish, and adds the minimum free slack to the finish handed to successors (only when no maximum latest finish is set). |
| Formula / condition | EST = max(EST_pred, MES); if MLF: EST = min(EST, MLF − Duration); LFT = min(LFT, MLF); handed finish = MLF set ? min(EF, MLF) : EF + MFS |
| Enforced in | compile; simulation iteration |
| On violation | - |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]], [[UC15 Compile Schedule\|UC15]], [[UC21 Run Monte Carlo Simulation\|UC21]] |
| Source | G Engines/VertexCriticalPathEngine.cs:874-899:ClampEarliestStartTime; G Engines/VertexCriticalPathEngine.cs:905-929:AugmentedFinishTime; G Engines/VertexCriticalPathEngine.cs:933-947:StartNodeEdgeEarliestFinishTime; G Engines/VertexCriticalPathEngine.cs:950-964:ClampLatestFinishTime; G Engines/SimulationIterationRunner.cs:215 |

## BR-071 Display Graph And Complexity Use Reduced Links

| Field | Value |
|---|---|
| Category | calculation |
| Rule | The vertex graph view and the cyclomatic-complexity metric work on copies whose resource dependencies (and, for the metric, planning dependencies) are merged into dependencies and transitively reduced; the user's dependencies are not changed. |
| Formula / condition | copy.Deps ∪= ResourceDeps (graph) / ∪= PlanningDeps ∪ ResourceDeps (metric); TransitiveReduction(copy) |
| Enforced in | output build |
| On violation | - |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC19 Inspect Arrow and Vertex Graphs\|UC19]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Services/GraphCompilationService.cs:106-119; src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:45-57 |

## BR-073 PERT Expected Duration

| Field | Value |
|---|---|
| Category | calculation |
| Rule | The scheduled duration of an activity is the PERT expected duration of its three effective estimates, rounded to the nearest whole day with halves up. Integer arithmetic, 64-bit sum (no overflow). With O = ML = P it equals ML. |
| Formula / condition | Duration = (O + 4*ML + P + 3) div 6 |
| Enforced in | UI (every estimate edit, ApplyEstimates); file load / import / paste (NormaliseEstimates in constructor); Excel export column ExpectedDuration; engine DurationEstimate.ExpectedDuration (32-bit) for simulation |
| On violation | - (always recomputed; a stored Duration that disagrees is overwritten) |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC08 Estimate Activities\|UC08]], [[UC07 Maintain Activities\|UC07]], [[UC03 Import Project Scenario\|UC03]], [[UC04 Export Project Scenario to Excel\|UC04]], [[UC15 Compile Schedule\|UC15]], [[UC21 Run Monte Carlo Simulation\|UC21]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/EstimateHelper.cs:30-33:ExpectedDuration; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:306-321:ApplyEstimates; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:352-369:NormaliseEstimates; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:88:ctor; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileExporter.cs:50-54:s_ActivityComputedColumns; G Zametek.Maths.Graphs.Primitives/Entities/DurationEstimate.cs:77:ExpectedDuration; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:42,52,62,679,816 |

- Doc note: src/Zametek.Resource.ProjectPlan/ToolTips.resx ToolTip_ExpectedDuration says "(O + 4 ML + P) / 6 rounded to a whole day" - same rule, +3 is the rounding.

## BR-074 PERT Standard Deviation

| Field | Value |
|---|---|
| Category | calculation |
| Rule | The standard deviation of an activity duration is one sixth of the spread between effective pessimistic and optimistic estimate. Derived, not stored; shown in grid (format 0.##) and exported as Excel column StandardDeviation. |
| Formula / condition | SD = (P - O) / 6.0 |
| Enforced in | UI (grid column); Excel export; engine DurationEstimate.StandardDeviation |
| On violation | - |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC08 Estimate Activities\|UC08]], [[UC04 Export Project Scenario to Excel\|UC04]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/EstimateHelper.cs:38-41:StandardDeviation; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:919-927:StandardDeviation; src/Zametek.View.ProjectPlan/ActivityManagement/ActivitiesManagerView.axaml:461; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileExporter.cs:55-59; G Zametek.Maths.Graphs.Primitives/Entities/DurationEstimate.cs:82; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:112 |

## BR-082 Gantt Drag Shifts All Estimates

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Shift + left-drag of the right end of a Gantt bar asks for a new duration. O, ML and P move by the same number of days, so the expected duration moves by that number and the spread (and std dev) stays. Own O/P that are null stay null. The edit is committed like a row edit and marks the plan updated (recompile follows). |
| Formula / condition | days = max(asked, Shortest) - Expected(O,ML,P); ML' = ML + days; OwnO' = OwnO ? O + days : null; OwnP' = OwnP ? P + days : null; asked = max(1, finishUnit - startUnit) from pointer X (date or day axis, via working-day calendar) |
| Enforced in | UI (Gantt chart) |
| On violation | - |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC16 Review Gantt Chart\|UC16]], [[UC08 Estimate Activities\|UC08]] |
| Source | src/Zametek.View.ProjectPlan/GanttChartManagement/GanttChartManagerView.axaml.cs:65-102:Gantt_PointerPressed; src/Zametek.View.ProjectPlan/GanttChartManagement/GanttChartManagerView.axaml.cs:172-210:Gantt_PointerReleased; src/Zametek.View.ProjectPlan/GanttChartManagement/GanttChartManagerView.axaml.cs:250-280:CalculateNewDuration; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2202-2229:SetActivityDuration; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:938-943:MoveEstimatesForDuration; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/EstimateHelper.cs:86-112:MoveForDuration; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:187,242,346,458 |

## BR-114 Criticality And Fibonacci Risk

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Criticality risk is the sum of the criticality weights of the activities divided by (weight of the most critical band × number of activities). Fibonacci risk is the same with Fibonacci weights. The most critical band is the one with the smallest slack limit. Geometric variants use the geometric mean of the weights divided by the most critical weight; when the product overflows, the mean comes from the sum of logarithms. |
| Formula / condition | Crit = Σw_c(slack_i) / (w_c(minLimit) × n); GeoCrit = (Πw_c)^(1/n) / w_c(minLimit); denominator 0: numerator 0 -> 1.0 else null |
| Enforced in | compile (risk metrics build) |
| On violation | - |
| Applies to | [[ENT-12 Metrics\|ENT-12]], [[ENT-10 Activity Severity\|ENT-10]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:8-27:CalculateCriticalityRisk; :29-48:CalculateFibonacciRisk; :125-169:CalculateGeometric*Risk; :205-221:GeometricMean; src/Zametek.ViewModel.ProjectPlan/MetricManagement/ActivitySeverityLookup.cs:42-45,64-67 |

## BR-115 Activity Risk

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Activity risk is 1 minus the sum of total slacks divided by (largest total slack × number of activities). The standard-deviation variant first caps each slack at round(mean + population SD) (half away from zero). The geometric variant is 1 − (geometric mean of (slack+1) − 1) / largest slack. Activities with no total slack add nothing but still count in n. |
| Formula / condition | Act = 1 − Σs_i/(max(s) × n); StdDev: s_i' = min(s_i, round(mean+SD)); GeoAct = 1 − ((Π(s_i+1))^(1/n) − 1)/max(s); denominator 0: numerator 0 -> 1.0 else null |
| Enforced in | compile (risk metrics build) |
| On violation | - |
| Applies to | [[ENT-12 Metrics\|ENT-12]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:50-76:CalculateActivityRisk; :78-123:CalculateActivityRiskWithStdDevCorrection; :171-199:CalculateGeometricActivityRisk |

## BR-117 Financial Allocation Buckets

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Per resource, cost (billing, effort) is counted per day where the cost (billing, effort) allocation is on. Days on an activity go to the bucket of the resource's activity allocation type (Direct/Indirect/Other). Days between activities and the fixed cost/billing go to the bucket of the inter-activity allocation type (Direct/Indirect; None -> Other). Cost/billing per day = unit cost/billing; effort per day = 1. |
| Formula / condition | activityPart = Σday(alloc && onActivity) × unit; interPart = Σday(alloc && !onActivity) × unit; fixed -> inter bucket; effort unit = 1 day, no fixed part |
| Enforced in | compile (financial metrics build) |
| On violation | - |
| Applies to | [[ENT-12 Metrics\|ENT-12]], [[ENT-06 Resource\|ENT-06]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:252-334:CalculateResourceCosts; :368-450:CalculateResourceBillings; :495-548:CalculateResourceEfforts |

## BR-118 Metric Totals Are Sums

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Total cost, billing and effort = direct + indirect + other. Project costs, billings and efforts are the member-wise sums of the per-resource values (null counted as 0). Project margins and efficiency are recomputed from these sums, not summed from the resource ratios. |
| Formula / condition | Total = Direct + Indirect + Other; Project.X = Σ Resource.X; Project.Efficiency = ΣActivity / ΣTotal |
| Enforced in | compile |
| On violation | - |
| Applies to | [[ENT-12 Metrics\|ENT-12]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:325,336-360:SumResourceCosts; :452-476:SumResourceBillings; :569-602:SumResourceEfforts; :741-767:CalculateProjectMargins; src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:182-185 |

## BR-119 Margin Calculation

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Absolute margin = billing − cost, empty when either is empty. Margin ratio = absolute margin / billing. Special cases: cost empty and billing non-zero -> 100 %; absolute margin non-zero and billing 0 -> empty; all other cases -> 0. |
| Formula / condition | abs = B − C (null if B or C null); ratio = abs null: (B≠null && B≠0 ? 1.0 : 0); abs≠0 && B≠null: (B=0 ? null : abs/B); else 0 |
| Enforced in | compile |
| On violation | - |
| Applies to | [[ENT-12 Metrics\|ENT-12]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:610-699:CalculateMargin; :701-709:CalculateMarginAbsolute; :711-739:CalculateResourceMargins |

## BR-120 Activity Effort And Efficiency

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Activity effort of a resource is the sum of the durations of its scheduled activities, skipping activities marked "has no effort". Efficiency = activity effort / total effort; empty when either is empty or 0. |
| Formula / condition | Activity = Σ Duration(a) where !a.HasNoEffort; Efficiency = Activity/Total if both ≠ 0 else null |
| Enforced in | compile |
| On violation | - |
| Applies to | [[ENT-12 Metrics\|ENT-12]], [[ENT-04 Activity\|ENT-04]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:484-493:CalculateEfficiency; :552-556:CalculateResourceEfforts; :588-591:SumResourceEfforts |

## BR-121 Headcount Metrics

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Headcount of a day = number of resources allocated on that day. Days run over the longest resource series; a shorter series counts as not allocated after its end. Peak = maximum, average = mean over all days, peak-to-average = peak / average (empty when average is 0). Empty when compile errors or no days. |
| Formula / condition | h(d) = \|{r : alloc_r[d]}\|; Peak = max h; Avg = Σh / days; Ratio = Avg > 0 ? Peak/Avg : null |
| Enforced in | compile |
| On violation | empty HeadcountModel |
| Applies to | [[ENT-12 Metrics\|ENT-12]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:195-243:BuildHeadcountMetrics; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2533-2536 |

## BR-122 Network Metrics

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Duration = finish time − start time (working days). Duration in man-months = 12 × calendar days from project start to the end date / 365. Cyclomatic complexity is taken from the vertex graph after transitive reduction, with dependencies, planning and resource dependencies merged. All empty when compile errors or no activities. |
| Formula / condition | Duration = Finish − Start; ManMonths = 12 × (EndDate − ProjectStart).TotalDays / 365 |
| Enforced in | compile |
| On violation | empty NetworkModel |
| Applies to | [[ENT-12 Metrics\|ENT-12]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:33-58:CalculateCyclomaticComplexity; :60-71:CalculateDurationManMonths; :77-106:BuildNetworkMetrics |

## BR-130 Simulation Finish Statistics

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Statistics use only valid iterations (with a finish time). Mean and population standard deviation (divide by n), minimum, maximum. Target probability = share of valid finish times at or before the target (empty without target). Percentiles 5,10,25,50,75,80,90,95,99 by nearest rank. With no valid iteration only counts and activities are filled. |
| Formula / condition | SD = √(Σ(x−mean)²/n); P(target) = \|{x <= target}\|/n; rank = ceil(p×n/100) clamped 1..n |
| Enforced in | run (analysis) |
| On violation | - |
| Applies to | [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC22 Review and Export Simulation Results\|UC22]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Simulation/SimulationAnalyzer.cs:40,61-62,104-118,241-252:Analyze; :311-324:Percentile |

## BR-132 Critical Path Weight Split

| Field | Value |
|---|---|
| Category | calculation |
| Rule | When a valid iteration has several critical paths, its weight is split equally over them. Paths are ranked by weight (ties: first found). The table lists at most 25 paths; share = weight / valid iterations; the rest is "other paths" weight. Short label = first 2 and last 2 steps when a path has more than 6 steps; `>` marks dependency, `~>` resource link. |
| Formula / condition | weight_p += 1/\|paths_i\|; share = weight/n; other = max(0, n − Σlisted) |
| Enforced in | run (analysis) |
| On violation | - |
| Applies to | [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC22 Review and Export Simulation Results\|UC22]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Simulation/SimulationAnalyzer.cs:14-17,29,37-38,130-156,221-257,345-386 |

## BR-133 Activity Criticality Index

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Criticality index of an activity = number of valid iterations in which it was critical / valid iterations. Listed are activities that were critical or missed their maximum latest finish time; order: critical count desc, then misses desc, then id. |
| Formula / condition | index = criticalCount / validCount (0 if validCount = 0) |
| Enforced in | run (analysis) |
| On violation | never-critical, never-missed activities omitted |
| Applies to | [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC22 Review and Export Simulation Results\|UC22]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Simulation/SimulationAnalyzer.cs:264-306:BuildActivities |

## BR-142 Target Resource Operator Semantics

| Field | Value |
|---|---|
| Category | calculation |
| Rule | OR: activity starts on the first free target resource (others may be moved to make one free). AND: activity starts only when all targets are free at the same time and occupies all. ACTIVE_AND (UI "AND (Enabled)"): like AND but only over targets that are active resources. Default operator is AND (Excel import, bulk edit model). |
| Formula / condition | OR -> any 1 of usable; AND -> all TargetResources, needed.Count == TargetResources.Count; ACTIVE_AND -> all of TargetResources ∩ activeIds, >= 1 |
| Enforced in | compile (resource scheduler); import default |
| On violation | activity waits; missing targets -> P0060 (R7) |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC12 Assign Resources and Work Streams\|UC12]], [[UC15 Compile Schedule\|UC15]] |
| Source | G Zametek.Maths.Graphs.Compilers/Engines/PriorityListResourceScheduler.cs:359-363; G .../PriorityListResourceScheduler.cs:438-462:TrySeatOnOne/TrySeatOnAll; G .../PriorityListResourceScheduler.cs:664-694:TryScheduleTargeted; G Zametek.Maths.Graphs.Primitives/Enums/LogicalOperator.cs:7-24; src/Zametek.Resource.ProjectPlan/Enums.resx:135-152; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:208; src/Zametek.Common.ProjectPlan/Dependencies/UpdateDependentActivityModel.cs:22 |

## BR-143 Allocation Order Priority

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Active resources are offered work in ascending AllocationOrder; lower values are filled first (stable for ties, input sorted by id). |
| Formula / condition | builders = filtered.OrderBy(AllocationOrder) |
| Enforced in | compile (resource scheduler) |
| On violation | - (UI editor Minimum 0, no VM range check) |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[UC10 Maintain Resources\|UC10]], [[UC15 Compile Schedule\|UC15]] |
| Source | G Zametek.Maths.Graphs.Compilers/Engines/PriorityListResourceScheduler.cs:61-64; G Zametek.Maths.Graphs.Primitives/Contracts/IResource.cs:50-54; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:449; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:277-282 |

## BR-144 Inter-Activity Allocation Span

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Direct/None resources are allocated only on days of their scheduled activities. Indirect resources are allocated over the whole project span, or, when they have phases, from the earliest start to the latest earliest finish of activities in those phase work streams. Unused phases leave nothing allocated. |
| Formula / condition | Indirect, no phases: [0, finish); with phases P: [min ES(a), max EF(a)) for a with TargetWorkStreams ∩ P |
| Enforced in | compile (resource schedule builder) |
| On violation | - |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[ENT-08 Work Stream\|ENT-08]], [[UC12 Assign Resources and Work Streams\|UC12]], [[UC15 Compile Schedule\|UC15]], [[UC17 Review Resource Chart\|UC17]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | G Zametek.Maths.Graphs.Compilers/Builders/ResourceScheduleBuilder.cs:148-178:allocation; G .../ResourceScheduleBuilder.cs:237-336:AllocationForUnscheduledActivityTypes; G Zametek.Maths.Graphs.Primitives/Enums/InterActivityAllocationType.cs:7-27; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:59-60,135-136 |

## BR-145 Cost Billing Effort Buckets

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Per resource, allocated days on activities count at UnitCost/UnitBilling (effort 1 per day) in the bucket of ActivityAllocationType; allocated days between activities count in the bucket of InterActivityAllocationType (None -> Other); FixedCost/FixedBilling go to the InterActivityAllocationType bucket. Days of activities with HasNoCost/HasNoBilling/HasNoEffort are excluded. Project totals = sum over resources. |
| Formula / condition | activity = Σ(costAlloc && actAlloc)*UnitCost -> ActivityAllocationType; inter = Σ(costAlloc && !actAlloc)*UnitCost -> InterActivityAllocationType; fixed -> InterActivityAllocationType; Total = Direct+Indirect+Other |
| Enforced in | metrics (desktop, reports) |
| On violation | - |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[ENT-12 Metrics\|ENT-12]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:252-334:CalculateResourceCosts; src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:336-366:SumResourceCosts/CalculateProjectCosts; src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:368,495-545:CalculateResourceBillings/CalculateResourceEfforts; G Zametek.Maths.Graphs.Compilers/Builders/ResourceScheduleBuilder.cs:180-194,557-577 |

## BR-159 Timesheet Day Total Classification

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Per resource and day the timesheet sums the % worked of all booked rows. No booking gives no total. The total (and an activity's last % complete) is classed against a full day of 100 %: under (amber), full (green), over (red). |
| Formula / condition | total = sum(PercentageWorked of booked cells); null -> None; total < 100 -> Under; total = 100 -> Full; total > 100 -> Over |
| Enforced in | UI |
| On violation | colour only (no block); explicit 0 counts as Under |
| Applies to | [[ENT-07 Resource Tracker\|ENT-07]], [[ENT-05 Activity Tracker\|ENT-05]], [[UC24 Record Resource Effort\|UC24]], [[UC23 Record Activity Progress\|UC23]] |
| Source | src/Zametek.ViewModel.ProjectPlan/TrackingManagement/ResourceTimesheetViewModel.cs:99-118:RefreshDayTotals; src/Zametek.ViewModel.ProjectPlan/TrackingManagement/TrackingHelper.cs:24-50:Classify; src/Zametek.ViewModel.ProjectPlan/TrackingManagement/TimesheetDayTotalViewModel.cs:27:Load; src/Zametek.View.ProjectPlan/TrackingManagement/TrackingConverters.cs:17-44; src/Zametek.View.ProjectPlan/TrackingManagement/ProgressTrackingManagerView.axaml:157; src/Zametek.View.ProjectPlan/TrackingManagement/EffortTrackingManagerView.axaml:249; test/Zametek.ViewModel.ProjectPlan.Tests/TrackingManagement/TrackingHelperTests.cs:18-42 |

## BR-162 Plan Series Calculation

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Planned value per day = sum over activities of (allocated resources x days of the activity done by then, from earliest start to earliest finish). A point is written at day+1 for each activity active that day. Percentage = 100 x value / total working time (0 if total is 0). Per resource the same without the resource count multiplier. |
| Formula / condition | plan(t) = sum_a \|R_a\| * min(max(t+1 - ES_a, 0), D_a); pct = 100*plan/totalWorkingTime; point Time = t+1 |
| Enforced in | compile (series) |
| On violation | finish > end time throws ArgumentOutOfRange |
| Applies to | [[UC18 Review Earned Value Chart\|UC18]], [[ENT-04 Activity\|ENT-04]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:324-486:CalculateTrackingSeriesSet; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:361 |

## BR-163 Progress Series Calculation

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Progress per day uses each activity's highest % complete recorded up to that day (progress never goes down). Earned value = sum of (allocated resources x duration x % complete). A point is written at day+1 only for days with a tracker. The series runs to the later of plan end, last progress day and last effort day. |
| Formula / condition | p_a(t) = max(PercentageComplete_a(<=t)); EV(t) = sum_a \|R_a\| * D_a * p_a(t)/100; pct = 100*EV/totalWorkingTime; endTime = max(planEnd, maxTrackerTime) |
| Enforced in | compile (series) |
| On violation | lower later value ignored (silent) |
| Applies to | [[ENT-05 Activity Tracker\|ENT-05]], [[UC18 Review Earned Value Chart\|UC18]], [[UC23 Record Activity Progress\|UC23]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:488-508; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:544-629 |

## BR-164 Effort Series Calculation

| Field | Value |
|---|---|
| Category | calculation |
| Rule | Effort accumulates all % worked bookings over all resources and days with no cap; 100 % = one day. A point is written at day+1 for each booking of that day. Per resource only its own bookings count. Effort exists only with resources. |
| Formula / condition | E(t) = sum over days <= t, resources, bookings of PercentageWorked/100; pct = 100*E/totalWorkingTime |
| Enforced in | compile (series) |
| On violation | - |
| Applies to | [[ENT-07 Resource Tracker\|ENT-07]], [[UC18 Review Earned Value Chart\|UC18]], [[UC24 Record Resource Effort\|UC24]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:632-784 |

## BR-165 Progress Projection And Projected Finish

| Field | Value |
|---|---|
| Category | calculation |
| Rule | With more than one progress point, a least-squares line through the origin is fitted to the progress values; projected finish = ceil(planned total / slope). No finish when slope is NaN or <= 0, not finite, above the graph maximum time, or above 10x the plan finish. Same rule per resource and for combined resources. |
| Formula / condition | slope = LineThroughOrigin(Time, Value); finish = ceil(planLast.Value / slope); valid iff slope > 0 && finite && finish <= MaximumTimeValue && finish <= 10 * planLast.Time |
| Enforced in | compile (series); UI (combine) |
| On violation | no projection point, no finish |
| Applies to | [[UC18 Review Earned Value Chart\|UC18]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:14:MaximumProjectedFinishMultiple; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:796-820; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:864-888; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:932-950:ProjectedFinishTime; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:1080-1104; test/Zametek.ViewModel.ProjectPlan.Tests/Services/ResourceSchedulingServiceTests.cs:352-361 |

## BR-166 Effort Projection

| Field | Value |
|---|---|
| Category | calculation |
| Rule | With more than one effort point and resources, effort is projected as slope x the later of the progress projection end and the plan end, only if planned total > 0. Aggregate % = projected / planned total x 100; per resource and combined % = projected / total working time x 100. |
| Formula / condition | completion = max(progProj.Last.Time, planProj.Last.Time); effortProj = slope_effort * completion |
| Enforced in | compile (series) |
| On violation | no effort projection point |
| Applies to | [[UC18 Review Earned Value Chart\|UC18]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:822-852 (aggregate % vs plan value :848); src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:890-920 (% vs total :916); src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:1106-1135 (% vs total :1131) |
