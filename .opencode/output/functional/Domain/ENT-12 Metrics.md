---
id: ENT-12
name: Metrics
kind: value-object
representations:
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Metrics/MetricsModel.cs
    symbol: MetricsModel v0_6_2 (= v0_5_0 groups + Headcount)
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_5_0/Metrics/MetricsModel.cs
    symbol: Risks/Costs/Billings/Margins/Efforts/Network models v0_5_0
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Metrics/HeadcountModel.cs
    symbol: HeadcountModel v0_6_2
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_1/Metrics/ResourceMetricsModel.cs
    symbol: ResourceMetricsModel v0_6_1
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectScenarioModel.cs
    symbol: owner fields Metrics, ResourceMetrics
    role: storage
  - file: src/Zametek.Common.ProjectPlan/Metrics/MetricsModel.cs
    symbol: MetricsModel + RisksModel, CostsModel, BillingsModel, MarginsModel, EffortsModel, NetworkModel, HeadcountModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Metrics/ResourceMetricsModel.cs
    symbol: ResourceMetricsModel + ResourceCosts/Billings/Margins/EffortsModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Metrics/TrackedMetricsModel.cs
    symbol: TrackedMetricsModel, TrackedMetricsSetModel, TrackedMetrics enum
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Metrics/ScenarioChartDataModel.cs
    symbol: ScenarioChartData/Series/Point, CurveFitModel (derived chart view)
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Settings/ProjectDisplaySettingsModel.cs
    symbol: axis choice ScenarioChartTrackedMetricX/Y1/Y2Axis
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs
    symbol: MetricCalculationService, MetricsHelper
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs
    symbol: CoreViewModel.Metrics/ResourceMetrics; MetricManagerViewModel; ResourceMetricManagerViewModel; ScenarioChartManagerViewModel
    role: ui
  - file: src/Zametek.Engine.ProjectPlan/Models/JobMetrics.cs
    symbol: JobMetrics (flat) ; MetricsResponse (camelCase, NaN/Inf -> null)
    role: api
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-12 Metrics

## Description
Derived figures of a compiled scenario: project-level metrics (risk, cost, billing, margin, effort, network, headcount), per-resource financial metrics, and the tracked-metrics set (metrics of every tracked scenario) used by the scenario comparison chart. Recalculated on compile; persisted with the scenario as last-compile values (docs/zpp.schema.json:952,1127; docs/PROJECT-FILE.md:78-86).

## Identity
MetricsModel: none; 1:1 value of a scenario (src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:24). ResourceMetricsModel: by `ResourceId` (null for implicit/spare resource) within scenario list; ordered by resource DisplayOrder desc, Id desc (src/Zametek.Common.ProjectPlan/Metrics/ResourceMetricsModel.cs:6-8; src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:163-173). TrackedMetricsModel: by `NodeId` (scenario node Guid), unique in set (dictionary key) (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1896-1905).

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| risks.criticality | decimal? | no | null | Σ severity criticality weight(total slack) / (critical weight × n); 1.0 if 0/0 | src/Zametek.Common.ProjectPlan/Metrics/RisksModel.cs:6; src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:8-27 |
| risks.fibonacci | decimal? | no | null | same with fibonacci weights | RisksModel.cs:8; MetricsHelper.cs:29-48 |
| risks.activity | decimal? | no | null | 1 − Σslack / (max slack × n) | RisksModel.cs:10; MetricsHelper.cs:50-76 |
| risks.activityStdDevCorrection | decimal? | no | null | as activity, slack capped at round(mean+SD) | RisksModel.cs:12; MetricsHelper.cs:78-123 |
| risks.geometricCriticality / geometricFibonacci / geometricActivity | decimal? x3 | no | null | geometric-mean variants (log-sum when product overflows) | RisksModel.cs:14-18; MetricsHelper.cs:125-220 |
| risks scope | - | - | - | non-dummy activities, only when no compile errors; weights from ENT-10 | src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:108-135; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2513-2521 |
| costs.direct/indirect/other/total | decimal? x4 | no | null | Σ per-resource costs; total = d+i+o | src/Zametek.Common.ProjectPlan/Metrics/CostsModel.cs:6-12; MetricsHelper.cs:336-360 |
| billings.direct/indirect/other/total | decimal? x4 | no | null | Σ per-resource billings | src/Zametek.Common.ProjectPlan/Metrics/BillingsModel.cs:6-12; MetricsHelper.cs:452-476 |
| margins.direct/indirect/other/total | decimal? x4 (ratio) | no | null | (billing − cost)/billing; 1.0 if cost null & billing≠0; null if billing=0 & abs≠0; else 0 | src/Zametek.Common.ProjectPlan/Metrics/MarginsModel.cs:6-12; MetricsHelper.cs:610-699,741-754 |
| margins.directAbsolute/…/totalAbsolute | decimal? x4 | no | null | billing − cost (null if either null) | MarginsModel.cs:14-20; MetricsHelper.cs:701-709 |
| efforts.direct/indirect/other/total | decimal? x4 (days) | no | null | Σ per-resource effort | src/Zametek.Common.ProjectPlan/Metrics/EffortsModel.cs:6-12; MetricsHelper.cs:569-602 |
| efforts.activity | decimal? | no | null | Σ scheduled activity durations (excl. HasNoEffort) | EffortsModel.cs:14; MetricsHelper.cs:552-554,583 |
| efforts.efficiency | decimal? | no | null | activity/total (ratio of sums); null if either 0/null | EffortsModel.cs:16; MetricsHelper.cs:484-493,588-591 |
| network.cyclomaticComplexity | integer? | no | null | vertex graph after transitive reduction (all dependency kinds merged) | src/Zametek.Common.ProjectPlan/Metrics/NetworkModel.cs:6; src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:33-58 |
| network.duration | integer? (days) | no | null | finish − start time | NetworkModel.cs:8; MetricCalculationService.cs:95 |
| network.durationManMonths | decimal? | no | null | 12 × calendar days/365 | NetworkModel.cs:10; MetricCalculationService.cs:60-71 |
| headcount.peak | integer? | no | null | max resources allocated on a day | src/Zametek.Common.ProjectPlan/Metrics/HeadcountModel.cs:14; MetricCalculationService.cs:195-242 |
| headcount.average | decimal? | no | null | mean daily headcount over longest series | HeadcountModel.cs:19; MetricCalculationService.cs:235 |
| headcount.peakToAverageRatio | decimal? | no | null | peak/average; null if average 0 | HeadcountModel.cs:24; MetricCalculationService.cs:241 |
| Name | Type | Req | Default | Derivation | Source |
| resourceId | integer? | no | null | null for implicit/spare resource (id 0) | src/Zametek.Common.ProjectPlan/Metrics/ResourceMetricsModel.cs:8; MetricCalculationService.cs:173 |
| resourceName | text | yes | "" | resource series title | ResourceMetricsModel.cs:10; MetricCalculationService.cs:174 |
| costs.direct/indirect/other/total | decimal? x4 | no | null | unit cost × days on CostAllocation; activity days bucket by ActivityAllocationType, inter-activity days + fixed cost bucket by InterActivityAllocationType (None→other) | src/Zametek.Common.ProjectPlan/Metrics/ResourceCostsModel.cs:6-12; MetricsHelper.cs:252-334 |
| billings.direct/…/total | decimal? x4 | no | null | same with billing allocation | ResourceBillingsModel.cs:6-12; MetricsHelper.cs:368-450 |
| margins.(direct…total)[Absolute] | decimal? x8 | no | null | as project margins | ResourceMarginsModel.cs:6-20; MetricsHelper.cs:711-739 |
| efforts.direct/…/total/activity/efficiency | decimal? x6 | no | null | days on EffortAllocation, same buckets | ResourceEffortsModel.cs:6-16; MetricsHelper.cs:495-567 |
| Name | Type | Req | Default | Notes | Source |
| nodeId | Guid | yes | - | scenario node id | src/Zametek.Common.ProjectPlan/Metrics/TrackedMetricsModel.cs:6 |
| name / path | text | yes | "" | node name, tree path | TrackedMetricsModel.cs:8-10 |
| metrics | MetricsModel | yes | new() | stored metrics of node; current scenario gets live metrics | TrackedMetricsModel.cs:12; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1903-1918 |
| TrackedMetrics enum | 36 values: None + one per numeric metric field (RisksCriticality … HeadcountPeakToAverageRatio) | - | None | axis selector X/Y1/Y2; missing value plotted as 0 | src/Zametek.Common.ProjectPlan/Metrics/TrackedMetrics.cs:5-42; src/Zametek.Common.ProjectPlan/Settings/ProjectDisplaySettingsModel.cs:11-15; src/Zametek.ViewModel.ProjectPlan/ScenarioChartManagement/ScenarioChartManagerViewModel.cs:552-560 |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| Scenario.Metrics | [[ENT-03 Scenario\|ENT-03 Scenario]] | 1 : 1 | owns | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:24 |
| Scenario.ResourceMetrics | [[ENT-03 Scenario\|ENT-03 Scenario]] | 1 : 0..* | owns | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:26 |
| resourceMetrics.resourceId | [[ENT-06 Resource\|ENT-06 Resource]] | 0..* : 0..1 | references | src/Zametek.Common.ProjectPlan/Metrics/ResourceMetricsModel.cs:6-8 |
| trackedMetrics.nodeId | [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] | 0..1 : 1 | references | src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1896-1902; src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioNodeModel.cs:18 |
| risk weights from | [[ENT-10 Activity Severity\|ENT-10 Activity Severity]] | uses | references | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2517-2520 |
| inputs | [[ENT-04 Activity\|ENT-04 Activity]] | uses | references | src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:108-190 |
| axis selection | [[ENT-01 Project\|ENT-01 Project]] | uses | references | src/Zametek.Common.ProjectPlan/Settings/ProjectDisplaySettingsModel.cs:11-15 |

## Invariants
- Derived only: never user-edited; computed by compile cascade (BuildNetwork/Risk/FinancialMetrics) (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2500-2540).
- Compile errors or no activities/series → all metrics null (empty models) (src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:90-105,121-134,152-189,201-212).
- Project costs/billings/efforts = member-wise sums of resource metrics; project margins/efficiency recomputed from sums (MetricsHelper.cs:336-360,569-602,741-754; MetricCalculationService.cs:182-185).
- total = direct + indirect + other for costs, billings, efforts (MetricsHelper.cs:325,351,550,586).
- On load: file metrics kept only if equal to compile → no spurious "updated"; file w/o headcount gets compiled headcount; empty stored ResourceMetrics list → compiled list kept (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1802-1821,1121-1134,1214-1222).
- Non-loaded tracked scenarios show stored (possibly stale) metrics unless compiled (`--compile-tracked`) (docs/PROJECT-FILE.md:86; src/Zametek.Engine.ProjectPlan/JobRunner.cs:303-313).
- Compile timeout in tracked compile → that scenario metrics reset to empty (src/Zametek.Engine.ProjectPlan/JobRunner.cs:745-753).
- API: NaN/Infinity metric → null (src/Zametek.ProjectPlan.CommandLine/Responses/MetricsResponse.cs:141-142).

## Lifecycle
- **created empty**: new / reset scenario: Metrics new(), ResourceMetrics [] UC25, UC01 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioHelper.cs:543-544; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1513-1514)
- **recalculated**: each compile UC15, UC28, UC33 (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2500-2540; src/Zametek.Engine.ProjectPlan/JobRunner.cs:760-765)
- **loaded**: from file (rules in §6) UC01, UC26 (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1802-1821)
- **migrated**: v0_5_0 → v0_6_2 adds Headcount (empty) ; ResourceMetrics from v0_6_1 UC01 (src/Zametek.Data.ProjectPlan/VersionMapper.cs:675-678,1025-1028; src/Zametek.Data.ProjectPlan/v0_6_2/Metrics/HeadcountModel.cs:3-4)
- **saved**: cloned into scenario on save UC02 (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1923-1924)
- **tracked set rebuilt**: on tracking/metric change UC27 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1891-1928)
- **reviewed/exported**: metrics panels, resource metrics panel, CLI/API metrics UC20, UC28, UC29, UC33 (src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricManagerViewModel.cs:8; src/Zametek.Engine.ProjectPlan/Models/JobMetrics.cs:8; src/Zametek.ProjectPlan.CommandLine/Responses/MetricsResponse.cs:94)

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC15 Compile Schedule\|UC15]] | compile produces metrics |
| [[UC20 Review Project and Resource Metrics\|UC20]] | review project and resource metrics |
| [[UC27 Compare Tracked Scenarios\|UC27]] | scenario chart: tracked metrics on X/Y1/Y2 with curve fit |
| [[UC14 Configure Activity Severities\|UC14]] | severities feed risk metrics |
| [[UC28 Compile Project from Command Line\|UC28]] | metrics output (`--metrics-format`), reports |
| [[UC29 Generate Reports from Command Line\|UC29]] | metrics output (`--metrics-format`), reports |
| [[SI02.01.CompileCommand\|SI02.01]] | metrics output (`--metrics-format`), reports |
| [[SI02.04.OutputOptions\|SI02.04]] | metrics output (`--metrics-format`), reports |
| [[UC33 Submit Compile Job via API\|UC33]] | MetricsResponse in compile job; compileTracked, scenario chart data |
| [[SI01.01.CompileProject\|SI01.01]] | MetricsResponse in compile job; compileTracked, scenario chart data |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | persisted in .zpp (Metrics, ResourceMetrics) |
| [[SI03.05.DataCsvExport\|SI03.05]] | data/metrics CSV export (TBD exact columns, not read) |

## Notes
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Metrics/MetricsModel.cs` `MetricsModel v0_6_2 (= v0_5_0 groups + Headcount)`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_5_0/Metrics/MetricsModel.cs` `Risks/Costs/Billings/Margins/Efforts/Network models v0_5_0`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Metrics/HeadcountModel.cs` `HeadcountModel v0_6_2`
- Doc note: docs/zpp.schema.json:952 / docs/PROJECT-FILE.md:82 say zpp recalculates Metrics on compile — matches; additionally code keeps file Headcount/ResourceMetrics only when present (CoreViewModel.cs:1805-1821).
- Name mismatch storage vs API: `ActivityStdDevCorrection` → API `ActivityRiskWithStandardDeviationCorrection`, JobMetrics `ActivityRiskWithStdDevCorrection` (src/Zametek.ProjectPlan.CommandLine/Responses/MetricsResponse.cs:12; src/Zametek.Engine.ProjectPlan/Models/JobMetrics.cs:12). Job/API metrics are flat and add ProjectStartDate/ProjectFinish(Days/Date) not in MetricsModel (src/Zametek.Engine.ProjectPlan/Models/JobMetrics.cs:30-40).
- Margin ratio special cases (1.0 / 0 / null) are code-only; not in schema.
