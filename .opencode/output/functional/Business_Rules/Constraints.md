# Constraints

Business rules of category **constraint**. Overview: [[RULES]].

## BR-003 CLI Option Combinations

| Field | Value |
|---|---|
| Category | constraint |
| Rule | --input and --import are mutually exclusive; --scenario and --list-scenarios need --input and exclude each other; --compile-timeout may not be negative (0 = no limit); --now must be a date-time with an explicit offset or Z; a chart directory needs its size option and each size value must be >= 1; every export directory must exist before anything is written. |
| Formula / condition | !(input && import); (scenario \|\| list) => input; !(scenario && list); compileTimeout >= 0; now matches s_NowFormats; dir => size; size[i] >= 1; Directory.Exists(dir) |
| Enforced in | CLI (before the job runs) |
| On violation | exit 2 (Message_SpecifyEitherOptionNotBoth, Message_OptionsOnlyValidWithOption, Message_OptionCannotBeNegative, Message_OptionMustBeADateTimeWithOffset, Message_OptionRequiredWithOption, Message_OptionSizeMustBePositive); missing directory -> InvalidOperationException -> exit 1 (Message_DirectoryDoesNotExist) |
| Applies to | [[UC28 Compile Project from Command Line\|UC28]], [[UC29 Generate Reports from Command Line\|UC29]], [[UC30 Simulate from Command Line\|UC30]], [[SI02.01.CompileCommand\|SI02.01]], [[SI02.02.ImportCommand\|SI02.02]], [[SI02.03.ListScenariosCommand\|SI02.03]], [[SI02.04.OutputOptions\|SI02.04]], [[SI02.05.SimulateCommand\|SI02.05]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Program.cs:275-353:ValidateOptions; src/Zametek.ProjectPlan.CommandLine/Program.cs:355-375:RequireSize; src/Zametek.ProjectPlan.CommandLine/Program.cs:399-406:RequireDirectory; src/Zametek.ProjectPlan.CommandLine/Program.cs:444-452:TryParseNow |

- Doc note: missing export directory gives exit 1, not 2 (it throws InvalidOperationException, not UsageException).

## BR-004 Client Mode Option Rules

| Field | Value |
|---|---|
| Category | constraint |
| Rule | --server and --local exclude each other; --local ignores ZPP_SERVER; a blank ZPP_SERVER is ignored. --server must be http/https with no userinfo, query or fragment, or unix:<path>. --api-key-file, --allow-key-over-http and --server-timeout need a server. --server-timeout may not be negative (0 = no limit). An MS Project import (.mpp/.xml) cannot be sent to a server. An empty key file is refused. |
| Formula / condition | !(local && server); serverTimeout >= 0; serverOnlyOption => server; import is MicrosoftProject && server => refuse |
| Enforced in | CLI (client mode, before any request) |
| On violation | exit 2 (Message_SpecifyEitherOptionNotBoth, Message_OptionCannotBeNegative, Message_OptionOnlyValidWithServer, Message_ServerNotValid, Message_ServerCannotImport / Message_ServerFromEnvironmentCannotImport, Message_FileIsEmpty) |
| Applies to | [[UC31 Run Job on Remote Server\|UC31]], [[SI02.06.ClientMode\|SI02.06]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Client/ClientSettingsHelper.cs:21-118:Resolve; src/Zametek.ProjectPlan.CommandLine/Client/ClientSettingsHelper.cs:123-154:ParseServer; src/Zametek.ProjectPlan.CommandLine/Client/ClientSettingsHelper.cs:157-174:ResolveApiKey |

## BR-015 Client Busy Retry With Back-Off

| Field | Value |
|---|---|
| Category | constraint |
| Rule | On 503 that is not job-timeout, the client waits Retry-After (at least 1 s; 5 s when absent or unreadable), doubled per try (max 10 doublings), capped at max(30 s, server value), plus up to 25 % random jitter, and gives up when the total wait would pass 2 minutes. job-timeout, 401, 3xx (redirects not followed) and other refusals are not retried. |
| Formula / condition | given = said>=0 ? max(said,1s) : 5s; ceiling = max(given,30s); wait = min(given * 2^min(tries,10), ceiling) * (1 + 0.25*jitter); stop if elapsed + wait > 120 s |
| Enforced in | CLI (client mode) |
| On violation | exit 5, Message_ServerStayedBusy ("The server at {0} was still busy after {1} seconds, so the job did not run."); warning log per retry |
| Applies to | [[UC31 Run Job on Remote Server\|UC31]], [[SI02.06.ClientMode\|SI02.06]], [[SI01.01.CompileProject\|SI01.01]], [[SI01.02.ListScenarios\|SI01.02]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:32:BusyLimit; src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:56-62:s_DefaultRetryAfter; src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:394-522:PostAsync; src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:555-586:GetRetryAfter/GetBackOff |

## BR-031 Every-Day Rule Cleared In Dialog

| Field | Value |
|---|---|
| Category | constraint |
| Rule | In the holiday dialog a rule that would make every day a holiday with no end (DAILY with INTERVAL<=1, WEEKLY with all 7 days, MONTHLY with all month days; no COUNT/UNTIL) is replaced by an empty rule (no recurrence). Files, imports and zpp do not apply this filter (commented out in core); such a rule leads to R7 P0080 under CustomCalendar. |
| Formula / condition | IsRecurrenceRuleEveryDay(rule) -> rule = empty |
| Enforced in | UI (holiday dialog only) |
| On violation | silent: rule becomes empty |
| Applies to | [[ENT-09 Holiday\|ENT-09]], [[UC13 Maintain Holidays and Working Days\|UC13]] |
| Source | src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayEditViewModel.cs:629-636; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/RecurrenceRuleHelper.cs:12-44:IsRecurrenceRuleEveryDay; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1080-1089 (commented-out filter) |

## BR-040 Calendar Work Stops On Cancel

| Field | Value |
|---|---|
| Category | constraint |
| Rule | In zpp/serve jobs, when the job runs out of time or is cancelled the calendar reads no more rules and takes every unread day as a working day; the job then stops after the step and stores no output from it. The desktop does not set this. |
| Formula / condition | WorkCancellation.IsCancellationRequested -> remaining days = working days |
| Enforced in | zpp/serve job |
| On violation | job ends (timeout/cancel); no output stored |
| Applies to | [[UC28 Compile Project from Command Line\|UC28]], [[UC31 Run Job on Remote Server\|UC31]], [[SI01.01.CompileProject\|SI01.01]], [[SI02.01.CompileCommand\|SI02.01]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:682-693:WorkCancellation; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:169-173,279-283,357-361; src/Zametek.Engine.ProjectPlan/JobRunner.cs:345 |

## BR-046 Stale Results Are Dropped Or Flagged

| Field | Value |
|---|---|
| Category | constraint |
| Rule | A compile works on a snapshot. Its result is dropped when another scenario was loaded since the snapshot, or a newer snapshot already published. If inputs changed during the compile, the result is still published (newest available) but outputs are flagged stale, and with Auto Compile on the plan is compiled again. Output build (graphs, series, metrics) is likewise discarded if the compilation it was built from is no longer current. |
| Formula / condition | publish iff ScenarioRevision unchanged AND snapshot.Ticket > publishedTicket; HasStaleOutputs = inputRevision != snapshot.InputRevision |
| Enforced in | compile (UI) |
| On violation | silent drop / stale flag |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2331-2353:RunCompile; src/Zametek.ViewModel.ProjectPlan/Core/CompilationScheduler.cs:64-80:HasMovedOnSince/TryClaimPublication; src/Zametek.ViewModel.ProjectPlan/Core/CompilationScheduler.cs:89-118:TakeSnapshot; src/Zametek.ViewModel.ProjectPlan/Core/CompilationScheduler.cs:219-250:Drain; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:336-370:RunBuildCascade |

## BR-052 Compile Writes Only Calculated Values

| Field | Value |
|---|---|
| Category | constraint |
| Rule | Publishing a compile writes to each live activity only allocated resources, resource dependencies, successors, EST, LFT and free slack, and marks every activity compiled. User inputs are never changed by a compile. A committed edit marks the activity uncompiled (unless edits are muted). |
| Formula / condition | - |
| Enforced in | compile |
| On violation | ArgumentException when compiled copy id != activity id |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:1407-1435:SetCompiledValues; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:177-181,550-555:SetAsCompiled; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:1451-1475:EndEdit; src/Zametek.ViewModel.ProjectPlan/Core/PlanGraph.cs:553 |

## BR-057 No Self Dependency

| Field | Value |
|---|---|
| Category | constraint |
| Rule | An activity cannot list its own id in its dependencies or planning dependencies. |
| Formula / condition | id ∉ parsed ids (check skipped when activity id = 0) |
| Enforced in | UI |
| On violation | UI: whole text ignored silently (Label_SelfDependency "Self dependency" computed but not shown). Not checked on Excel / zpp import (no check found; engine has no self-loop check - grep "self" in G gave nothing; a self link would surface as compile error, TBD which). |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/DependenciesStringValidationRule.cs:56-66:Validate; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:621-627:DependenciesString; src/Zametek.Resource.ProjectPlan/Labels.resx:615-616:Label_SelfDependency |

## BR-059 Dependency Must Reference Existing Activity

| Field | Value |
|---|---|
| Category | constraint |
| Rule | Every id in dependencies or planning dependencies must be the id of an activity in the scenario. Not checked at input; compile refuses the plan. |
| Formula / condition | dep ∈ ActivityIds for all dep ∈ Dependencies ∪ PlanningDependencies |
| Enforced in | compile (UI, CLI, API) |
| On violation | compile error P0010 "Invalid activity dependencies:" then per id "<id> is invalid but referenced by: <ids>"; no schedule computed (compile stops after pre-compilation errors) |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]], [[UC15 Compile Schedule\|UC15]], [[SI01.01.CompileProject\|SI01.01]], [[SI02.01.CompileCommand\|SI02.01]] |
| Source | G Builders/VertexGraphBuilder.cs:1459-1467:AddPreCompilationErrors; G State/VertexGraphState.cs:48:InvalidDependencies; G Engines/GraphCompilationErrorFormatter.cs:16-37:BuildInvalidDependenciesErrorMessage; G Compilers/VertexGraphCompiler.cs:250-259:Compile; G Properties/Resources.resx:183,210; GP Enums/GraphCompilationErrorCode.cs:14-17:P0010; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:725-737 |

## BR-060 No Circular Dependencies

| Field | Value |
|---|---|
| Category | constraint |
| Rule | Dependencies (incl. planning) must not form a cycle. Not prevented at input; compile refuses the plan. |
| Formula / condition | no strongly connected component of size >1 in the dependency graph (dummies ignored) |
| Enforced in | compile |
| On violation | compile error P0020 "Circular activity dependencies:" then each cycle "a -> b -> ..." |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]], [[UC15 Compile Schedule\|UC15]] |
| Source | G Builders/VertexGraphBuilder.cs:779-782:FindStrongCircularDependencies; G Builders/VertexGraphBuilder.cs:1469-1475:AddPreCompilationErrors; G Engines/GraphCompilationErrorFormatter.cs:39-52; G Properties/Resources.resx:171; GP Enums/GraphCompilationErrorCode.cs:19-22 |

## BR-063 Minimum Free Slack Excludes Maximum Latest Finish

| Field | Value |
|---|---|
| Category | constraint |
| Rule | An activity cannot have both a minimum free slack and a maximum latest finish time. |
| Formula / condition | NOT (MinimumFreeSlack.HasValue AND MaximumLatestFinishTime.HasValue) |
| Enforced in | UI (field error); compile |
| On violation | UI: value is still stored; error "Cannot set Minimum FS and Maximum LFT at the same time" on MFS, MES, MES date, MLF, MLF date fields. Compile: P0030 "Invalid activity constraints:" + "<id> -> Cannot set MinimumFreeSlack and MaximumLatestFinishTime at the same time"; no schedule. |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ConstraintsValidationRule.cs:5-16:ValidateMinimumFreeSlack; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:386-423:Validate; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:1097-1115:MinimumFreeSlack; G Extensions/ConstraintChecker.cs:22-28:FindInvalidPreCompilationConstraints; G Builders/VertexGraphBuilder.cs:1477-1483; G Properties/Resources.resx:168-169; src/Zametek.Resource.ProjectPlan/Labels.resx:Label_CannotSetMinimumFreeSlackAndMaximumLatestFinishTimeAtSameTime |

## BR-064 Constraint Window Fits Duration

| Field | Value |
|---|---|
| Category | constraint |
| Rule |  Also:  |
| Formula / condition | MLF − MES ≥ Duration (compile: MES + Duration ≤ MLF; same condition) |
| Enforced in | UI (field error, re-checked on constraint and duration / estimate edits); compile; UI (ApplyEstimates -> ValidateDuration; constraint cells) |
| On violation | UI: value stored; error "Minimum EST to Maximum LFT must be >= Duration" on Duration, MostLikely, MES, MES date, MLF, MLF date. Compile: P0030 with "<id> -> (MinimumEarliestStartTime + Duration) must be greater than MaximumLatestFinishTime"; checked only if R8 passed for that activity; no schedule.; Label_MinimumEarliestStartTimeToMaximumLatestFinishTimeMustBeGreaterThanOrEqualToDuration "Minimum EST to Maximum LFT must be >= Duration" on Duration, MostLikely, MES (+date), MLF (+date) cells; value still stored. Not checked on file load/import. |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC08 Estimate Activities\|UC08]], [[UC09 Define Dependencies and Constraints\|UC09]], [[UC15 Compile Schedule\|UC15]]; [[ENT-04 Activity\|ENT-04]], [[UC08 Estimate Activities\|UC08]], [[UC09 Define Dependencies and Constraints\|UC09]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ConstraintsValidationRule.cs:18-30:ValidateDuration; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:290-293:ValidateDuration; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:386-411:Validate; G Extensions/ConstraintChecker.cs:30-37; G Properties/Resources.resx:207-208; GP Enums/GraphCompilationErrorCode.cs:24-27:P0030; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:313:ApplyEstimates; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:347-350:NormaliseEstimates remark; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:650 |

- Doc note: engine text G Properties/Resources.resx:208 says "(MES + Duration) must be greater than MLF" - it reads inverted; the code errors when MES + Duration > MLF.

## BR-075 Estimate Ordering Rule

| Field | Value |
|---|---|
| Category | constraint |
| Rule | Estimates always satisfy 0 <= O <= ML <= P. An O or P out of this range is moved to the nearest allowed value (clamped), not rejected. |
| Formula / condition | ML' = max(0, ML); O' = clamp(O ?? ML', 0, ML'); P' = max(P ?? ML', ML') |
| Enforced in | UI (O/P/ML setters); file load / import / paste (NormaliseEstimates); Excel export; simulation input (PlanGraph.EstimatesOf); engine DurationEstimate ctor throws |
| On violation | UI: value clamped + field error (see R4); load/import: silently clamped, no message; engine ctor: ArgumentOutOfRangeException, caught in PlanGraph.EstimatesOf -> fixed estimate of Duration clamped to 0..100000 |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC08 Estimate Activities\|UC08]], [[UC01 Open Project File\|UC01]], [[UC03 Import Project Scenario\|UC03]], [[UC21 Run Monte Carlo Simulation\|UC21]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/EstimateHelper.cs:3-11:EstimateHelper; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/EstimateHelper.cs:48-63:Effective; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:352-369:NormaliseEstimates; src/Zametek.ViewModel.ProjectPlan/Core/PlanGraph.cs:584-599:EstimatesOf; G Zametek.Maths.Graphs.Primitives/Entities/DurationEstimate.cs:24-45; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:133,698 |

- Doc note: docs/zpp.schema.json:185-206 declares `minimum: 0` for MostLikely/Optimistic/Pessimistic; code does not reject, it clamps (schema description says "A value below 0 is 0", "A value above ML is ML", "below ML is ML" - consistent).

## BR-077 Negative Most Likely Becomes Zero

| Field | Value |
|---|---|
| Category | constraint |
| Rule | A most likely duration below 0 is stored as 0, without an error message. |
| Formula / condition | ML' = max(0, ML) |
| Enforced in | UI (MostLikelyDuration setter); file load / import (NormaliseEstimates) |
| On violation | silent clamp to 0 |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC08 Estimate Activities\|UC08]], [[UC01 Open Project File\|UC01]], [[UC03 Import Project Scenario\|UC03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:857-861:MostLikelyDuration; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:356:NormaliseEstimates; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/EstimateHelper.cs:53; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:319 |

## BR-091 Project Always Has A Scenario

| Field | Value |
|---|---|
| Category | constraint |
| Rule | At runtime a project holds at least one scenario. Loading a file with no nodes, a new project, and removing the last scenario all create a scenario named "Base" at the root. After removing the loaded scenario, the most recently modified remaining scenario is loaded instead. |
| Formula / condition | Nodes.Count == 0 -> add File node "Base"; removed current -> load max(ModifiedOn) non-folder |
| Enforced in | file load; UI remove |
| On violation | silent creation / reload |
| Applies to | [[ENT-01 Project\|ENT-01]], [[ENT-02 Scenario Node\|ENT-02]], [[UC01 Open Project File\|UC01]], [[UC25 Organise Scenarios\|UC25]], [[UC26 Switch Active Scenario\|UC26]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2395-2421:ProcessProject; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1333-1383:RemoveProjectScenarioNodeAsync; src/Zametek.Resource.ProjectPlan/Labels.resx:819:Label_BaseNode |

## BR-101 Atomic File Write

| Field | Value |
|---|---|
| Category | constraint |
| Rule | Project save, export and recovery copy are written to a `.tmp` file, then swapped in, with retries for 2 s (pause 100 ms). Only if no temp file can be made or the swap keeps failing is the target overwritten in place (logged warning only). Save with empty filename is refused. |
| Formula / condition | write tmp -> Replace/Move, retry <= 2 s |
| Enforced in | file save; export; recovery copy |
| On violation | empty name: error dialog "Empty filename"; in-place write: WroteInPlace event, log warning |
| Applies to | [[ENT-01 Project\|ENT-01]], [[ENT-14 Recovery Copy\|ENT-14]], [[UC02 Save Project File\|UC02]], [[UC04 Export Project Scenario to Excel\|UC04]], [[SI03.01.ProjectFileZpp\|SI03.01]], [[SI03.07.RecoveryCopies\|SI03.07]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Files/FileStreamHelper.cs:12-22,46-69,135,204-253:SaveAsync/Write/PutInPlace; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:750-756:SaveProjectFileInternalAsync; src/Zametek.Resource.ProjectPlan/Messages.resx:183 |

## BR-104 Cut Paste Not Into Own Subtree

| Field | Value |
|---|---|
| Category | constraint |
| Rule | Cut nodes cannot be pasted into themselves or into one of their own sub-folders. Multi-node actions (remove, cut, copy, duplicate) act only on the top-most selected nodes. |
| Formula / condition | action == Cut && destination within subtree(sources) -> refuse |
| Enforced in | UI paste |
| On violation | InvalidOperationException "Cut nodes cannot be pasted into themselves or their own subfolders" (error dialog) |
| Applies to | [[ENT-02 Scenario Node\|ENT-02]], [[UC25 Organise Scenarios\|UC25]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1548-1556:PasteNodes; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioNodeHelper.cs:203-232:IsWithinSubtree; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioNodeHelper.cs:104-149; src/Zametek.Resource.ProjectPlan/Messages.resx:360 |

## BR-105 Folders Hold No Scenario

| Field | Value |
|---|---|
| Category | constraint |
| Rule | A folder node has no scenario data and can never be tracked; reading IsTracked on a folder gives false. Only file nodes are saved to Files and selectable by CLI name/id. |
| Formula / condition | IsFolder -> Scenario/File/IsTracked set refused; IsTracked == false |
| Enforced in | UI; CLI scenario selector |
| On violation | InvalidOperationException "Cannot track a project scenario file from a folder node: {id}" (and similar for set/get scenario) |
| Applies to | [[ENT-02 Scenario Node\|ENT-02]], [[UC25 Organise Scenarios\|UC25]], [[UC27 Compare Tracked Scenarios\|UC27]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ManagedNodeViewModel.cs:188-239; src/Zametek.Engine.ProjectPlan/Miscellaneous/ScenarioSelector.cs:21; src/Zametek.Resource.ProjectPlan/Messages.resx:354 |

## BR-112 Catch-All Severity Band Always Present

| Field | Value |
|---|---|
| Category | constraint |
| Rule | The severity list in the desktop always has one band with slack limit "Max" (int.MaxValue). If it is removed or missing after load, a default Max band (weights 1.0, green) is added back. Its slack cell cannot be typed into; weights and colour can be edited. |
| Formula / condition | exists s: s.SlackLimit = int.MaxValue |
| Enforced in | UI (after remove, after load) |
| On violation | silent re-add of default Max band |
| Applies to | [[ENT-10 Activity Severity\|ENT-10]], [[UC14 Configure Activity Severities\|UC14]] |
| Source | src/Zametek.ViewModel.ProjectPlan/GraphSettingsManagement/GraphSettingsManagerViewModel.cs:321-342:CheckForMaxSlackLimit; :177:RemoveManagedActivitySeveritiesAsync; :301 (load) |

## BR-116 Risk Metric Scope

| Field | Value |
|---|---|
| Category | constraint |
| Rule | Risk metrics count only non-dummy activities that are not marked "has no risk", and are computed only when the plan has activities and compiled without errors; otherwise all risk values are empty (null). |
| Formula / condition | activities = all where !IsDummy && !HasNoRisk; hasCompilationErrors or none -> RisksModel() |
| Enforced in | compile |
| On violation | metrics left empty |
| Applies to | [[ENT-12 Metrics\|ENT-12]], [[ENT-04 Activity\|ENT-04]], [[UC20 Review Project and Resource Metrics\|UC20]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:108-135:BuildRiskMetrics; src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:231:CalculateProjectRisks; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2513-2521:BuildRiskMetrics |

## BR-123 Financial Metrics Need Clean Compile

| Field | Value |
|---|---|
| Category | constraint |
| Rule | Cost, billing, margin, effort and per-resource metrics are computed only when there are resource series and the plan compiled without errors; otherwise all are empty. Per-resource rows are ordered by resource display order desc, then id desc; the implicit/spare resource has no resource id. |
| Formula / condition | hasCompilationErrors \|\| no series -> empty models; ResourceId = id == 0 ? null : id |
| Enforced in | compile |
| On violation | metrics left empty |
| Applies to | [[ENT-12 Metrics\|ENT-12]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:137-190:BuildFinancialMetrics |

## BR-135 Simulation Outputs Need A Result

| Field | Value |
|---|---|
| Category | constraint |
| Rule | Simulation chart, CSV or workbook outputs of a job need a result: a run in the job or a stored summary. The Iterations CSV/sheet only exists for a run in the current session, and a sheet holds at most 1 048 575 iterations. |
| Formula / condition | outputs requested && !RunSimulation -> SimulationSummary != null; Iterations sheet: IterationCount < 1 048 576 |
| Enforced in | CLI / API job; UI export |
| On violation | SimulationFailure.NoResult "The plan has no simulation result to make the outputs from, and the simulation was not asked to run." (src/Zametek.Resource.ProjectPlan/Messages.resx:150); sheet: InvalidOperationException "The result has {0} iterations, and a sheet of Excel has room for {1}." (src/Zametek.Resource.ProjectPlan/Messages.resx:882), error dialog |
| Applies to | [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC22 Review and Export Simulation Results\|UC22]], [[UC30 Simulate from Command Line\|UC30]], [[UC31 Run Job on Remote Server\|UC31]] |
| Source | src/Zametek.Engine.ProjectPlan/JobRunner.cs:817-821; src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:679; src/Zametek.ViewModel.ProjectPlan/Simulation/XlsxSimulationSheets.cs:31,245-252:WriteIterations |

## BR-139 Explicit Target Resource Opt-In

| Field | Value |
|---|---|
| Category | constraint |
| Rule | An explicit-target resource only takes activities that name it in their target resources. An activity without targets can only use non-explicit resources; an activity with targets uses only the resources it names (explicit or not). |
| Formula / condition | usable(b) = targeted ? b.Id in TargetResources : !b.IsExplicitTarget |
| Enforced in | compile (resource scheduler) |
| On violation | activity waits for a usable resource; see R6 when none exists |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[ENT-04 Activity\|ENT-04]], [[UC10 Maintain Resources\|UC10]], [[UC12 Assign Resources and Work Streams\|UC12]], [[UC15 Compile Schedule\|UC15]] |
| Source | G Zametek.Maths.Graphs.Compilers/Engines/PriorityListResourceScheduler.cs:531-551:UsableBuilders; G .../PriorityListResourceScheduler.cs:613-631:TryScheduleUntargeted; G .../PriorityListResourceScheduler.cs:635-658:TryScheduleTargeted; G Zametek.Maths.Graphs.Primitives/Contracts/IResource.cs:22-26 |

## BR-140 All Explicit Targets Need Targeted Activities

| Field | Value |
|---|---|
| Category | constraint |
| Rule | With finite resources, if every active resource is an explicit target, every non-dummy activity must name at least one target resource. |
| Formula / condition | !infinite && filtered.All(IsExplicitTarget) && Activities.Any(!IsDummy && TargetResources.Count == 0) -> P0040 |
| Enforced in | compile (desktop, CLI, server; engine pre-compilation) |
| On violation | P0040 "All resources are explicit targets, but not all activities have targeted resources"; compile stops, no schedule. |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[ENT-04 Activity\|ENT-04]], [[UC10 Maintain Resources\|UC10]], [[UC12 Assign Resources and Work Streams\|UC12]], [[UC15 Compile Schedule\|UC15]], [[UC28 Compile Project from Command Line\|UC28]], [[UC33 Submit Compile Job via API\|UC33]] |
| Source | G Zametek.Maths.Graphs.Compilers/Builders/VertexGraphBuilder.cs:1485-1494:AddPreCompilationErrors; G Zametek.Maths.Graphs.Compilers/Compilers/VertexGraphCompiler.cs:250-259:Compile; G Zametek.Maths.Graphs.Compilers/Properties/Resources.resx:120-121; G Zametek.Maths.Graphs.Compilers/Builders/VertexGraphBuilder.cs:1076-1081:ValidateActivitiesAgainstResources |

## BR-141 Target Resources Must Be Available

| Field | Value |
|---|---|
| Category | constraint |
| Rule | With finite resources, an AND activity needs every target to be an active resource; an OR or ACTIVE_AND activity needs at least one target to be an active resource. Activities without targets are not checked. |
| Formula / condition | AND: TargetResources \ activeIds != {} -> P0060; OR/ACTIVE_AND: TargetResources ∩ activeIds == {} -> P0060 |
| Enforced in | compile (engine pre-compilation) |
| On violation | P0060 "Unavailable resources for activities:" + list (activity id, missing ids); compile stops, no schedule. |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[ENT-06 Resource\|ENT-06]], [[UC12 Assign Resources and Work Streams\|UC12]], [[UC15 Compile Schedule\|UC15]], [[UC28 Compile Project from Command Line\|UC28]], [[UC33 Submit Compile Job via API\|UC33]] |
| Source | G Zametek.Maths.Graphs.Compilers/Engines/PriorityListResourceScheduler.cs:939-973:GatherUnavailableResources; G Zametek.Maths.Graphs.Compilers/Builders/VertexGraphBuilder.cs:1503-1517:AddPreCompilationErrors; G Zametek.Maths.Graphs.Compilers/Properties/Resources.resx:216-217 |

## BR-147 Phases Only For Indirect Resources

| Field | Value |
|---|---|
| Category | constraint |
| Rule | A resource's InterActivityPhases may only reference work streams flagged as phase; the picker is enabled only when the resource is Indirect and the scenario has phase work streams. On every work stream change, ids no longer existing or no longer phase are dropped silently. Unknown ids in a file give warning notFound (load continues). |
| Formula / condition | InterActivityPhases ⊆ {w \| w.IsPhase} |
| Enforced in | UI; file load / engine (warning) |
| On violation | UI: silently pruned; file: warning notFound "is not the Id of a work stream of the scenario" |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[ENT-08 Work Stream\|ENT-08]], [[UC11 Maintain Work Streams\|UC11]], [[UC12 Assign Resources and Work Streams\|UC12]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/WorkStreamSelectorViewModel.cs:139-153:SetTargetWorkStreams; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:53-65,108-122,315-320:SetWorkStreamSettings; src/Zametek.View.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerView.axaml:561,573; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:194-198:HasPhases; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:316-324; src/Zametek.Resource.ProjectPlan/Messages.resx:273-274 |

## BR-148 Unique Resource And Work Stream Ids

| Field | Value |
|---|---|
| Category | constraint |
| Rule | Resource ids and work stream ids are unique in a scenario. |
| Formula / condition | distinct(Id) |
| Enforced in | file load / engine (PlanCheck); Excel import; UI (next id) |
| On violation | file: duplicateId problem; Excel: duplicate row skipped |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[ENT-08 Work Stream\|ENT-08]], [[UC01 Open Project File\|UC01]], [[UC03 Import Project Scenario\|UC03]], [[UC10 Maintain Resources\|UC10]], [[UC11 Maintain Work Streams\|UC11]] |
| Source | src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:227-236; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:154-166 |

## BR-156 One Tracker Per Day

| Field | Value |
|---|---|
| Category | constraint |
| Rule | An activity has at most one progress tracker per day, a resource at most one timesheet day per day, and a day at most one booking per activity. On load the last entry for a time wins; trackers whose owner id differs from the activity / resource id are ignored. Duplicate bookings for one activity in a file are not rejected: export and the effort series add them. |
| Formula / condition | key (ActivityId, Time); (ResourceId, Time); (ResourceId, Time, ActivityId) |
| Enforced in | UI; file load; import; compile (series) |
| On violation | silent: last wins (lookup by Time); foreign id ignored; import TryAdd keeps first; duplicate bookings summed |
| Applies to | [[ENT-05 Activity Tracker\|ENT-05]], [[ENT-07 Resource Tracker\|ENT-07]], [[UC23 Record Activity Progress\|UC23]], [[UC24 Record Resource Effort\|UC24]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:41-47:ctor; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs:43-50:ctor; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:556:TryAdd; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:533-538; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:654-659; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:703-720; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileExporter.cs:658-669 |

## BR-157 Bookings Only For Plan Activities

| Field | Value |
|---|---|
| Category | constraint |
| Rule | A timesheet booking can only be made for an activity of the plan. A revise rebuilds the bookable activities from the plan and drops bookings for deleted activities. Entries in a file for unknown activities get no effort. |
| Formula / condition | booking.ActivityId in RawActivities |
| Enforced in | UI; compile (series) |
| On violation | UI: cell edit cancelled (CancelEdit); revise: booking dropped; series: entry skipped |
| Applies to | [[ENT-07 Resource Tracker\|ENT-07]], [[UC24 Record Resource Effort\|UC24]], [[UC18 Review Earned Value Chart\|UC18]] |
| Source | src/Zametek.ViewModel.ProjectPlan/TrackingManagement/TimesheetCellViewModel.cs:83-89:PercentageWorked; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceActivitySelectorViewModel.cs:181-236:ReviseTrackers/SetTargets; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:703-707 |
