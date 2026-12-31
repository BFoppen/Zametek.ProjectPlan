---
id: ENT-11
name: Simulation Settings and Result
kind: value-object
representations:
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Simulation/SimulationSettingsModel.cs
    symbol: SimulationSettingsModel (v0_6_2)
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Simulation/SimulationSummaryModel.cs
    symbol: SimulationSummaryModel + Percentile/HistogramBin/Path/ActivityCriticality models
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectScenarioModel.cs
    symbol: owner fields `SimulationSettings`, `SimulationSummary?`
    role: storage
  - file: src/Zametek.Common.ProjectPlan/Simulation/SimulationSettingsModel.cs
    symbol: SimulationSettingsModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Simulation/SimulationSummaryModel.cs
    symbol: SimulationSummaryModel (+ 4 nested records)
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs
    symbol: owner fields
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Simulation/SimulationInputModel.cs
    symbol: SimulationInputModel (plan snapshot for a run)
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Simulation/SimulationStatisticModel.cs
    symbol: SimulationStatisticModel (name/value text row)
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Simulation/SimulationCsvFile.cs
    symbol: SimulationCsvFile flags enum (Statistics, Histogram, Paths, Activities, Iterations)
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs
    symbol: SimulationChartManagerViewModel (settings props, run, export)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs
    symbol: core holder `SimulationSettings`, `SimulationSummary`, `TrySetSimulationSummary`
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/SimulationManagement/SimulationManagerViewModel.cs
    symbol: SimulationManagerViewModel, SimulationMetricManagerViewModel
    role: ui
  - file: src/Zametek.Engine.ProjectPlan/JobRunner.cs
    symbol: JobRequest.SimulationSettings override, MaximumSimulationIterations
    role: api
  - file: src/Zametek.Engine.ProjectPlan/Models/JobSimulationMetrics.cs
    symbol: JobSimulationMetrics (+ Percentile, MissedMaximum)
    role: api
  - file: src/Zametek.ProjectPlan.CommandLine/Responses/SimulationResponse.cs
    symbol: SimulationResponse (+ Percentile, MissedMaximum)
    role: api
  - file: src/Zametek.ViewModel.ProjectPlan/Simulation/XlsxSimulationSheets.cs
    symbol: Xlsx sheets read/write settings + summary
    role: domain
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-11 Simulation Settings and Result

## Description
Per scenario: the settings of a Monte Carlo schedule simulation (iterations, duration distribution, seed, target finish) and the summary of the last run (finish-time statistics, histogram, critical paths, activity criticality). Settings are user input; the result is derived but persisted in the project file (src/Zametek.Common.ProjectPlan/Simulation/SimulationSettingsModel.cs:5-8; src/Zametek.Common.ProjectPlan/Simulation/SimulationSummaryModel.cs:5-14).

## Identity
No own key. Value object owned 1:1 by a Scenario (ENT-03): one `SimulationSettings` (never null) and zero/one `SimulationSummary` per scenario (src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:28,31). Nested rows identified by position: percentile by `Percentile` value, path by `Rank` (1-based), criticality by `ActivityId` (src/Zametek.Common.ProjectPlan/Simulation/SimulationSummaryModel.cs:142,184,221).

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| iterations | integer | yes | 5000 (LIB SimulationSettings.DefaultIterations) | run refused unless 1..1 000 000 (GraphLimits.MaximumSimulationIterations); job: also <= request MaximumSimulationIterations (server limit) | src/Zametek.Common.ProjectPlan/Simulation/SimulationSettingsModel.cs:25; src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:302-308; src/Zametek.Engine.ProjectPlan/JobRunner.cs:786-812 |
| distribution | enum {BetaPert=0, ModifiedBetaPert=1, Triangular=2, Normal=3, Uniform=4} | yes | BetaPert | - | src/Zametek.Common.ProjectPlan/Simulation/SimulationSettingsModel.cs:27; docs/zpp.schema.json:1135-1144 |
| modifiedBetaShape | decimal (double) | yes | 4.0 | used only with ModifiedBetaPert; then must be finite and > 0 else run refused (Message_SimulationShapeOutOfRange); other distributions: run passes 4.0 | src/Zametek.Common.ProjectPlan/Simulation/SimulationSettingsModel.cs:15,32; src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:310-314,1054-1056; src/Zametek.Engine.ProjectPlan/JobRunner.cs:794-798 |
| seed | unsigned 64-bit integer (ulong) | yes | 1 | after a run = seed used | src/Zametek.Common.ProjectPlan/Simulation/SimulationSettingsModel.cs:20,37; src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:1041-1042 |
| useRandomSeed | boolean | yes | true | desktop run draws crypto-random seed when true; CLI/job run (`RunSimulationWithSavedSeedAsync`) always uses saved seed | src/Zametek.Common.ProjectPlan/Simulation/SimulationSettingsModel.cs:42; src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:292-297,998-1001,1041; src/Zametek.ProjectPlan.CommandLine/Options/CompileOptions.cs:31-36 |
| targetFinishTime | integer? (working days from project start) | no | null | user number entry clears targetFinishDateTime | src/Zametek.Common.ProjectPlan/Simulation/SimulationSettingsModel.cs:48; src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:875-887 |
| targetFinishDateTime | date-time? | no | null | wins over targetFinishTime; resolved to working days up to and incl. the date (`FinishTimeByEndOf`: constraint time of date+1); on save the number is written from the date (Normalize) | src/Zametek.Common.ProjectPlan/Simulation/SimulationSettingsModel.cs:55; src/Zametek.ViewModel.ProjectPlan/Simulation/SimulationTargetHelper.cs:24-46,52-; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1926 |
| Name | Type | Req | Default | Constraints / derivation | Source |
| iterationCount | integer | yes | 0 | all iterations incl. failed | src/Zametek.Common.ProjectPlan/Simulation/SimulationSummaryModel.cs:21; Analyzer:90 |
| seed / distribution / modifiedBetaShape | ulong / enum / decimal? | yes/yes/no | 1 / BetaPert / null | provenance of run; shape only when ModifiedBetaPert, else null | src/Zametek.Common.ProjectPlan/Simulation/SimulationSummaryModel.cs:27,32,37; Analyzer:91-93 |
| validIterationCount | integer | yes | 0 | iterations with a finish time; basis of every statistic | :42; Analyzer:61-62,94 |
| failedIterationCount | integer | yes | 0 | from lib result | :49; Analyzer:95 |
| resourceSchedulingStall / maximumTimeValueExceeded / invalidConstraints IterationCount | integer x3 | yes | 0 | failure reasons, counted only if run recorded reasons | :54,59,66; Analyzer:64-98 |
| plannedFinishTime | integer | yes | 0 | finish of plan with expected durations | :71; Analyzer:99 |
| targetFinishTime | integer? | no | null | target used by run (resolved from settings) | :76; Analyzer:100; src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:1061 |
| targetProbability | decimal? 0..1 | no | null | share of valid finish times <= target; null w/o target | :82; Analyzer:116-118 |
| mean / standardDeviation | decimal | yes | 0 | population SD (divide by n) | :84,86; Analyzer:113-114,243-244 |
| minimum / maximum | integer | yes | 0 | min/max valid finish time | :88,90; Analyzer:111-112 |
| percentiles[] {percentile, finishTime} | list | yes | [] | fixed set 5,10,25,50,75,80,90,95,99; nearest rank | :97,142,144; Analyzer:40,248-252 |
| binWidth | integer | yes | 1 | max(1, ceil(range/100)) | :103; Analyzer:35,121-122 |
| bins[] {firstFinishTime, lastFinishTime, count, cumulativeShare, pathGroupWeights[]} | list | yes | [] | <=100 bins; cumulativeShare = S-curve; pathGroupWeights length chartPathCount+1, sum = count | :105,153-175; Analyzer:167-218 |
| paths[] {rank, label, shortLabel, idLabel, hasResourceLinks, weight, share} | list | yes | [] | top 25 by weight; weight split equally over co-critical paths; label `>` dependency, `~>` resource link; shortLabel = first 2 + last 2 if >6 steps | :111,184-215; Analyzer:24-38,130-156,221-239 |
| chartPathCount | integer | yes | 0 | min(8, #paths) | :117; Analyzer:24,158 |
| otherPathsWeight | decimal | yes | 0 | max(0, valid − listed weight) | :123; Analyzer:257 |
| activities[] {activityId, name, criticalIterationCount, criticalityIndex, maximumLatestFinishTimeMissCount} | list | yes | [] | critical ones first (most often), then MLFT-miss-only (most misses); never-critical-never-missed omitted | :131,221-239; Analyzer:101,261-264 |
| hasResult (derived, not stored) | boolean | - | - | validIterationCount > 0 | :133 |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| Scenario.SimulationSettings | [[ENT-03 Scenario\|ENT-03 Scenario]] | 1 : 1 | owns | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:28 |
| Scenario.SimulationSummary | [[ENT-03 Scenario\|ENT-03 Scenario]] | 1 : 0..1 | owns | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:31 |
| criticality.activityId | [[ENT-04 Activity\|ENT-04 Activity]] | 0..* : 1 | references | src/Zametek.Common.ProjectPlan/Simulation/SimulationSummaryModel.cs:221-223 |
| path labels | [[ENT-04 Activity\|ENT-04 Activity]] | text only | references | src/Zametek.Common.ProjectPlan/Simulation/SimulationSummaryModel.cs:190-202 |
| durations drawn from | [[ENT-04 Activity\|ENT-04 Activity]] | uses | references | src/Zametek.Common.ProjectPlan/Simulation/SimulationInputModel.cs:24 |
| target date resolved with | [[ENT-09 Holiday\|ENT-09 Holiday]] | uses | references | src/Zametek.ViewModel.ProjectPlan/Simulation/SimulationTargetHelper.cs:24-46 |

## Invariants
- Settings never null on the core (`ArgumentNullException`) (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1238).
- A run needs: valid settings (iterations 1..1 000 000; shape finite >0 if ModifiedBetaPert), no compilation errors, >=1 activity (src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:1018-1036). Job: same + threads rule + server iteration cap (src/Zametek.Engine.ProjectPlan/JobRunner.cs:778-814).
- One run at a time; second request ignored (…ViewModel.cs:1008-1012).
- Summary belongs to the scenario revision it started on; if scenario loads/resets during run result is discarded (…ViewModel.cs:1044-1047,1087-1091; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1274-1285).
- Result is "stale" when compilation revision changed or outputs stale — shown, not deleted (…ViewModel.cs:198-206; src/Zametek.Common.ProjectPlan/Simulation/SimulationInputModel.cs:31-35).
- Summary keeps provenance (seed/distribution/shape) independent of later settings changes (src/Zametek.Common.ProjectPlan/Simulation/SimulationSummaryModel.cs:10-14).
- Summary holds no raw iterations; Iterations CSV only for a run in the current session (src/Zametek.Data.ProjectPlan/v0_6_2/Simulation/SimulationSummaryModel.cs:5-7; …ViewModel.cs:671-680).
- Simulation outputs (chart/CSV/workbook) in a job require a summary (run or stored), else `SimulationFailure.NoResult` (src/Zametek.Engine.ProjectPlan/JobRunner.cs:817-821).
- Same seed + same plan + same settings reproduce the result (src/Zametek.Common.ProjectPlan/Simulation/SimulationSummaryModel.cs:23-26).

## Lifecycle
- **created (defaults)**: new/empty or reset scenario: settings = defaults, summary = null UC25, UC01 (new plan) (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1516-1521; src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:28)
- **loaded**: from file / older file -> defaults (v0_6_2 storage defaults; older versions ignore target) UC01, UC26, UC05 (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1823-1826; src/Zametek.Data.ProjectPlan/VersionMapper.cs:741-743,866-867; src/Zametek.Data.ProjectPlan/v0_6_2/Simulation/SimulationSettingsModel.cs:5-7)
- **imported**: from Excel workbook (settings + summary sheets) UC03 (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1652-1653; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:719-720; src/Zametek.ViewModel.ProjectPlan/Simulation/XlsxSimulationSheets.cs:375-425)
- **settings changed**: panel properties (iterations, seed, random seed, distribution, shape, target number/date) -> marks scenario updated UC21 (src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:824-908; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1247)
- **settings overridden (transient)**: job request SimulationSettings UC30, UC31 (src/Zametek.Engine.ProjectPlan/JobRunner.cs:321-331)
- **result created/replaced**: run -> Analyze -> TrySetSimulationSummary; seed written back UC21, UC30, UC31 (…ViewModel.cs:1041-1042,1082,1116; src/Zametek.Engine.ProjectPlan/JobRunner.cs:376-393)
- **result read/exported**: panel stats, chart, CSV (4/5 files), workbook UC22, UC30 (…ViewModel.cs:491-583,636-770)
- **saved**: written with scenario; target number normalised from date UC02, UC04 (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1926-1927; src/Zametek.ViewModel.ProjectPlan/Simulation/XlsxSimulationSheets.cs:113-117)
- **removed**: scenario reset/close -> summary null; never deleted by recompile (only stale) UC25, UC26 (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1518-1519)

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC21 Run Monte Carlo Simulation\|UC21]] | edit settings, run simulation |
| [[UC22 Review and Export Simulation Results\|UC22]] | review stats/histogram/paths/criticality, export CSV/workbook/image |
| [[UC30 Simulate from Command Line\|UC30]] | `--run-simulation` with saved seed, outputs |
| [[UC31 Run Job on Remote Server\|UC31]] | job request runSimulation, settings override, limits |
| [[SI01.01.CompileProject\|SI01.01]] | job request runSimulation, settings override, limits |
| [[UC34 Discover API and Server Limits\|UC34]] | server limit MaxSimulationIterations (src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:479) |
| [[UC01 Open Project File\|UC01]] | persisted in .zpp scenario |
| [[UC02 Save Project File\|UC02]] | persisted in .zpp scenario |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | persisted in .zpp scenario |
| [[UC03 Import Project Scenario\|UC03]] | Excel sheets of settings + summary |
| [[UC04 Export Project Scenario to Excel\|UC04]] | Excel sheets of settings + summary |
| [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] | Excel sheets of settings + summary |
| [[SI03.06.SimulationExport\|SI03.06]] | simulation CSV/workbook export |
| [[SI02.05.SimulateCommand\|SI02.05]] | simulate command |

## Notes
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Simulation/SimulationSettingsModel.cs` `SimulationSettingsModel (v0_6_2)`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Simulation/SimulationSummaryModel.cs` `SimulationSummaryModel + Percentile/HistogramBin/Path/ActivityCriticality models`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectScenarioModel.cs` `owner fields `SimulationSettings`, `SimulationSummary?``
- Doc note: docs/zpp.schema.json:1132-1154 gives no min/max/default for Iterations, ModifiedBetaShape, Seed; code: default 5000/4.0/1, iterations 1..1 000 000, shape >0 (checked at run, not on load).
- Code: workbook settings columns are Iterations, Distribution, ModifiedBetaShape, Seed, UseRandomSeed, TargetFinishTime (src/Zametek.ViewModel.ProjectPlan/Simulation/XlsxSimulationSheets.cs:43-48, read :397-402) — no TargetFinishDateTime column; date target exported only as its resolved number.
- Invalid settings can be saved/loaded; validation only at run time (no validation in setter: src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1236-1250).
- --
