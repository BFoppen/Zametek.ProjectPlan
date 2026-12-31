---
id: ENT-10
name: Activity Severity
kind: value-object
representations:
  - file: src/Zametek.Data.ProjectPlan/v0_1_0/Settings/ActivitySeverityModel.cs
    symbol: v0_1_0.ActivitySeverityModel (ColorFormat nullable) in ArrowGraphSettings
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_3_0/Settings/ActivitySeverityModel.cs
    symbol: v0_3_0.ActivitySeverityModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_5_0/Settings/GraphSettingsModel.cs
    symbol: v0_5_0.GraphSettingsModel.ActivitySeverities
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_5_0/Converter.cs
    symbol: v0_5_0 Converter maps ArrowGraphSettings.ActivitySeverities → GraphSettings, null colour → new()
    role: storage
  - file: src/Zametek.Data.ProjectPlan/VersionMapper.cs
    symbol: VersionMapper FromV0_1_0ToCurrent / FromV0_3_0ToCurrent
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Settings/ActivitySeverityModel.cs
    symbol: ActivitySeverityModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Settings/GraphSettingsModel.cs
    symbol: GraphSettingsModel.ActivitySeverities
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioImportModel.cs
    symbol: ProjectScenarioImportModel.ActivitySeverities
    role: domain
  - file: src/Zametek.Contract.ProjectPlan/GraphSettingsManagement/IManagedActivitySeverityViewModel.cs
    symbol: IManagedActivitySeverityViewModel
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/GraphSettingsManagement/ManagedActivitySeverityViewModel.cs
    symbol: ManagedActivitySeverityViewModel
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/GraphSettingsManagement/GraphSettingsManagerViewModel.cs
    symbol: GraphSettingsManagerViewModel
    role: ui
  - file: src/Zametek.View.ProjectPlan/GraphSettingsManagement/GraphSettingsManagerView.axaml
    symbol: GraphSettingsManagerView.axaml grid (SlackLimit shows "Max" for int.MaxValue, CriticalityWeight N2, FibonacciWeight N2, ColorFormat picker)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/GraphManagement/GraphSerializer/SlackColorFormatLookup.cs
    symbol: SlackColorFormatLookup (colour), ActivitySeverityLookup (weights)
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs
    symbol: worksheet ActivitySeverities cols SlackLimit, CriticalityWeight, FibonacciWeight, ColorFormat
    role: domain
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-10 Activity Severity

## Description
Slack band of a scenario: activities whose total slack ≤ SlackLimit (first band in ascending SlackLimit order) get the band colour in graphs/Gantt and its weights in risk metrics. A catch-all band with SlackLimit = int.MaxValue always exists in the desktop.

## Identity
No persisted key. Value object in ordered list; logical key = SlackLimit (lookups sort by it, SlackColorFormatLookup.cs:19; ActivitySeverityLookup.cs:18). UI-only Guid per row, Guid.NewGuid() on add/duplicate/load (GraphSettingsManagerViewModel.cs:98:GetNextId, :132,:206,:296); not saved (UpdateGraphSettingsToCore :232-238 drops Id). SlackLimit uniqueness NOT enforced (duplicate copies same limit, :202-211). With duplicates, first in ascending sort wins (stable OrderBy).

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| SlackLimit | integer (int32), days of total slack, inclusive upper bound | yes | 0 (record / UI add); xlsx empty → 0 | UI: ≥0 else DataValidationException "Slack Limit must be equal or greater than 0"; int.MaxValue = "Max" catch-all band, not editable in grid | src/Zametek.Common.ProjectPlan/Settings/ActivitySeverityModel.cs:6; ManagedActivitySeverityViewModel.cs:43-54; Messages.resx:195-196; GraphSettingsManagerView.axaml:144-212; XlsxScenarioFileImporter.cs:327 |
| CriticalityWeight | decimal (double) | yes | 0.0 (record/add); xlsx empty → 0.0 | UI ≥0 | ActivitySeverityModel.cs:8; ManagedActivitySeverityViewModel.cs:57-68; Messages.resx:180-181; XlsxScenarioFileImporter.cs:328 |
| FibonacciWeight | decimal (double) | yes | 0.0 (record/add); xlsx empty → 0.0 | UI ≥0 | ActivitySeverityModel.cs:10; ManagedActivitySeverityViewModel.cs:71-82; Messages.resx:189-190; XlsxScenarioFileImporter.cs:329 |
| ColorFormat.A/R/G/B | integer (byte 0-255) ×4, ARGB | yes | record: all 0; UI add: random colour (ColorHelper.Random); xlsx empty → ColorHelper.None() | byte range | ActivitySeverityModel.cs:12; src/Zametek.Common.ProjectPlan/Display/ColorFormatModel.cs; GraphSettingsManagerViewModel.cs:139; XlsxScenarioFileImporter.cs:330 |
| Band | SlackLimit | CriticalityWeight | FibonacciWeight | Colour | Colour |
| Black | 1 | 4.0 | φ³ | ColorHelper.Black | ColorHelper.Black |
| Red | 9 | 3.0 | φ² | Red | Red |
| Gold | 25 | 2.0 | φ¹ | Gold | Gold |
| Green | int.MaxValue | 1.0 | φ⁰=1 | Green | Green |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| scenario severity list (via GraphSettings) | [[ENT-03 Scenario\|ENT-03 Scenario]] | 1 : 0..* (desktop ≥1) | owns | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:16; src/Zametek.Common.ProjectPlan/Settings/GraphSettingsModel.cs:6 |
| classifies by TotalSlack | [[ENT-04 Activity\|ENT-04 Activity]] | 1 band : 0..* activities (derived, not stored) | references | SlackColorFormatLookup.cs:26-48; ActivitySeverityLookup.cs:25-67 |
| feeds risk metrics | [[ENT-12 Metrics\|ENT-12 Metrics]] | n : 1 | references | src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:225-240; src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:111-130 |

## Invariants
- Desktop list always has one band with SlackLimit = int.MaxValue; re-added after load and remove (GraphSettingsManagerViewModel.cs:177,301,321-342).
- Band match: first band (ascending SlackLimit) with totalSlack ≤ SlackLimit (SlackColorFormatLookup.cs:36-45; ActivitySeverityLookup.cs:32-38).
- No TotalSlack (null) or no band matched: colour opaque black ARGB(255,0,0,0) (SlackColorFormatLookup.cs:31-33,47); weights 1.0 (ActivitySeverityLookup.cs:27-30,39,51,61).
- Risk denominator = weight of band with smallest SlackLimit (ActivitySeverityLookup.cs:42-45,64-67; MetricsHelper.cs:15,36,134,157). Empty list → Aggregate throws; prevented by CompleteGraphSettings filling defaults when list empty on load (ProjectScenarioHelper.cs:668-691; CoreViewModel.cs:1760).
- Weights/limit ≥0 enforced only in UI setters; file/xlsx/zpp values not validated (no check found in PlanCheck).
- Severity change re-colours graphs and recomputes risk metrics without recompile (docs/ARCHITECTURE.md:47; CoreViewModel.cs:2684; GraphPresentationBuilder.cs:8,21,56).

## Lifecycle
- Created: new scenario defaults (SettingServiceBase.cs:288); UC14 Add (random colour) / Duplicate (GraphSettingsManagerViewModel.cs:124-152,189-224); UC03 import replaces defaults when sheet has rows (ProjectScenarioHelper.cs:643-663); UC01/UC05 load, empty list → defaults (ProjectScenarioHelper.cs:668-691).
- Changed: UC14 inline edit of SlackLimit (except Max band), weights, colour → AreSettingsUpdated → core GraphSettings (ManagedActivitySeverityViewModel.cs:125-136; GraphSettingsManagerViewModel.cs:226-260).
- Removed: UC14 Remove selected; Max band recreated if removed (GraphSettingsManagerViewModel.cs:154-187).
- Old files: v0_1_0 ArrowGraphSettings severities upgraded in v0_5_0 Converter (src/Zametek.Data.ProjectPlan/v0_5_0/Converter.cs:14-33).
- No states.

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC14 Configure Activity Severities\|UC14]] | maintain bands |
| [[UC16 Review Gantt Chart\|UC16]] | Gantt bar colour by slack (GanttChartManagerViewModel.cs:376) |
| [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] | arrow/vertex graph node/edge colour (GraphPresentationBuilder.cs:21,56) |
| [[UC20 Review Project and Resource Metrics\|UC20]] | Criticality/Fibonacci + geometric risk metrics (MetricsHelper.cs:225-240) |
| [[UC28 Compile Project from Command Line\|UC28]] | CLI/server metrics + graph exports use scenario severities (CoreViewModel.cs:395,2520) |
| [[UC29 Generate Reports from Command Line\|UC29]] | CLI/server metrics + graph exports use scenario severities (CoreViewModel.cs:395,2520) |
| [[UC33 Submit Compile Job via API\|UC33]] | CLI/server metrics + graph exports use scenario severities (CoreViewModel.cs:395,2520) |
| [[UC01 Open Project File\|UC01]] | load/save |
| [[UC02 Save Project File\|UC02]] | load/save |
| [[UC05 Recover Unsaved Work\|UC05]] | load/save |
| [[UC03 Import Project Scenario\|UC03]] | Excel ActivitySeverities sheet |
| [[UC04 Export Project Scenario to Excel\|UC04]] | Excel ActivitySeverities sheet |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | zpp GraphSettings.ActivitySeverities |
| [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] | Excel workbook sheet |
| [[SI03.04.ChartAndGraphExport\|SI03.04]] | graph/chart export colours |

## Notes
- Implementation: `src/Zametek.Data.ProjectPlan/v0_1_0/Settings/ActivitySeverityModel.cs` `v0_1_0.ActivitySeverityModel (ColorFormat nullable) in ArrowGraphSettings`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_3_0/Settings/ActivitySeverityModel.cs` `v0_3_0.ActivitySeverityModel`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_5_0/Settings/GraphSettingsModel.cs` `v0_5_0.GraphSettingsModel.ActivitySeverities`
- Doc note: docs/zpp.schema.json:357-366 — no min/max, no required; code UI enforces ≥0 only.
- Doc note: docs/TODO.md:473 — says docs should define "critical" (slack 0 or critical band); no definition in code beyond lowest-SlackLimit band = critical weight.
- Doc note: ProjectScenarioHelper.cs:666 cites docs/PROJECT-FILE.md for omittable lists; PROJECT-FILE.md has no ActivitySeverities mention (grep empty).
