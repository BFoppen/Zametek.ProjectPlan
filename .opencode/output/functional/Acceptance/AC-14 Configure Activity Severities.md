# AC-14 Configure Activity Severities

Acceptance criteria of [[UC14 Configure Activity Severities|UC14]]. Overview: [[ACCEPTANCE]].

## AC-14.01 Severity edit requests compile

| Field | Value |
|---|---|
| Kind | main |
| Given | an open scenario |
| When | Planner adds, duplicates, removes or edits a band (each path ends in UpdateGraphSettingsToCore, GraphSettingsManagerViewModel.cs:226-257, which sets core.GraphSettings) |
| Then | CompilationRequestRevision moves (compile requested) |
| Rules | [[Derivations#BR-043 Compile Input Changes\|BR-043]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/RevisionCounterTests.cs:191:CompilationRequestRevision_Given_AChangeOfWhatACompilationReads_Then_ItMoves |
| Channel | UI |

## AC-14.02 Bands feed criticality risk

| Field | Value |
|---|---|
| Kind | main |
| Given | bands slack<=0 weight 1.0, <=5 weight 0.8, <=10 weight 0.6 |
| When | risk metrics built for two activities with slack 0 and 5 |
| Then | criticality risk = 1.8 / 2.0 = 0.9 (range 0.89-0.91); two activities with slack 0 -> 1.0 |
| Rules | [[Derivations#BR-053 Slack Severity Band\|BR-053]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/MetricManagement/MetricsHelperTests.cs:161:CalculateCriticalityRisk_Given_MixedSlack_Then_ReturnsExpectedRatio; test/Zametek.ViewModel.ProjectPlan.Tests/MetricManagement/MetricsHelperTests.cs:150:CalculateCriticalityRisk_Given_AllCriticalActivities_Then_ReturnsOne |
| Channel | all |

## AC-14.03 Add band

| Field | Value |
|---|---|
| Kind | alternative |
| Given | severity grid |
| When | Planner clicks add |
| Then | new band with SlackLimit 0, weights 0, random colour (GraphSettingsManagerViewModel.cs:133-140), stored to core |
| Rules | - |
| Evidence | no test |
| Channel | UI |

## AC-14.04 Duplicate band

| Field | Value |
|---|---|
| Kind | alternative |
| Given | one band selected |
| When | Planner clicks duplicate |
| Then | deep copy of the band added with new Id (GraphSettingsManagerViewModel.cs:195-212); same slack limit allowed, nothing checks duplicates |
| Rules | - |
| Evidence | no test |
| Channel | UI |

## AC-14.05 Negative value rejected

| Field | Value |
|---|---|
| Kind | error |
| Given | severity grid |
| When | Planner types -1 into slack limit, criticality weight or Fibonacci weight |
| Then | DataValidationException, cell keeps old value: "Slack Limit must be equal or greater than 0" / "Criticality Weight ..." / "Fibonacci Weight ..." (ManagedActivitySeverityViewModel.cs:48-79) |
| Rules | [[Validations#BR-111 Severity Values Not Negative\|BR-111]] |
| Evidence | no test |
| Channel | UI |

## AC-14.06 Max band re-added after delete

| Field | Value |
|---|---|
| Kind | edge |
| Given | grid holds the Max band (SlackLimit int.MaxValue) |
| When | Planner removes it |
| Then | CheckForMaxSlackLimit adds a default Max band (weights 1.0, green) back, then settings stored (GraphSettingsManagerViewModel.cs:177,321-342) |
| Rules | [[Constraints#BR-112 Catch-All Severity Band Always Present\|BR-112]] |
| Evidence | no test |
| Channel | UI |

## AC-14.07 Empty severity list gets defaults

| Field | Value |
|---|---|
| Kind | edge |
| Given | a scenario file with empty GraphSettings (no severities, no formats) |
| When | scenario loaded, compiled, risk metrics built |
| Then | severities, edge and node formats = defaults; no compile errors; Criticality risk not null |
| Rules | [[Derivations#BR-113 Default Severity Bands\|BR-113]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelGraphSettingsTests.cs:15:ProcessProjectScenario_Given_NoGraphSettings_Then_TheDefaultOnesAndTheRiskMetrics |
| Channel | all |

## AC-14.08 Stored severities kept on load

| Field | Value |
|---|---|
| Kind | edge |
| Given | file with one severity (Max, weights 2.0 / 3.0) and no formats |
| When | scenario loaded |
| Then | severities = that one band; formats = defaults |
| Rules | [[Derivations#BR-113 Default Severity Bands\|BR-113]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/Core/CoreViewModelGraphSettingsTests.cs:35:ProcessProjectScenario_Given_SeveritiesAndNoFormats_Then_KeepsTheSeveritiesAndTakesTheDefaultFormats |
| Channel | all |
