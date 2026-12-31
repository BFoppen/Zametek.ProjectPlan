# Findings

Problems and risks the code shows today, each with its demonstrable consequence. No severity and no advice: the rebuild weighs them. Outdated docs and test gaps are generated from the Doc notes and the Acceptance files.

| ID | Finding | Kind |
|---|---|---|
| FND-001 | Critical Slack Test Differs Between Engine And Graphs | inconsistency |
| FND-002 | Effort Projection Percentage Base Differs | inconsistency |
| FND-003 | Unknown Target Ids Dropped Without Warning In Desktop | inconsistency |
| FND-004 | GUI Tracked Comparison Uses Stored Metrics | inconsistency |
| FND-005 | Constraint Window Checked Only On Edit | inconsistency |
| FND-006 | Value Ranges Checked Only In UI | inconsistency |
| FND-007 | Simulation Settings Checked Only When A Run Starts | inconsistency |
| FND-008 | Hide Cost And Hide Billing Do Not Mark Scenario Changed | inconsistency |
| FND-009 | Constraint Error Text Inverted | inconsistency |
| FND-010 | Inactive Resource Labelled Disabled | inconsistency |
| FND-011 | Missing Export Directory Exit Code | inconsistency |
| FND-012 | Workbook Import Checked By Extension Only | inconsistency |
| FND-013 | Vary Accept Missing On Info And Scenarios | inconsistency |
| FND-014 | HEAD Runs GET Handler | inconsistency |
| FND-015 | Ready Never Recovers After Warm-Up Failure | inconsistency |
| FND-016 | View Locator Fallback Texts Not In Resources | inconsistency |
| FND-017 | Avalonia Control Types In ViewModel | layering |
| FND-018 | Engine References UI Libraries | layering |
| FND-019 | Dependency Text Error Not Shown | dead-code |
| FND-020 | Graph Image Save Commands Unbound | dead-code |
| FND-021 | Portfolio File Type And Image Unused | dead-code |
| FND-022 | Unused Resource Texts | dead-code |
| FND-023 | Commented Out Scenario Switch Confirmation | dead-code |
| FND-024 | Commented Out Code Blocks In ViewModel | dead-code |
| FND-025 | Splash Cancel Command Unused | dead-code |
| FND-026 | Commented-Out Single View Lifetime | dead-code |
| FND-027 | MSIX Manifest And Project Leftovers | dead-code |
| FND-028 | Unused Busy Cursor Converter | dead-code |
| FND-029 | Unused View String Converters | dead-code |
| FND-030 | Commented-Out Display Order Columns | dead-code |
| FND-031 | Commented-Out Debug Cell Styles | dead-code |
| FND-032 | Commented-Out Week Start Of Holiday Recurrence | dead-code |
| FND-033 | Commented-Out Context Menu Close | dead-code |
| FND-034 | Commented-Out Eye Hide Icon | dead-code |
| FND-035 | Help Main Page Command Unbound | dead-code |
| FND-036 | Selection Handler Duplicated Per Manager | duplication |
| FND-037 | File Stream Helper Duplicated | duplication |
| FND-038 | Duplicate Headless Setting Services | duplication |
| FND-039 | Copy Table Code Repeated Per Grid View | duplication |
| FND-040 | Editable Grid Styles Repeated Per View | duplication |
| FND-041 | Tracking Day Column Classes Duplicated | duplication |
| FND-042 | Sort Comparer And Drop Handler Subclasses Repeated | duplication |
| FND-043 | Graph Color And Line End Helpers Copied | duplication |
| FND-044 | Dependabot Watches Actions Only | supply-chain |
| FND-045 | Release Archives And MSI Unsigned | supply-chain |
| FND-046 | Spectral Dependencies Float | supply-chain |
| FND-047 | Warnings Do Not Fail The Build | known-issue |
| FND-048 | Browser File Dialogs Throw | known-issue |
| FND-049 | Browser Settings Lost On Reload | known-issue |
| FND-050 | Browser Page Without CSP | known-issue |
| FND-051 | Fixed Temporary File Name | known-issue |
| FND-052 | Three Holiday Rule Readers | known-issue |
| FND-053 | Calendar Work Not Cancelled Outside Jobs | known-issue |
| FND-054 | Serve Settings Nested Value Passes | known-issue |
| FND-055 | Client Hides Server Reason After Reset | known-issue |
| FND-056 | Job Slot Held During Slow Download | known-issue |
| FND-057 | MSI Shortcut Key Path In HKCU | known-issue |
| FND-058 | Windows Not Built In CI | known-issue |
| FND-059 | Graph Lines Not Rerouted After Lost Capture | known-issue |
| FND-060 | GraphML Schema Classes In Global Namespace | known-issue |
| FND-061 | Layout Engine Does Not Check The Diagram | known-issue |
| FND-062 | Graph Layout And Raster Work On UI Thread | known-issue |
| FND-063 | Synced Multi Combo Box Workaround | known-issue |
| FND-064 | No Screen Reader Names | known-issue |
| FND-065 | Repo doc differs from code: docs/API.md | outdated-doc |
| FND-066 | Repo doc differs from code: docs/openapi.yaml | outdated-doc |
| FND-067 | Repo doc differs from code: docs/COMMAND-LINE.md | outdated-doc |
| FND-068 | Repo doc differs from code: docs/CLIENT-SERVER-QUICK-START.md | outdated-doc |
| FND-069 | Repo doc differs from code: docs/PROJECT-FILE.md | outdated-doc |
| FND-070 | Repo doc differs from code: docs/ARCHITECTURE.md | outdated-doc |
| FND-071 | Repo doc differs from code: docs/TODO.md | outdated-doc |
| FND-072 | Repo doc differs from code: docs/zpp.schema.json | outdated-doc |
| FND-073 | Repo doc differs from code: docs/RESTFUL-API-GUIDE.md | outdated-doc |
| FND-074 | Repo doc differs from code: docs/BUILDING.md | outdated-doc |
| FND-075 | Untested behaviour in UC01 | test-gap |
| FND-076 | Untested behaviour in UC02 | test-gap |
| FND-077 | Untested behaviour in UC04 | test-gap |
| FND-078 | Untested behaviour in UC06 | test-gap |
| FND-079 | Untested behaviour in UC07 | test-gap |
| FND-080 | Untested behaviour in UC09 | test-gap |
| FND-081 | Untested behaviour in UC10 | test-gap |
| FND-082 | Untested behaviour in UC11 | test-gap |
| FND-083 | Untested behaviour in UC12 | test-gap |
| FND-084 | Untested behaviour in UC13 | test-gap |
| FND-085 | Untested behaviour in UC14 | test-gap |
| FND-086 | Untested behaviour in UC16 | test-gap |
| FND-087 | Untested behaviour in UC17 | test-gap |
| FND-088 | Untested behaviour in UC18 | test-gap |
| FND-089 | Untested behaviour in UC20 | test-gap |
| FND-090 | Untested behaviour in UC22 | test-gap |
| FND-091 | Untested behaviour in UC23 | test-gap |
| FND-092 | Untested behaviour in UC24 | test-gap |
| FND-093 | Untested behaviour in UC25 | test-gap |
| FND-094 | Untested behaviour in UC26 | test-gap |
| FND-095 | Untested behaviour in UC27 | test-gap |
| FND-096 | Untested behaviour in UC32 | test-gap |

## Inconsistencies

### FND-001 Critical Slack Test Differs Between Engine And Graphs

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | Engine marks an activity critical when total slack <= 0; the app graph helper marks it critical only when total slack == 0. GraphPresentationBuilder overwrites the engine flag that the mapper stamped on arrow-graph edges. |
| Consequence | An activity with negative total slack (constraint pushed it late) is critical in the activity grid / engine flags but drawn as non-critical (style, edge label) in the arrow and vertex graphs. |
| Evidence | Zametek.Maths.Graphs 4.2.0 Zametek.Maths.Graphs.Primitives/Entities/Activity.cs:202-207:IsCritical; src/Zametek.ViewModel.ProjectPlan/GraphManagement/GraphSerializer/ModelExtensions.cs:12-15:IsCritical; src/Zametek.ViewModel.ProjectPlan/ProjectPlanMapper.cs:353:ToActivityEdgeModel; src/Zametek.ViewModel.ProjectPlan/GraphManagement/GraphSerializer/GraphPresentationBuilder.cs:26,70,79:ApplyPresentation; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:967:IsCritical |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[CMP-11 Graphs Avalonia\|CMP-11]], [[UC15 Compile Schedule\|UC15]], [[UC19 Inspect Arrow and Vertex Graphs\|UC19]], [[Calculations#BR-051 Slack And Critical Path\|BR-051]] |

### FND-002 Effort Projection Percentage Base Differs

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | Aggregate effort projection % divides by the last plan point value; per-resource and combined effort projection % divide by total working time. All other series points use total working time. |
| Consequence | The overall projected-effort percentage and the per-resource / combined one use different denominators, so the same projected effort can show different percentages in the overall and per-resource tracking charts. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:848:CalculateTrackingSeriesSet; :916:CalculateTrackingSeriesSet (per resource); :1131:CombineResourceTrackingSeries; :263,449,595,745:totalWorkingTime |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[UC18 Review Earned Value Chart\|UC18]], [[UC24 Record Resource Effort\|UC24]], [[Calculations#BR-166 Effort Projection\|BR-166]] |

### FND-003 Unknown Target Ids Dropped Without Warning In Desktop

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | Desktop activity view-model prunes target resource / work-stream ids not in current settings at construction; PlanCheck reports such ids as notFound warnings, but PlanCheck is only called from JobRunner (zpp / serve). |
| Consequence | Opening a file in desktop silently removes unknown target ids from activities (written back), while zpp / serve on the same file report a warning. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:90-106:ctor (UpdateActivityTargetResources/WorkStreams); src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:272,299-300:FindScenarioWarnings/AddUnknown; src/Zametek.Engine.ProjectPlan/JobRunner.cs:285 |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[CMP-02 Engine\|CMP-02]], [[UC01 Open Project File\|UC01]], [[UC12 Assign Resources and Work Streams\|UC12]], [[Validations#BR-097 Unknown Ids And Early Dates Are Warnings\|BR-097]], [[State#BR-149 Removed Resource Or Work Stream Dropped From Targets\|BR-149]] |

### FND-004 GUI Tracked Comparison Uses Stored Metrics

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | BuildTrackedMetrics takes each tracked scenario's stored Metrics and replaces only the current scenario with live core metrics. Only the job path (zpp --compile-tracked / chart) recompiles every tracked scenario. |
| Consequence | In the desktop scenario chart, tracked scenarios other than the current one show the metrics saved at their last compile, which can be stale (e.g. after holiday or today changes); zpp gives fresh values for the same file. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1891-1928:BuildTrackedMetrics; src/Zametek.Engine.ProjectPlan/JobRunner.cs:303-305,693:CompileTrackedScenarios; src/Zametek.ProjectPlan.CommandLine/Options/Options.cs:87:c_CompileTrackedLongName |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[CMP-02 Engine\|CMP-02]], [[UC27 Compare Tracked Scenarios\|UC27]], [[Derivations#BR-106 Tracked Metrics Source\|BR-106]] |

### FND-005 Constraint Window Checked Only On Edit

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | ConstraintsValidationRule.ValidateDuration / ValidateMinimumFreeSlack run only from ManagedActivityViewModel edit paths; constructor skips validation (skipValidation: true). |
| Consequence | A file or import with MLF - MES < Duration loads without the field error; the problem surfaces only as compile error P0030 or after the user edits the cell. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:108-111:ctor; :401,414:Validate; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ConstraintsValidationRule.cs:18-30:ValidateDuration |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[UC08 Estimate Activities\|UC08]], [[UC09 Define Dependencies and Constraints\|UC09]], [[Constraints#BR-064 Constraint Window Fits Duration\|BR-064]] |

### FND-006 Value Ranges Checked Only In UI

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | Resource rates (>= 0) and severity values (>= 0) throw DataValidationException only in view-model setters; the constructors copy model values unchecked. Progress (0..100) and effort (0..200) bounds exist only on the NumericUpDown columns; the Excel importer takes any int above 0. PlanCheck has no check for these fields. |
| Consequence | Negative rates / severity limits and progress > 100 or effort > 200 from a .zpp file or Excel import load and enter cost, billing and tracking calculations without any message. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:44:ctor, :222-233:UnitCost; src/Zametek.ViewModel.ProjectPlan/GraphSettingsManagement/ManagedActivitySeverityViewModel.cs:29:ctor, :50,64,78:setters; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:499-508:ImportWorksheetActivityTrackers, :564:ImportWorksheetResourceTrackers; src/Zametek.View.ProjectPlan/TrackingManagement/DataGridProgressTrackingColumn.cs:75-76; src/Zametek.View.ProjectPlan/TrackingManagement/DataGridTimesheetDayColumn.cs:79-80 |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[CMP-02 Engine\|CMP-02]], [[UC01 Open Project File\|UC01]], [[UC03 Import Project Scenario\|UC03]], [[UC10 Maintain Resources\|UC10]], [[UC14 Configure Activity Severities\|UC14]], [[UC23 Record Activity Progress\|UC23]], [[UC24 Record Resource Effort\|UC24]], [[Validations#BR-111 Severity Values Not Negative\|BR-111]], [[Validations#BR-136 Resource Rates Not Negative\|BR-136]], [[Limits#BR-152 Progress Percentage Range\|BR-152]], [[Limits#BR-153 Effort Percentage Range\|BR-153]] |

### FND-007 Simulation Settings Checked Only When A Run Starts

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | Iterations setter stores any value; FindInvalidSetting checks 1..MaximumSimulationIterations and Modified Beta shape > 0 only at run time (UI) and JobRunner.ValidateSimulation (job). |
| Consequence | Out-of-range iterations or a non-positive shape can be entered, saved and loaded; the error appears only when a run is started. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:842:Iterations; :300-316:FindInvalidSetting; src/Zametek.Engine.ProjectPlan/JobRunner.cs:786-798:ValidateSimulation |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC30 Simulate from Command Line\|UC30]], [[Limits#BR-125 Simulation Iterations Range\|BR-125]], [[Validations#BR-126 Modified Beta Shape Positive\|BR-126]] |

### FND-008 Hide Cost And Hide Billing Do Not Mark Scenario Changed

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | HideCost / HideBilling setters only raise PropertyChanged; every other display setter (ShowDates, UseClassicDates, graph options, ...) calls SetIsProjectScenarioUpdated. Both values are written to the saved model. |
| Consequence | Toggling Hide Cost / Hide Billing alone leaves the scenario unchanged-flagged: no unsaved-changes prompt, and the toggle is lost if the user closes without another edit. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/Core/ProjectScenarioDisplaySettingsViewModel.cs:135-160:HideCost/HideBilling; :71-82:ShowDates; :164-176:ArrowGraphShowNames; :716:BuildModel (HideCost saved) |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[UC02 Save Project File\|UC02]], [[UC20 Review Project and Resource Metrics\|UC20]], [[State#BR-048 Unsaved And Stale Flags\|BR-048]] |

### FND-009 Constraint Error Text Inverted

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | P0030 is raised when MinimumEarliestStartTime + Duration > MaximumLatestFinishTime; its message says "(MinimumEarliestStartTime + Duration) must be greater than MaximumLatestFinishTime". |
| Consequence | The compile error tells the user to do the opposite of what fixes it (the sum must be less than or equal to MLF). |
| Evidence | Zametek.Maths.Graphs 4.2.0 Zametek.Maths.Graphs.Compilers/Extensions/ConstraintChecker.cs:30-36:FindInvalidPreCompilationConstraints; Zametek.Maths.Graphs 4.2.0 Zametek.Maths.Graphs.Compilers/Properties/Resources.resx:207-208:Message_MinimumEarliestStartTimePlusDurationMustBeGreaterThanMaximumLatestFinishTime; Zametek.Maths.Graphs 4.2.0 Zametek.Maths.Graphs.Compilers/Builders/VertexGraphBuilder.cs:1477-1482:P0030 |
| Affects | [[CMP-02 Engine\|CMP-02]], [[UC15 Compile Schedule\|UC15]], [[Constraints#BR-064 Constraint Window Fits Duration\|BR-064]] |

### FND-010 Inactive Resource Labelled Disabled

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | The per-resource flag IsInactive is labelled and tooltipped "Disabled"; the scenario-wide switch ResourceSettings.AreDisabled is labelled "Disable Resources". |
| Consequence | Two different behaviours (one resource excluded vs all resources unlimited) share the word "Disabled" in the UI. |
| Evidence | src/Zametek.Resource.ProjectPlan/Labels.resx:339-340:Label_IsInactive; src/Zametek.Resource.ProjectPlan/ToolTips.resx:186-187:ToolTip_IsInactive; src/Zametek.Resource.ProjectPlan/Menus.resx:318-319:Menu_DisableResources; src/Zametek.Common.ProjectPlan/Resources/ResourceModel.cs:18:IsInactive; src/Zametek.Common.ProjectPlan/Settings/ResourceSettingsModel.cs:12:AreDisabled; src/Zametek.View.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerView.axaml:67,354-355 |
| Affects | [[CMP-09 Resource\|CMP-09]], [[CMP-10 View\|CMP-10]], [[UC10 Maintain Resources\|UC10]], [[Derivations#BR-054 Resources Disabled Means Unlimited Resources\|BR-054]], [[State#BR-138 Inactive Resource Excluded From Scheduling\|BR-138]] |

### FND-011 Missing Export Directory Exit Code

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | a missing export directory is found during option validation, but `RequireDirectory` throws `InvalidOperationException`, not `UsageException`. Program maps `UsageException` to 2 and every other exception through `WriteFailureAsync` (default branch) to 1. The size check right above it, on the same options, throws `UsageException`. |
| Consequence | `zpp --gantt-dir <missing>` ends with exit code 1 (Failure), while a missing `--gantt-size` for the same directory ends with 2 (UsageError). ExitCode defines "bad paths" as Failure, so the value is in line with the enum comment but not with the other up-front option checks. |
| Evidence | src/Zametek.ProjectPlan.CommandLine/Program.cs:342-352:ValidateOptions; :399-405:RequireDirectory; :366,373:RequireSize; :103-116:Main catch; src/Zametek.ProjectPlan.CommandLine/Console/JobConsoleHelper.cs:130-132:WriteFailureAsync; src/Zametek.ProjectPlan.CommandLine/Console/ExitCode.cs:9-13 |
| Affects | [[CMP-06 Command Line\|CMP-06]], [[UC29 Generate Reports from Command Line\|UC29]], [[State#BR-001 CLI Exit Code Contract\|BR-001]], [[AC-28 Compile Project from Command Line#AC-28.05\|AC-28.05]] |

### FND-012 Workbook Import Checked By Extension Only

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | `POST /v1/projects/compile` with an `import` part accepts the file when its name ends in `.xlsx`; content is not checked. A non-workbook with that name passes to the job and fails in the reader as `ProjectNotReadableException` (UnreadableWorkbook). |
| Consequence | a renamed non-workbook gets 422 `project-not-readable` after the job slot is taken and the upload read, while a wrong extension gets 415 `unsupported-format` before any work. Same input defect, two status codes. |
| Evidence | src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:507-520:CompileAnswerAsync; :956-958,982-989:FailedAsync; src/Zametek.ProjectPlan.CommandLine/Problems/ProblemHelper.cs:28 |
| Affects | [[CMP-06 Command Line\|CMP-06]], [[UC33 Submit Compile Job via API\|UC33]], [[Validations#BR-100 Import And Export File Extensions\|BR-100]], [[AC-33 Submit Compile Job via API#AC-33.06\|AC-33.06]], [[AC-33 Submit Compile Job via API#AC-33.09\|AC-33.09]] |

### FND-013 Vary Accept Missing On Info And Scenarios

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | `GetJobAnswer`, `CompileAnswerAsync`, `GetDescriptionAsync` and `GetProjectSchemaAsync` set `Vary: Accept` before negotiating. `ListScenariosAnswerAsync` and `GetInfoAsync` negotiate `Accept` (406 when not JSON) and set no `Vary: Accept`. `/info` is cacheable (`private, max-age=60`) with an ETag. |
| Consequence | a cache may reuse a 200 `/v1/info` answer for a request with another `Accept` (or a 406 for a JSON request); the scenarios answer does not tell caches it depends on `Accept`. |
| Evidence | src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:411:GetJobAnswer; :451:CompileAnswerAsync; :214:GetDescriptionAsync; :235:GetProjectSchemaAsync; :600-603:ListScenariosAnswerAsync; :186-203:GetInfoAsync; :49:c_InfoCacheControl |
| Affects | [[CMP-06 Command Line\|CMP-06]], [[UC33 Submit Compile Job via API\|UC33]], [[UC34 Discover API and Server Limits\|UC34]], [[NFR#NFR-039 Server Response Compression And Caching\|NFR-039]], [[NFR#NFR-094 Content Negotiation\|NFR-094]], [[AC-33 Submit Compile Job via API#AC-33.03\|AC-33.03]], [[AC-34 Discover API and Server Limits#AC-34.02\|AC-34.02]], [[AC-34 Discover API and Server Limits#AC-34.06\|AC-34.06]] |

### FND-014 HEAD Runs GET Handler

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | `/info`, `/openapi` and `/schemas/project` map GET and HEAD to the same handler. HEAD does all GET work (negotiation, serialize, compress, ETag, 304, 406) and writes the body; the server drops it. `/jobs/{id}` maps GET only, and its OPTIONS says `GET, OPTIONS`. |
| Consequence | HEAD gives the same status as GET (304 / 406 included) and costs the same work; HEAD on `/jobs/{id}` gets 405 while the other GET routes accept it. |
| Evidence | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:325-343, :357-369; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:295-326:WriteFixedAsync |
| Affects | [[CMP-06 Command Line\|CMP-06]], [[UC34 Discover API and Server Limits\|UC34]], [[AC-34 Discover API and Server Limits#AC-34.08\|AC-34.08]] |

### FND-015 Ready Never Recovers After Warm-Up Failure

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | `WarmUpService` sets `m_IsReady` only after all warm-up jobs succeed; on a non-zero exit code or exception it logs and returns. No retry; nothing else sets the flag. The jobs endpoints stay open. |
| Consequence | `/health/ready` answers 503 until restart, while `/v1/projects/compile` still runs jobs; an orchestrator keeps the instance out of service although it can serve. |
| Evidence | src/Zametek.ProjectPlan.CommandLine/Server/WarmUpService.cs:135-139, :142, :149-152:ExecuteAsync; src/Zametek.ProjectPlan.CommandLine/Server/WarmUpHealthCheck.cs:31; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:276, :376-378 |
| Affects | [[CMP-06 Command Line\|CMP-06]], [[UC32 Start and Configure Job Server\|UC32]], [[NFR#NFR-030 Warm Server Engine\|NFR-030]], [[AC-32 Start and Configure Job Server#AC-32.04\|AC-32.04]] |

### FND-016 View Locator Fallback Texts Not In Resources

| Field | Value |
|---|---|
| Kind | inconsistency |
| Observation | `ViewLocator` shows hard-coded English texts ("Not Found: ...", "Data object is null") when no view matches; all other user texts of the view come from `Zametek.Resource.ProjectPlan`. |
| Consequence | these texts bypass the resource files. |
| Evidence | src/Zametek.View.ProjectPlan/ViewLocator.cs:19:BuildView; :28; :32; :37 |
| Affects | [[CMP-10 View\|CMP-10]], [[CMP-09 Resource\|CMP-09]], [[NFR#NFR-102 Single Language User Texts\|NFR-102]] |

## Layering

### FND-017 Avalonia Control Types In ViewModel

| Field | Value |
|---|---|
| Kind | layering |
| Observation | Six manager view-models take Avalonia.Controls.SelectionChangedEventArgs as command parameter; ViewModel references Avalonia.Skia, Avalonia.Fonts.Inter, Svg.Controls.Skia.Avalonia, Dock and the Graphs Avalonia project; 23 files use Avalonia namespaces. |
| Consequence | The view-model layer cannot be built or tested without the UI toolkit, and every head that uses it (CLI zpp, server) ships Avalonia. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivitiesManagerViewModel.cs:1,39,96:SetSelectedManagedActivities; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:61,154; src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:64,113; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidaySettingsManagerViewModel.cs:61,108; src/Zametek.ViewModel.ProjectPlan/GraphSettingsManagement/GraphSettingsManagerViewModel.cs:60,100; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2,95,689; src/Zametek.ViewModel.ProjectPlan/Zametek.ViewModel.ProjectPlan.csproj:25,29,37,51,59; src/Zametek.View.ProjectPlan/ActivityManagement/ActivitiesManagerView.axaml:176 |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[CMP-06 Command Line\|CMP-06]], [[CMP-02 Engine\|CMP-02]], [[CMP-11 Graphs Avalonia\|CMP-11]] |

### FND-018 Engine References UI Libraries

| Field | Value |
|---|---|
| Kind | layering |
| Observation | the Engine project references Graphs Avalonia (an Avalonia UI library) and ViewModel; its own comment says it takes only DI and logging abstractions. It registers the Avalonia-library services (`MsaglGraphLayoutEngine`, `ScottPlotImageExporter`, `InlineGraphDispatcher`) and all chart/graph view models. Only Command Line and the Engine tests reference Engine. |
| Consequence | `zpp` and `zpp serve` (headless) ship and load Avalonia, ReactiveUI.Avalonia, Xaml.Behaviors.Avalonia and Skia native assets; the Engine cannot be built without the UI stack. |
| Evidence | src/Zametek.Engine.ProjectPlan/Zametek.Engine.ProjectPlan.csproj:12-16 (comment), :20-21 (ProjectReference); src/Zametek.Engine.ProjectPlan/ServiceCollectionExtensions.cs:3:using Zametek.Graphs.Avalonia, :29-31, :59-69:AddProjectPlanEngine; src/Zametek.Graphs.Avalonia/Zametek.Graphs.Avalonia.csproj:23-25,35; src/Zametek.ProjectPlan.CommandLine/Zametek.ProjectPlan.CommandLine.csproj:40 |
| Affects | [[CMP-02 Engine\|CMP-02]], [[CMP-06 Command Line\|CMP-06]], [[CMP-11 Graphs Avalonia\|CMP-11]], [[CMP-12 ViewModel\|CMP-12]], [[NFR#NFR-005 Logging Abstraction In Libraries\|NFR-005]], [[NFR#NFR-021 Self-Contained Single-File Publish\|NFR-021]] |

## Dead code

### FND-019 Dependency Text Error Not Shown

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | DependenciesString setter calls DependenciesStringValidationRule.Validate but discards the error message; ClearErrors / SetError are commented out. |
| Consequence | Bad format, out-of-range id or self id in the dependency cell is ignored silently: dependencies stay unchanged and no field error appears. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:615-636:DependenciesString (620-625 commented) |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[UC09 Define Dependencies and Constraints\|UC09]], [[Validations#BR-056 Dependency Text Format\|BR-056]] |

### FND-020 Graph Image Save Commands Unbound

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | SaveArrowGraphImageFileCommand / SaveVertexGraphImageFileCommand are declared in Contract and implemented in ViewModel; no .axaml or code binds them. The graph view binds SaveGraphImageWithModeCommand of the Graphs library directly. |
| Consequence | Two public commands and their contract members are never invoked. |
| Evidence | src/Zametek.Contract.ProjectPlan/ArrowGraphManagement/IArrowGraphManagerViewModel.cs:19; src/Zametek.Contract.ProjectPlan/VertexGraphManagement/IVertexGraphManagerViewModel.cs:17; src/Zametek.ViewModel.ProjectPlan/GraphManagement/ArrowGraphManagerViewModel.cs:280; src/Zametek.ViewModel.ProjectPlan/GraphManagement/VertexGraphManagerViewModel.cs:272; src/Zametek.Graphs.Avalonia/Controls/InteractiveGraphView.axaml:188,192 |
| Affects | [[CMP-08 Contract\|CMP-08]], [[CMP-12 ViewModel\|CMP-12]], [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] |

### FND-021 Portfolio File Type And Image Unused

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | Filters.resx defines a `.zppx` portfolio extension, pattern and file type; no code reads them. Images/project-management.png is in the Resource project but is not an item in the .csproj and no code or view refers to it. |
| Consequence | No feature opens or saves `.zppx`; the image is not embedded or shipped and has no use. |
| Evidence | src/Zametek.Resource.ProjectPlan/Filters.resx:240-253:Filter_PortfolioFileExtension/Pattern/Type; src/Zametek.Resource.ProjectPlan/Images/project-management.png; src/Zametek.Resource.ProjectPlan/Zametek.Resource.ProjectPlan.csproj:10-18 (only Icons/zpp.ico listed) |
| Affects | [[CMP-09 Resource\|CMP-09]] |

### FND-022 Unused Resource Texts

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | Resource keys with no reference outside their generated Designer.cs (scan of all src .cs / .axaml): 56 Labels (e.g. Label_AddManagedActivity, Label_DisableResources, Label_RenumberActivities, Label_ColorOverride), 7 Messages (Message_UnableToOpenFile, Message_VertexGraphDataContainsNoStartNodes/EndNodes, Message_ColumnTypeMustBeDerivedFromDataGridColumn, Message_NewTrackersMustBeEqualOrGreaterThanZero, Message_TrackerCountMustBeEqualOrGreaterThanZero, Message_UnableToDetermineDockLayoutDirectory), Filters (Filter_ImageFileType, Filter_ImageGif*), Reporting_WorksheetResourceAllocations, ToolTip_Duration; plus template keys Color1/Bitmap1/Icon1 in all 12 .resx. |
| Consequence | Texts are generated as public properties and maintained but never shown. |
| Evidence | src/Zametek.Resource.ProjectPlan/Labels.resx:135:Label_AddManagedActivity, :243:Label_DisableResources, :888:Label_RenumberActivities, :912:Label_ColorOverride; src/Zametek.Resource.ProjectPlan/Messages.resx:162:Message_VertexGraphDataContainsNoEndNodes, :210:Message_UnableToOpenFile; src/Zametek.Resource.ProjectPlan/Filters.resx:171:Filter_ImageGifFileExtension; src/Zametek.Resource.ProjectPlan/Reporting.resx:150:Reporting_WorksheetResourceAllocations; src/Zametek.Resource.ProjectPlan/ToolTips.resx:138:ToolTip_Duration |
| Affects | [[CMP-09 Resource\|CMP-09]] |

### FND-023 Commented Out Scenario Switch Confirmation

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | Both scenario load paths have the unsaved-changes confirmation commented out; the same confirmation is active in MainViewModel import. |
| Consequence | Switching scenario never asks; it calls BuildProject to keep edits in memory instead. The dead blocks still reference Title/Message_ScenarioUnsavedChanges. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:882-893:LoadSelectedProjectScenarioFileAsync; :914-925:LoadProjectScenarioFileAsync; :954:LoadProjectScenarioFileInternal (BuildProject); src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1554-1565:ImportProjectScenarioFileAsync |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[UC26 Switch Active Scenario\|UC26]], [[State#BR-048 Unsaved And Stale Flags\|BR-048]] |

### FND-024 Commented Out Code Blocks In ViewModel

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | Large commented-out blocks remain: 57-line alternative of CalculateMargin ("equivalent to the commented out code below"); every-day holiday filter in HolidaySettings setter; add-current-scenario-to-root branch in BuildProject; WKST / RSCALE / SKIP rule parts in HolidayEditViewModel; AutoRefresh / Filter operators in the node pipelines; RaisePropertyChanged lines in ManagedActivityViewModel. |
| Consequence | Readers must check whether the comment still matches the live code; the every-day holiday filter is now done by PlanCheck / HolidayEditViewModel, not here. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:640-698:CalculateMargin; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1080-1089:HolidaySettings; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2530-2554:BuildProject, :2672,2688:StartSubscriptions; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayEditViewModel.cs:506-510,620-627; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:606-609 |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC20 Review Project and Resource Metrics\|UC20]], [[UC25 Organise Scenarios\|UC25]] |

### FND-025 Splash Cancel Command Unused

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | `SplashViewModel` builds `CancelCommand` and a CancellationTokenSource; the only button bound to it is commented out in SplashView.axaml. The token goes to `Task.Factory.StartNew(CompositionRoot.Build, token)`. Resource `Label_CancelSplashScreen` is used only by the commented-out button. The `catch (TaskCanceledException)` that closes the splash depends on that token. |
| Consequence | the user cannot cancel startup; command, token use, catch branch and resource text are unreachable. |
| Evidence | src/Zametek.ProjectPlan.Desktop/ViewModels/SplashViewModel.cs:14-15,28-36; src/Zametek.ProjectPlan.Desktop/Views/SplashView.axaml:22-24; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:150-169, :298-302; src/Zametek.Resource.ProjectPlan/Labels.resx:693:Label_CancelSplashScreen |
| Affects | [[CMP-04 Desktop\|CMP-04]], [[CMP-09 Resource\|CMP-09]], [[NFR#NFR-118 Startup And Crash Messages\|NFR-118]] |

### FND-026 Commented-Out Single View Lifetime

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | desktop `App.OnFrameworkInitializationCompleted` keeps a commented-out `ISingleViewApplicationLifetime` branch building `MainView`; the browser head has its own live branch for that lifetime. |
| Consequence | none at run time; the block is a stale copy of what Browser/App.axaml.cs does. |
| Evidence | src/Zametek.ProjectPlan.Desktop/App.axaml.cs:304-312; src/Zametek.ProjectPlan.Browser/App.axaml.cs:68-70 |
| Affects | [[CMP-04 Desktop\|CMP-04]], [[CMP-05 Browser\|CMP-05]] |

### FND-027 MSIX Manifest And Project Leftovers

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | both manifests name `Windows.Universal` and `MaxVersionTested="10.0.14393.0"` while the .wapproj set `TargetPlatformMinVersion` 10.0.19041.0; both .wapproj keep 32-bit `ARM` configurations; the desktop .wapproj keeps commented-out package references. TODO T071 records this. |
| Consequence | MaxVersionTested is below the minimum version; ARM configurations cannot build on .NET 10; commented references are noise. |
| Evidence | pkg/Zametek.ProjectPlan.Desktop.WapPackager/Package.appxmanifest:23-24; pkg/Zametek.ProjectPlan.CommandLine.WapPackager/Package.appxmanifest:23-24; pkg/Zametek.ProjectPlan.Desktop.WapPackager/Zametek.ProjectPlan.Desktop.WapPackager.wapproj:25,29,55,106-109; pkg/Zametek.ProjectPlan.CommandLine.WapPackager/Zametek.ProjectPlan.CommandLine.WapPackager.wapproj:25,29,55; docs/TODO.md:234-238:T071 |
| Affects | [[CMP-04 Desktop\|CMP-04]], [[CMP-06 Command Line\|CMP-06]], [[NFR#NFR-028 MSIX Packages\|NFR-028]], [[NFR#NFR-098 Windows Package Compatibility\|NFR-098]] |

### FND-028 Unused Busy Cursor Converter

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | `IsBusyCursorConverter` is declared but no `.axaml` or `.cs` file uses it; the main view sets the wait cursor in code-behind. |
| Consequence | two ways to show the busy cursor exist; only the code-behind one runs. |
| Evidence | src/Zametek.View.ProjectPlan/Converters/IsBusyCursorConverter.cs:8:IsBusyCursorConverter; src/Zametek.View.ProjectPlan/MainView.axaml.cs:134:UpdateCursor |
| Affects | [[CMP-10 View\|CMP-10]], [[NFR#NFR-117 Busy Indicator\|NFR-117]] |

### FND-029 Unused View String Converters

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | 8 of 13 `StringConverters` fields in the View project and `EnumConverters.IsNotRecurrenceFrequencyMatch` are bound by no `.axaml` and called by no code: GroupByModeValue, AnnotationStyleValue, AllocationModeValue, ScheduleModeValue, DisplayStyleValue, TrackedMetricsValue, CurveFittingTypeValue, RecurrenceFrequencyValue. |
| Consequence | unused public converters; the ViewModel functions they wrap are still used elsewhere (e.g. TrackedMetricsValue by JobConsoleHelper), so only the View wrappers are dead. |
| Evidence | src/Zametek.View.ProjectPlan/Converters/StringConverters.cs:29:GroupByModeValue; :33:AnnotationStyleValue; :37:AllocationModeValue; :41:ScheduleModeValue; :45:DisplayStyleValue; :49:TrackedMetricsValue; :53:CurveFittingTypeValue; :57:RecurrenceFrequencyValue; src/Zametek.View.ProjectPlan/Converters/EnumConverters.cs:14:IsNotRecurrenceFrequencyMatch |
| Affects | [[CMP-10 View\|CMP-10]] |

### FND-030 Commented-Out Display Order Columns

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | the activity, work stream and resource grids keep commented-out `DisplayOrder` columns (resource grid: two, one read-only and one editable with `displayOrderSortComparer`). `DisplayOrder` stays on the contracts and is set from the row order. |
| Consequence | the order value is never shown or editable in the grids; the markup blocks carry no effect. |
| Evidence | src/Zametek.View.ProjectPlan/ActivityManagement/ActivitiesManagerView.axaml:223; src/Zametek.View.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerView.axaml:165; src/Zametek.View.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerView.axaml:246; :755; src/Zametek.Contract.ProjectPlan/ResourceSettingsManagement/IManagedResourceViewModel.cs:12:DisplayOrder; src/Zametek.Contract.ProjectPlan/WorkStreamSettingsManagement/IManagedWorkStreamViewModel.cs:17:DisplayOrder |
| Affects | [[CMP-10 View\|CMP-10]], [[UC07 Maintain Activities\|UC07]], [[UC10 Maintain Resources\|UC10]], [[UC11 Maintain Work Streams\|UC11]] |

### FND-031 Commented-Out Debug Cell Styles

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | six grid views each keep the same two commented-out cell styles with debug colours (`Orange`, `Green`). |
| Consequence | none at run time; 12 identical dead blocks in 6 files. |
| Evidence | src/Zametek.View.ProjectPlan/ActivityManagement/ActivitiesManagerView.axaml:102; :108; src/Zametek.View.ProjectPlan/GraphSettingsManagement/GraphSettingsManagerView.axaml:54; :60; src/Zametek.View.ProjectPlan/HolidaySettingsManagement/HolidaySettingsManagerView.axaml:54; :60; src/Zametek.View.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerView.axaml:178; :184; src/Zametek.View.ProjectPlan/TrackingManagement/ProgressTrackingManagerView.axaml:83; :89; src/Zametek.View.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerView.axaml:67; :73 |
| Affects | [[CMP-10 View\|CMP-10]] |

### FND-032 Commented-Out Week Start Of Holiday Recurrence

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | the week-start (WKST) combo box of the holiday dialog is commented out, and so are the `WeekStart` property, its use when the rule is built, and RSCALE/SKIP hooks in the view model. `RecurrenceRuleModel` has a `WeekStart` member. |
| Consequence | a user cannot set the week start of a recurrence; the rule is built without it. |
| Evidence | src/Zametek.View.ProjectPlan/HolidaySettingsManagement/HolidayEditView.axaml:21; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayEditViewModel.cs:81:WeekStart; :507; :620:RScale; src/Zametek.Common.ProjectPlan/Holidays/RecurrenceRuleModel.cs:22 |
| Affects | [[CMP-10 View\|CMP-10]], [[CMP-12 ViewModel\|CMP-12]], [[UC13 Maintain Holidays and Working Days\|UC13]] |

### FND-033 Commented-Out Context Menu Close

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | `ClosePlotContainerContextMenu` keeps the old four-line form of its one statement as a comment. |
| Consequence | none at run time; dead lines next to the live statement. |
| Evidence | src/Zametek.View.ProjectPlan/ScottPlotUserControl.cs:264:ClosePlotContainerContextMenu; :265 |
| Affects | [[CMP-10 View\|CMP-10]] |

### FND-034 Commented-Out Eye Hide Icon

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | the scenario manager keeps a commented-out `eye_hide_regular` geometry; `eye_show_regular` is declared but no element uses it (the toggle uses `eye_tracking_regular` / `eye_tracking_off_regular`). |
| Consequence | one dead resource and one unused resource in the view. |
| Evidence | src/Zametek.View.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerView.axaml:16:eye_hide_regular; :17:eye_show_regular; :235; :241 |
| Affects | [[CMP-10 View\|CMP-10]], [[UC25 Organise Scenarios\|UC25]] |

### FND-035 Help Main Page Command Unbound

| Field | Value |
|---|---|
| Kind | dead-code |
| Observation | `OpenMainPageCommand` is on the main view model contract and is created, but no view binds it; the Help menu binds Documentation, Report Issue, Donate, View License and About only. |
| Consequence | the command can never run from the UI. |
| Evidence | src/Zametek.Contract.ProjectPlan/IMainViewModel.cs:127:OpenMainPageCommand; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:224; :1692:OpenMainPageAsync; src/Zametek.View.ProjectPlan/MainView.axaml:308 |
| Affects | [[CMP-10 View\|CMP-10]], [[CMP-12 ViewModel\|CMP-12]], [[NFR#NFR-114 Help Menu Links\|NFR-114]] |

## Duplication

### FND-036 Selection Handler Duplicated Per Manager

| Field | Value |
|---|---|
| Kind | duplication |
| Observation | The same SetSelected* body (add AddedItems by Id, remove RemovedItems, set HasSelectedX / HasSelectedX-single) is written six times, once per manager. |
| Consequence | A change to selection handling must be made in six places. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivitiesManagerViewModel.cs:96-118; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:154-176; src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:113; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidaySettingsManagerViewModel.cs:108; src/Zametek.ViewModel.ProjectPlan/GraphSettingsManagement/GraphSettingsManagerViewModel.cs:100; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:689 |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[UC07 Maintain Activities\|UC07]], [[UC10 Maintain Resources\|UC10]], [[UC11 Maintain Work Streams\|UC11]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC14 Configure Activity Severities\|UC14]], [[UC25 Organise Scenarios\|UC25]] |

### FND-037 File Stream Helper Duplicated

| Field | Value |
|---|---|
| Kind | duplication |
| Observation | Graphs Avalonia keeps an internal copy of the app's `FileStreamHelper` (temp file, retry 2 s / 100 ms, read-only fallback, OS branches); its header says a change of one is a change of the other. No test or build step ties the two. |
| Consequence | a fix in one copy (e.g. the `.tmp` name) does not reach graph / chart Save-As unless repeated by hand. |
| Evidence | src/Zametek.Graphs.Avalonia/Internal/FileStreamHelper.cs:3-11, :53, :124, :178; src/Zametek.ViewModel.ProjectPlan/Files/FileStreamHelper.cs:107, :181, :235 |
| Affects | [[CMP-11 Graphs Avalonia\|CMP-11]], [[CMP-12 ViewModel\|CMP-12]], [[Constraints#BR-101 Atomic File Write\|BR-101]], [[NFR#NFR-043 Atomic File Writes\|NFR-043]] |

### FND-038 Duplicate Headless Setting Services

| Field | Value |
|---|---|
| Kind | duplication |
| Observation | Engine `SettingService` and Browser `BrowserSettingService` both derive from `SettingServiceBase`, call `base(string.Empty)` to skip the file, and hold the same set of fields (ProjectDirectory, Default* flags, SelectedTheme, CompilationTimeoutMilliseconds) under a `Lock`; they differ only in recents / layouts. |
| Consequence | a new setting in `SettingServiceBase` must be added to both in-memory copies. |
| Evidence | src/Zametek.Engine.ProjectPlan/Miscellaneous/SettingService.cs:7-36, :42-191; src/Zametek.ProjectPlan.Browser/BrowserSettingService.cs:23-48, :64-191 |
| Affects | [[CMP-02 Engine\|CMP-02]], [[CMP-05 Browser\|CMP-05]], [[CMP-12 ViewModel\|CMP-12]] |

### FND-039 Copy Table Code Repeated Per Grid View

| Field | Value |
|---|---|
| Kind | duplication |
| Observation | six grid views each repeat the same code-behind: a `s_CopyColumnDefinitions` list, a constructor that adds the same four behaviours (layout, scroll, commit edit, fade-in), `CopyTable_Click`, and `CopyTableToClipboardAsync` that snapshots rows and calls `DataGridHelper`. The column list must follow the markup column order by hand (DataGridHelper comment). |
| Consequence | a column added to a grid without the matching list entry copies a wrong header/value; the shared helper maps by position and stops at the shorter list. |
| Evidence | src/Zametek.View.ProjectPlan/GraphSettingsManagement/GraphSettingsManagerView.axaml.cs:19:s_CopyColumnDefinitions; :41; src/Zametek.View.ProjectPlan/HolidaySettingsManagement/HolidaySettingsManagerView.axaml.cs:17; :40; src/Zametek.View.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerView.axaml.cs:17; :40; src/Zametek.View.ProjectPlan/ActivityManagement/ActivitiesManagerView.axaml.cs:21; src/Zametek.View.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerView.axaml.cs:18; src/Zametek.View.ProjectPlan/ResourceMetricManagement/ResourceMetricManagerView.axaml.cs:19; src/Zametek.View.ProjectPlan/DataGrid/DataGridHelper.cs:28:CopyTableToClipboardAsync; :50 |
| Affects | [[CMP-10 View\|CMP-10]], [[UC20 Review Project and Resource Metrics\|UC20]] |

### FND-040 Editable Grid Styles Repeated Per View

| Field | Value |
|---|---|
| Kind | duplication |
| Observation | the editable-cell styles (`DataGridRow:selected Grid.editable`, pointer-over, current-focus) and the `MoveCaretToEndBehavior` TextBox style are declared again in seven grid views, not in the shared theme. |
| Consequence | a style change must be made in seven files; a view that misses it looks different. |
| Evidence | src/Zametek.View.ProjectPlan/ActivityManagement/ActivitiesManagerView.axaml:96; :119; src/Zametek.View.ProjectPlan/GraphSettingsManagement/GraphSettingsManagerView.axaml:48; src/Zametek.View.ProjectPlan/HolidaySettingsManagement/HolidaySettingsManagerView.axaml:48; src/Zametek.View.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerView.axaml:172; src/Zametek.View.ProjectPlan/TrackingManagement/EffortTrackingManagerView.axaml:109; src/Zametek.View.ProjectPlan/TrackingManagement/ProgressTrackingManagerView.axaml:77; src/Zametek.View.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerView.axaml:61 |
| Affects | [[CMP-10 View\|CMP-10]], [[CMP-03 Shell\|CMP-03]] |

### FND-041 Tracking Day Column Classes Duplicated

| Field | Value |
|---|---|
| Kind | duplication |
| Observation | `DataGridProgressTrackingColumn` and `DataGridTimesheetDayColumn` are line-for-line the same column builder; they differ only in the binding paths and `Maximum` (100 vs 200). Both use `ReflectionBinding`, so the paths are not checked by the XAML compiler. |
| Consequence | a fix to one column (header, width, editing) must be repeated in the other; a renamed property shows as an empty cell at run time, not a build error. |
| Evidence | src/Zametek.View.ProjectPlan/TrackingManagement/DataGridProgressTrackingColumn.cs:9:DataGridProgressTrackingColumn; :26:ReflectionBinding; :76:Maximum; src/Zametek.View.ProjectPlan/TrackingManagement/DataGridTimesheetDayColumn.cs:13:DataGridTimesheetDayColumn; :30:ReflectionBinding; :80:Maximum |
| Affects | [[CMP-10 View\|CMP-10]], [[UC23 Record Activity Progress\|UC23]], [[UC24 Record Resource Effort\|UC24]], [[Limits#BR-152 Progress Percentage Range\|BR-152]], [[Limits#BR-153 Effort Percentage Range\|BR-153]] |

### FND-042 Sort Comparer And Drop Handler Subclasses Repeated

| Field | Value |
|---|---|
| Kind | duplication |
| Observation | five sort comparer classes repeat the same `SortMemberPath` styled property and differ only in the type argument; three drop handler classes are empty subclasses of `ManagedItemDataGridDropHandler<T>`. |
| Consequence | eight near-empty classes exist only to close a generic type for XAML. |
| Evidence | src/Zametek.View.ProjectPlan/ActivityManagement/ManagedActivitySortComparer.cs:6; src/Zametek.View.ProjectPlan/ResourceSettingsManagement/ManagedResourceSortComparer.cs:6; src/Zametek.View.ProjectPlan/HolidaySettingsManagement/ManagedHolidaySortComparer.cs:6; src/Zametek.View.ProjectPlan/GraphSettingsManagement/ManagedActivitySeveritySortComparer.cs:6; src/Zametek.View.ProjectPlan/WorkStreamSettingsManagement/ManagedWorkStreamSortComparer.cs:6; src/Zametek.View.ProjectPlan/ActivityManagement/ManagedActivityDataGridDropHandler.cs:5; src/Zametek.View.ProjectPlan/DataGrid/ManagedItemDataGridDropHandler.cs:11 |
| Affects | [[CMP-10 View\|CMP-10]] |

### FND-043 Graph Color And Line End Helpers Copied

| Field | Value |
|---|---|
| Kind | duplication |
| Observation | Graphs Avalonia has internal copies of the app `ColorHelper` (same regex, background constants, hex functions) and `NewLineHelper`; the comments say the copy is deliberate to keep the library standalone. |
| Consequence | the two copies must be kept equal by hand (e.g. `SvgDarkThemeBackground` `#373737` in both). |
| Evidence | src/Zametek.Graphs.Avalonia/Internal/ColorHelper.cs:13:ColorHelper; :21:SvgDarkThemeBackground; :24:s_HtmlHexMatch; src/Zametek.ViewModel.ProjectPlan/Charts/ColorHelper.cs:8:ColorHelper; :28; :34; src/Zametek.Graphs.Avalonia/Internal/NewLineHelper.cs:8:NewLineHelper; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/NewLineHelper.cs:8 |
| Affects | [[CMP-11 Graphs Avalonia\|CMP-11]], [[CMP-12 ViewModel\|CMP-12]] |

## Supply chain

### FND-044 Dependabot Watches Actions Only

| Field | Value |
|---|---|
| Kind | supply-chain |
| Observation | `dependabot.yml` has one ecosystem, `github-actions`. NuGet versions are set per project file (Avalonia 12.1.6 and ReactiveUI.Avalonia 12.1.2 in six project files each); no `Directory.Packages.props`, no `packages.lock.json`. TODO T053 records this. |
| Consequence | no automated PR for a NuGet update or advisory; a version bump must touch each project file; a restore may take another transitive version on another day. |
| Evidence | .github/dependabot.yml:4-10; src/Zametek.Graphs.Avalonia/Zametek.Graphs.Avalonia.csproj:23-24; src/Zametek.ProjectPlan.Browser/Zametek.ProjectPlan.Browser.csproj:19,23; src/Zametek.ProjectPlan.Desktop/Zametek.ProjectPlan.Desktop.csproj:45,52; src/Zametek.Shell.ProjectPlan/Zametek.Shell.ProjectPlan.csproj:17,21; src/Zametek.View.ProjectPlan/Zametek.View.ProjectPlan.csproj:10,20; docs/TODO.md:347-351:T053 |
| Affects | [[CMP-03 Shell\|CMP-03]], [[CMP-04 Desktop\|CMP-04]], [[CMP-05 Browser\|CMP-05]], [[CMP-10 View\|CMP-10]], [[CMP-11 Graphs Avalonia\|CMP-11]], [[NFR#NFR-079 Supply Chain Pinning\|NFR-079]], [[NFR#NFR-080 Dependency Update Scanning\|NFR-080]] |

### FND-045 Release Archives And MSI Unsigned

| Field | Value |
|---|---|
| Kind | supply-chain |
| Observation | release.yml packs zip / tar.gz of desktop and CLI and writes SHA256SUMS.txt; no signing or attestation step. The MSI wixproj has no signing settings. Only the two .wapproj (MSIX) enable signing, with a fixed certificate thumbprint. TODO T074 item 2 records this. |
| Consequence | Windows executables and the MSI carry no Authenticode signature; checksums come from the same release, so they prove download integrity, not origin. |
| Evidence | .github/workflows/release.yml:153,161,209,215,263,269 (archives), :298-302 (checksums); pkg/Zametek.ProjectPlan.MsiPackager/Zametek.ProjectPlan.MsiPackager.wixproj:1-24; pkg/Zametek.ProjectPlan.Desktop.WapPackager/Zametek.ProjectPlan.Desktop.WapPackager.wapproj:57,60; pkg/Zametek.ProjectPlan.CommandLine.WapPackager/Zametek.ProjectPlan.CommandLine.WapPackager.wapproj:57,61; docs/TODO.md:215:T074 |
| Affects | [[CMP-04 Desktop\|CMP-04]], [[CMP-06 Command Line\|CMP-06]], [[NFR#NFR-026 Release Workflow\|NFR-026]], [[NFR#NFR-027 MSI Installer\|NFR-027]], [[NFR#NFR-082 Release Integrity\|NFR-082]], [[NFR#NFR-083 MSIX Signing\|NFR-083]], [[NFR#NFR-099 Signing Outside The Repo\|NFR-099]] |

### FND-046 Spectral Dependencies Float

| Field | Value |
|---|---|
| Kind | supply-chain |
| Observation | CI runs `npx --yes @stoplight/spectral-cli@6.15.0`; the tool is pinned, its npm dependencies are resolved fresh each run (no lock). TODO T071 item 3. |
| Consequence | the API lint step may run different dependency code from run to run, outside the SHA pinning of actions. |
| Evidence | .github/workflows/ci.yml:34; docs/TODO.md:238:T071 |
| Affects | [[NFR#NFR-014 API Description Lint\|NFR-014]], [[NFR#NFR-079 Supply Chain Pinning\|NFR-079]] |

## Known issues

### FND-047 Warnings Do Not Fail The Build

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | CI builds with plain `dotnet build`; the comment says `/WarnAsError` is off because of NU1903 on System.Security.Cryptography.Xml 8.0.2. No project or `Directory.Build.props` sets `TreatWarningsAsErrors`. The makefile `lint` target logs NU1903 as warning. TODO T054 records that the NU1903 reason is probably gone. |
| Consequence | a vulnerable-package advisory (NU1903) or a compiler warning (e.g. nullable) passes CI and the hook. |
| Evidence | .github/workflows/ci.yml:114-121:Build; makefile:62:lint; Directory.Build.props:1-48; docs/TODO.md:339-345:T054 |
| Affects | [[NFR#NFR-007 Analyzers And Warnings\|NFR-007]], [[NFR#NFR-009 Format Checks In Hook And CI\|NFR-009]], [[NFR#NFR-013 CI Workflow\|NFR-013]], [[NFR#NFR-080 Dependency Update Scanning\|NFR-080]] |

### FND-048 Browser File Dialogs Throw

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | `BrowserDialogService.ShowOpenFileDialogAsync` / `ShowSaveFileDialogAsync` throw `NotSupportedException`; `ShowChoiceAsync` also throws. The shared MainViewModel and chart view models call these dialogs with no platform check; there is no browser capability flag in src. |
| Consequence | in the browser head Open, Save As, Import, Export and chart/graph save commands are enabled and end in an error dialog with the NotSupported text; a failed Open also runs `ResetProject()`, which clears the current project. |
| Evidence | src/Zametek.ProjectPlan.Browser/BrowserDialogService.cs:18-25, :51-53, :62-63, :204-213; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1333,1336-1343:OpenProjectFileAsync; :1531:SaveAsProjectFileAsync; :1567:ImportProjectScenarioFileAsync; :663-669:ResetProject |
| Affects | [[CMP-05 Browser\|CMP-05]], [[CMP-12 ViewModel\|CMP-12]], [[UC01 Open Project File\|UC01]], [[UC02 Save Project File\|UC02]], [[UC03 Import Project Scenario\|UC03]], [[UC04 Export Project Scenario to Excel\|UC04]], [[NFR#NFR-023 WebAssembly Head\|NFR-023]] |

### FND-049 Browser Settings Lost On Reload

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | `BrowserSettingService` holds every setting (dock layout, grid layouts, recents, defaults, theme) in fields, passes an empty filename to the base so no file is read, and has no persistence; the class remark names localStorage / IndexedDB as open work. |
| Consequence | a page reload resets layout, theme, defaults and recent files; recents list paths the browser cannot open (file dialogs throw). |
| Evidence | src/Zametek.ProjectPlan.Browser/BrowserSettingService.cs:10-22, :46, :193-238 |
| Affects | [[CMP-05 Browser\|CMP-05]], [[NFR#NFR-024 Browser Settings Not Persisted\|NFR-024]], [[NFR#NFR-064 Browser Session-Only State\|NFR-064]], [[NFR#NFR-112 Browser Settings Last For The Page\|NFR-112]] |

### FND-050 Browser Page Without CSP

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | `wwwroot/index.html` has no Content-Security-Policy meta tag, and the browser project sets no headers; the head is static files only. |
| Consequence | CSP / framing / nosniff protection depends fully on the web server that hosts the files. |
| Evidence | src/Zametek.ProjectPlan.Browser/wwwroot/index.html:1-36; src/Zametek.ProjectPlan.Browser/Zametek.ProjectPlan.Browser.csproj:1-38 |
| Affects | [[CMP-05 Browser\|CMP-05]], [[NFR#NFR-100 Browser Head Sets No Security Headers\|NFR-100]] |

### FND-051 Fixed Temporary File Name

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | both copies of `FileStreamHelper.Write` write to `<target>.tmp` next to the target with `FileMode.Create`, then move it over the target. TODO T067 item 1 records the clash with a user file of that name and with two concurrent writes. |
| Consequence | a user file named `<target>.tmp` is overwritten and deleted by a save; two writes of one file at once fall back to an in-place write, and on Linux / macOS the first write can replace the second's content. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/Files/FileStreamHelper.cs:12:TemporaryExtension, :107-112:Write; src/Zametek.Graphs.Avalonia/Internal/FileStreamHelper.cs:53-58:Write; docs/TODO.md:262:T067 |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[CMP-11 Graphs Avalonia\|CMP-11]], [[CMP-06 Command Line\|CMP-06]], [[UC02 Save Project File\|UC02]], [[Constraints#BR-101 Atomic File Write\|BR-101]], [[NFR#NFR-043 Atomic File Writes\|NFR-043]], [[NFR#NFR-044 Locked File Retry And In-Place Fallback\|NFR-044]] |

### FND-052 Three Holiday Rule Readers

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | a holiday rule is read by Ical.Net (calendar), by `RecurrencePatternHelper` (dock / dialog) and by `HolidayRuleCheck`. `ParseDay` maps any unknown token to Monday. `UpdateHolidaySettingsToCore` rewrites every holiday from the helper's parse after an add / edit / remove. TODO T081 records this. |
| Consequence | a rule like `BYDAY=-1FR` becomes `BYDAY=MO` after an unrelated holiday edit, and the schedule changes with no message; the desktop refuses a file that the helper cannot read, while zpp accepts it. |
| Evidence | src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/RecurrencePatternHelper.cs:152-162:ParseDay; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidaySettingsManagerViewModel.cs:151,184,226,335:UpdateHolidaySettingsToCore; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:143,203,231:FindReadProblem; docs/TODO.md:149-164:T081 |
| Affects | [[CMP-12 ViewModel\|CMP-12]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[Validations#BR-028 Holiday Rule Readable By Calendar\|BR-028]], [[Validations#BR-029 Holiday Rule Readable By Desktop Reader\|BR-029]], [[Derivations#BR-030 Holiday Rule Anchor Date\|BR-030]] |

### FND-053 Calendar Work Not Cancelled Outside Jobs

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | only `JobRunner` sets `DateTimeCalculator.WorkCancellation`; the desktop never sets it, and `zpp --compile-timeout` cancels only the compile. TODO T080 records 1,000 `FREQ=DAILY` holidays holding a zpp run >180 s. |
| Consequence | a local zpp run with such a plan is stopped only by Ctrl+C (exit 130); the desktop load cannot be stopped. |
| Evidence | src/Zametek.Engine.ProjectPlan/JobRunner.cs:126; docs/TODO.md:166-171:T080 |
| Affects | [[CMP-02 Engine\|CMP-02]], [[CMP-04 Desktop\|CMP-04]], [[CMP-06 Command Line\|CMP-06]], [[UC01 Open Project File\|UC01]], [[UC28 Compile Project from Command Line\|UC28]], [[Limits#BR-026 Maximum Holiday Count\|BR-026]], [[NFR#NFR-053 Compilation Watchdog\|NFR-053]] |

### FND-054 Serve Settings Nested Value Passes

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | the unknown-name check on `zpp-serve.json` reads only first-level keys (`GetChildKeys([], null)`); `Bind` ignores a nested object under a known name. TODO T067 item 2 records `{"MaxJobs": {"value": 2}}`. |
| Consequence | such a file starts the server with the default limit and no error. |
| Evidence | src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:429-446; docs/TODO.md:263:T067 |
| Affects | [[CMP-06 Command Line\|CMP-06]], [[UC32 Start and Configure Job Server\|UC32]], [[Limits#BR-010 Server Limits Defaults And Bounds\|BR-010]], [[NFR#NFR-006 Server Configuration Layers\|NFR-006]], [[AC-32 Start and Configure Job Server#AC-32.06\|AC-32.06]] |

### FND-055 Client Hides Server Reason After Reset

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | `JobClient` maps any `HttpRequestException` during send to `Message_ServerUnreachable` (exit 5). When the server answers 503 at its job time limit and resets after Kestrel's 5 s drain, the answer is not read. TODO T077 records this. |
| Consequence | `zpp --server` with a slow upload prints "could not reach the server" instead of the server's job-timeout problem. |
| Evidence | src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:544-549; docs/TODO.md:191-195:T077 |
| Affects | [[CMP-06 Command Line\|CMP-06]], [[UC31 Run Job on Remote Server\|UC31]], [[Derivations#BR-017 Server Problem Kind To Exit Code\|BR-017]], [[AC-31 Run Job on Remote Server#AC-31.08\|AC-31.08]] |

### FND-056 Job Slot Held During Slow Download

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | `CompileAsync` / `ListScenariosAsync` write the answer inside the endpoint (`answer.Result.ExecuteAsync`), and the jobs rate limiter frees the slot when the endpoint returns. TODO T069 records this. |
| Consequence | a client that reads a large answer slowly keeps a job slot after the job ended; only Kestrel's minimum response data rate bounds it, and `JobClient.GetRequestTimeout` does not count it. |
| Evidence | src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:143-161; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:320-324:RequireRateLimiting; docs/TODO.md:240-246:T069 |
| Affects | [[CMP-06 Command Line\|CMP-06]], [[UC33 Submit Compile Job via API\|UC33]], [[NFR#NFR-055 Server Admission Control\|NFR-055]], [[NFR#NFR-074 Request Input Limits\|NFR-074]] |

### FND-057 MSI Shortcut Key Path In HKCU

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | the per-machine MSI has an advertised start-menu shortcut, and component `DesktopShortcut` uses an `HKCU` registry value as key path. TODO T073 records the risk; not tested. |
| Consequence | for a second user the key path is missing, which in Windows Installer usually triggers a repair that may ask for the MSI file (untested in repo). |
| Evidence | pkg/Zametek.ProjectPlan.MsiPackager/DesktopComponents.wxs:23:Advertise, :50-64:DesktopShortcut; docs/TODO.md:218-224:T073 |
| Affects | [[CMP-04 Desktop\|CMP-04]], [[NFR#NFR-027 MSI Installer\|NFR-027]] |

### FND-058 Windows Not Built In CI

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | `ci.yml` has one job on `ubuntu-24.04`; the WapPackager projects are skipped. TODO T052 records that Windows-only paths (MS Project import via IKVM, file sharing, backslash paths) are gated only by the maintainer's hook. |
| Consequence | a Windows-only regression of the shipped desktop / MSI is not caught by CI. |
| Evidence | .github/workflows/ci.yml:21, :114-121; docs/TODO.md:389-393:T052 |
| Affects | [[CMP-04 Desktop\|CMP-04]], [[NFR#NFR-013 CI Workflow\|NFR-013]], [[NFR#NFR-020 Operating Systems And Architectures\|NFR-020]] |

### FND-059 Graph Lines Not Rerouted After Lost Capture

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | a release calls `OnNodeMoved` (which reroutes); a lost pointer capture puts the node back at its start position and reroutes nothing. Recorded as G003. |
| Consequence | after Alt+Tab during a drag the edges of that node keep the approximate drag route (G003 measured 5,906 changed pixels). |
| Evidence | src/Zametek.Graphs.Avalonia/Controls/GraphNodeDragBehavior.cs:112:OnNodeMoved; :130:OnPointerCaptureLost; :139; src/Zametek.Graphs.Avalonia/TODO.md:23:G003 |
| Affects | [[CMP-11 Graphs Avalonia\|CMP-11]], [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] |

### FND-060 GraphML Schema Classes In Global Namespace

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | the xsd-generated GraphML classes have no namespace and are public (`data`, `ShapeNode`, `graphml`, ...); public `GraphMLBuilder.ToGraphML` returns `graphml`. Recorded as G004 item 1. |
| Consequence | each consumer of the library gets these public types in the global namespace. |
| Evidence | src/Zametek.Graphs.Avalonia/Serialization/Schema/GraphmlSchemaClass.cs:26:data; :1417:graphml; src/Zametek.Graphs.Avalonia/Serialization/GraphMLBuilder.cs:5:GraphMLBuilder; :9:ToGraphML; src/Zametek.Graphs.Avalonia/TODO.md:19:G004 |
| Affects | [[CMP-11 Graphs Avalonia\|CMP-11]], [[NFR#NFR-097 Interoperability Export Formats\|NFR-097]] |

### FND-061 Layout Engine Does Not Check The Diagram

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | `MsaglGraphLayoutEngine` looks up nodes by id with the indexer and builds dictionaries with `ToDictionary`, with no check first; the node font size divides by the label length. Recorded as G004 item 2. |
| Consequence | an edge to a missing node gives `KeyNotFoundException`, a duplicate node id gives `ArgumentException`, an empty label gives an unbounded font size. |
| Evidence | src/Zametek.Graphs.Avalonia/Rendering/Msagl/MsaglGraphLayoutEngine.cs:56:NodeLabelFontSize; :93:ToDictionary; :100:drawingNodeLookup; :126; :218; src/Zametek.Graphs.Avalonia/TODO.md:20:G004 |
| Affects | [[CMP-11 Graphs Avalonia\|CMP-11]], [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] |

### FND-062 Graph Layout And Raster Work On UI Thread

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | `ResetLayout` runs the MSAGL layout on the UI thread (context menu), while `Refresh` runs the same `BuildLayout` off it and marshals only the populate. The high-fidelity raster export PNG-encodes and decodes the bitmap in memory. Recorded as G004 item 3 (not measured). |
| Consequence | a large graph can block the UI during Reset Layout and high-fidelity export. |
| Evidence | src/Zametek.Graphs.Avalonia/ViewModels/InteractiveGraphViewModel.cs:231:Refresh; :307:ResetLayout; :624:BuildLayout; src/Zametek.Graphs.Avalonia/Rendering/InteractiveGraphRasterRenderer.cs:135:Save; :136:FromEncodedData; src/Zametek.Graphs.Avalonia/TODO.md:21:G004 |
| Affects | [[CMP-11 Graphs Avalonia\|CMP-11]], [[UC19 Inspect Arrow and Vertex Graphs\|UC19]], [[NFR#NFR-038 Raster Export Size Cap\|NFR-038]] |

### FND-063 Synced Multi Combo Box Workaround

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | the two chart filters use the `SyncedMultiComboBox` subclass to correct Ursa 2.2.0 `MultiComboBox` selection sync; the activity grid, resource grid and both edit dialogs still use the plain control. Recorded as T030. |
| Consequence | the workaround stays until Ursa is fixed; the plain-control places are not covered by the fix (T030: no test shows a fault there yet). |
| Evidence | src/Zametek.View.ProjectPlan/Controls/SyncedMultiComboBox.cs:23; src/Zametek.View.ProjectPlan/EarnedValueChartManagement/EarnedValueChartManagerView.axaml:25; src/Zametek.View.ProjectPlan/GanttChartManagement/GanttChartManagerView.axaml:30; src/Zametek.View.ProjectPlan/ActivityManagement/ActivitiesManagerView.axaml:1095; src/Zametek.View.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerView.axaml:572; docs/TODO.md:581:T030 |
| Affects | [[CMP-10 View\|CMP-10]], [[UC16 Review Gantt Chart\|UC16]], [[UC18 Review Earned Value Chart\|UC18]] |

### FND-064 No Screen Reader Names

| Field | Value |
|---|---|
| Kind | known-issue |
| Observation | no `.axaml` file under `src` sets `AutomationProperties`. Recorded as T048. |
| Consequence | icon-only buttons, charts and graphs have no accessible name. |
| Evidence | src/Zametek.View.ProjectPlan/MainView.axaml:1 (0 hits of `AutomationProperties` in all src .axaml); docs/TODO.md:425:T048 |
| Affects | [[CMP-10 View\|CMP-10]], [[CMP-11 Graphs Avalonia\|CMP-11]] |

## Outdated docs

### FND-065 Repo doc differs from code: docs/API.md

| Field | Value |
|---|---|
| Kind | outdated-doc |
| Observation | 14 place(s): SI01.01: `API.md` validation-failed still lists a shape-value check. In the code, a bad shape value gives `simulation-not-possible`. / SI01.06: `API.md:113` (Caching) names only info and the description as cacheable. The schema is also sent with `public, max-age=3600` (`ProjectEndpoints.cs` ~245). / SI01.07: the API.md Probes section leaves out the 403; openapi lists it. openapi also does not list `X-Content-Type-Options` on these responses. / SI01.08: `docs/API.md` line 97 says only the probes, the description and the schema need no key. In the code, any path outside `/v1` is not checked, for example an unknown path that returns 404. / SI01.08: `API.md:113` names two exceptions to `no-store`. There are three: `/v1/schemas/project` is cached too. / SI03.06: suffixes match `docs/API.md` line 176 and `docs/SIMULATION-PLAN.md` line 313. `docs/API.md` line 177 says the workbook has a sheet for the settings and for each CSV; code also writes a separate **Percentiles** sheet and names the activities sheet **Criticalities**. / UC22: `docs/API.md` line 177 misses the Percentiles sheet and calls the activities sheet differently (Criticalities). / UC32: when warm-up fails the server keeps running but is never ready; `docs/API.md` does not say this. / UC33: the scenarios endpoint is queued like compile; `docs/API.md` does not say so. / UC34: the OpenAPI file says HEAD only returns 200; the code can also return 304 and 406. `Vary: Accept-Encoding` is not in the spec. `docs/API.md` does not list the schema as cacheable. / BR-007: any path outside /v1 (health probes, but also unknown paths) skips the check (see SI01.08 notes; docs/API.md:97 says only probes, description and schema). / NFR-072: docs/API.md:876 records HSTS/CORS absence as deviation SEC-3/SEC-15. / NFR-078: docs/API.md:858 says server never fetches a URL (consistent). / NFR-092: docs/API.md:880 describes same rule. |
| Consequence | a reader of this doc expects behaviour the code does not have |
| Evidence | docs/API.md |
| Affects | [[SI01.01.CompileProject\|SI01.01]]; [[SI01.06.GetProjectSchema\|SI01.06]]; [[SI01.07.HealthChecks\|SI01.07]]; [[SI01.08.ServerTransportAndSecurity\|SI01.08]]; [[SI03.06.SimulationExport\|SI03.06]]; [[UC22 Review and Export Simulation Results\|UC22]]; [[UC32 Start and Configure Job Server\|UC32]]; [[UC33 Submit Compile Job via API\|UC33]]; [[UC34 Discover API and Server Limits\|UC34]]; [[Security#BR-007 API Key Check On Requests\|BR-007]]; [[NFR#NFR-072 Response Hardening Headers\|NFR-072]]; [[NFR#NFR-078 Outbound Links Fixed\|NFR-078]]; [[NFR#NFR-092 Breaking Change Gate\|NFR-092]] |

### FND-066 Repo doc differs from code: docs/openapi.yaml

| Field | Value |
|---|---|
| Kind | outdated-doc |
| Observation | 1 place(s): SI01.07: `docs/openapi.yaml` line 515-528 and `docs/COMMAND-LINE.md` line 361-362 list GET only. |
| Consequence | a reader of this doc expects behaviour the code does not have |
| Evidence | docs/openapi.yaml |
| Affects | [[SI01.07.HealthChecks\|SI01.07]] |

### FND-067 Repo doc differs from code: docs/COMMAND-LINE.md

| Field | Value |
|---|---|
| Kind | outdated-doc |
| Observation | 10 place(s): SI02.01: compiler errors (exit 3) are printed in red on **stdout**, while `docs/COMMAND-LINE.md` says diagnostics never go to stdout. JSON also has `NetworkDuration` (not in the table) and `TrackedScenarios[].Errors` (not documented). / SI02.02: an unsupported extension gives exit 1, not 2 (usage); `docs/COMMAND-LINE.md` does not cover this case. `.xml` appears only in `--help`. / SI02.04: `docs/COMMAND-LINE.md` does not say that `-o` / `-x` failures stop the run without metrics while chart failures do not. Extensions are lower-case enum names (`.jpeg`, not `.jpg`), inferred from code, not run. / SI02.06: a 401 on `v1/info` gives no warning (Debug log only), the failure shows on the POST as exit 5. `docs/COMMAND-LINE.md` lists only some kinds for exit 1, and does not quantify the retry back-off. / SI02.07: `--max-connections` help says "defaults to 100, or more for many jobs"; real formula `max(100, 2 x jobs + queue + 10)` (as in `docs/COMMAND-LINE.md` line 398). / UC28: compiler errors (exit 3) go to stdout; `docs/COMMAND-LINE.md` says diagnostics never go to stdout. / UC29: `docs/COMMAND-LINE.md` does not say that a failed -o or -x stops the run without metrics, while a failed chart does not. / ENT-13: docs/COMMAND-LINE.md:128 says desktop reads `CompilationTimeoutMilliseconds` from settings file - matches code. / NFR-030: docs/COMMAND-LINE.md:261 says a plan that takes a new zpp process ~750 ms takes a warm server ~25 ms (measurement, not in code) / NFR-066: docs/COMMAND-LINE.md:261 gives about 750 ms versus about 25 ms per run (measurement) |
| Consequence | a reader of this doc expects behaviour the code does not have |
| Evidence | docs/COMMAND-LINE.md |
| Affects | [[SI02.01.CompileCommand\|SI02.01]]; [[SI02.02.ImportCommand\|SI02.02]]; [[SI02.04.OutputOptions\|SI02.04]]; [[SI02.06.ClientMode\|SI02.06]]; [[SI02.07.ServeCommand\|SI02.07]]; [[UC28 Compile Project from Command Line\|UC28]]; [[UC29 Generate Reports from Command Line\|UC29]]; [[ENT-13 App Settings\|ENT-13]]; [[NFR#NFR-030 Warm Server Engine\|NFR-030]]; [[NFR#NFR-066 No Performance Targets In Code\|NFR-066]] |

### FND-068 Repo doc differs from code: docs/CLIENT-SERVER-QUICK-START.md

| Field | Value |
|---|---|
| Kind | outdated-doc |
| Observation | 2 place(s): SI02.07: `docs/CLIENT-SERVER-QUICK-START.md` line 87-88, 281-282 and 351-352 show these lines without the `[HH:mm:ss INF]` prefix and leave out `Hosting environment:` and `Content root path:`. / UC32: `docs/CLIENT-SERVER-QUICK-START.md` line 87-88, 281-282 and 351-352 show these lines without the `[HH:mm:ss INF]` prefix and leave out `Hosting environment:` and `Content root path:`. |
| Consequence | a reader of this doc expects behaviour the code does not have |
| Evidence | docs/CLIENT-SERVER-QUICK-START.md |
| Affects | [[SI02.07.ServeCommand\|SI02.07]]; [[UC32 Start and Configure Job Server\|UC32]] |

### FND-069 Repo doc differs from code: docs/PROJECT-FILE.md

| Field | Value |
|---|---|
| Kind | outdated-doc |
| Observation | 11 place(s): SI03.01: `docs/PROJECT-FILE.md` line 13 lists ids as required, but the schema root requires only `Version` (ids are required per item). Version `0.1.0` without "v", the unknown-version error and the atomic save are not documented. / SI03.03: `docs/PROJECT-FILE.md` names only some sheets, not the size limits, the 20+ problem codes, the CSV report, or that chart sheets are export-only. / ENT-01: schema:13-17 lists `Id` without `required`; docs/PROJECT-FILE.md:13 says schema requires "the version, and the ids of the nodes, the files...". Code: missing project Id -> Guid.Empty -> replaced by new GUID (SettingServiceBase.cs:171). Consistent. / ENT-01: PROJECT-FILE.md:154 "puts the first node of the cycle ... at the top of the tree". Code puts EVERY node found in a cycle at top level (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:759-765, IsInCycle :797-810) in processing order; a second node of a 2-cycle may already have been re-parented when checked. Behaviour on desktop = all cycle members whose walk returns to themselves get ParentId=Root. / ENT-02: PROJECT-FILE.md:136 "times of the nodes are moments, and the schedule does not use them" - code: used only for sort/tie-break, "most recently modified" choice after delete (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1334-1337), and save order (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2576). Consistent. / ENT-03: docs/PROJECT-FILE.md:172 says a scenario that does not give NonWorkingDayMode has None; code: type default None (src/Zametek.Common.ProjectPlan/Settings/ProjectScenarioDisplaySettingsModel.cs:10), but a NEW scenario in the app takes AppSettings.DefaultNonWorkingDayMode (ProjectScenarioHelper.cs:549). Consistent for files. / ENT-10: ProjectScenarioHelper.cs:666 cites docs/PROJECT-FILE.md for omittable lists; PROJECT-FILE.md has no ActivitySeverities mention (grep empty). / BR-030: docs/PROJECT-FILE.md:178 says the rule starts on ProjectStart when no StartDateTime; code also takes the earlier search start when the count reaches before ProjectStart. / BR-113: ProjectScenarioHelper.cs:666 refers to docs/PROJECT-FILE.md for omitted lists; that doc does not mention ActivitySeverities. / BR-028: docs/PROJECT-FILE.md:182-184 matches.; ENT-01 Invariants say "Desktop load does NOT run PlanCheck" - true, but desktop open does run the holiday check on every scenario (MainViewModel.cs:716). / BR-093: docs/PROJECT-FILE.md:154 says the app puts "the first node of the cycle" at the top; code puts every node whose walk returns to itself at the top (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:762-765). |
| Consequence | a reader of this doc expects behaviour the code does not have |
| Evidence | docs/PROJECT-FILE.md |
| Affects | [[SI03.01.ProjectFileZpp\|SI03.01]]; [[SI03.03.ExcelScenarioWorkbook\|SI03.03]]; [[ENT-01 Project\|ENT-01]]; [[ENT-02 Scenario Node\|ENT-02]]; [[ENT-03 Scenario\|ENT-03]]; [[ENT-10 Activity Severity\|ENT-10]]; [[Derivations#BR-030 Holiday Rule Anchor Date\|BR-030]]; [[Derivations#BR-113 Default Severity Bands\|BR-113]]; [[Validations#BR-028 Holiday Rule Readable By Calendar\|BR-028]]; [[Validations#BR-093 Node Ids Unique And Tree Acyclic\|BR-093]] |

### FND-070 Repo doc differs from code: docs/ARCHITECTURE.md

| Field | Value |
|---|---|
| Kind | outdated-doc |
| Observation | 4 place(s): UC06: `docs/ARCHITECTURE.md` line 534 says the app never uses `DateTime.Today`; `SyncToday` uses it directly. / UC14: `docs/ARCHITECTURE.md` says the risk metrics rebuild without a compile; the code also requests a compile on every severity change. / UC15: `docs/ARCHITECTURE.md` line 32 says the edit handler checks for uncompiled activities; the code checks `HasUnabsorbedInputs()`. / BR-038: docs/ARCHITECTURE.md:534 says the app never uses DateTime.Today; SyncToday uses it (src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:524). |
| Consequence | a reader of this doc expects behaviour the code does not have |
| Evidence | docs/ARCHITECTURE.md |
| Affects | [[UC06 Set Project Start and Today\|UC06]]; [[UC14 Configure Activity Severities\|UC14]]; [[UC15 Compile Schedule\|UC15]]; [[State#BR-038 Today Is A Local Date\|BR-038]] |

### FND-071 Repo doc differs from code: docs/TODO.md

| Field | Value |
|---|---|
| Kind | outdated-doc |
| Observation | 4 place(s): UC13: every add, edit or delete rewrites all rules through the dock's limited parser, so rules can change silently (`docs/TODO.md` T081). / ENT-10: docs/TODO.md:473 — says docs should define "critical" (slack 0 or critical band); no definition in code beyond lowest-SlackLimit band = critical weight. / NFR-043: docs/TODO.md:262 notes fixed `.tmp` name collides with a user file of that name and with two concurrent writers / NFR-045: docs/TODO.md:46 records the open question of making the 5 min configurable |
| Consequence | a reader of this doc expects behaviour the code does not have |
| Evidence | docs/TODO.md |
| Affects | [[UC13 Maintain Holidays and Working Days\|UC13]]; [[ENT-10 Activity Severity\|ENT-10]]; [[NFR#NFR-043 Atomic File Writes\|NFR-043]]; [[NFR#NFR-045 Periodic Recovery Copy\|NFR-045]] |

### FND-072 Repo doc differs from code: docs/zpp.schema.json

| Field | Value |
|---|---|
| Kind | outdated-doc |
| Observation | 15 place(s): ENT-04: docs/zpp.schema.json:183 calls Duration "Calculated"; code agrees (recomputed at build, src/Zametek.ViewModel.ProjectPlan/ProjectPlanMapper.cs:163 + M:367), but it is still the fallback ML when MostLikelyDuration absent. / ENT-04: docs/zpp.schema.json:230-237 MinimumFreeSlack `minimum: 0`; code does not reject negatives, it clamps to 0 (M:1102-1105). Same for MostLikelyDuration (docs/zpp.schema.json:191 says so). / ENT-04: docs/zpp.schema.json:274-288 ColorFormat A/R/G/B plain integer; code type is byte 0..255 (src/Zametek.Common.ProjectPlan/Display/ColorFormatModel.cs:6-12). / ENT-06: docs/zpp.schema.json:466-602 allows negative UnitCost/UnitBilling/FixedCost/FixedBilling and AllocationOrder; UI rejects negative (src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:227-271, axaml Minimum=0). / ENT-06: docs/zpp.schema.json:472 Name is `string\|null` in storage; domain default "" (CR:12). / ENT-08: docs/zpp.schema.json:617 Name is `string` (not nullable) unlike Resource Name; domain default "". / ENT-10: docs/zpp.schema.json:357-366 — no min/max, no required; code UI enforces ≥0 only. / ENT-11: docs/zpp.schema.json:1132-1154 gives no min/max/default for Iterations, ModifiedBetaShape, Seed; code: default 5000/4.0/1, iterations 1..1 000 000, shape >0 (checked at run, not on load). / ENT-14: none in `docs/zpp.schema.json` (no recovery terms; info `.json` has no schema, unversioned, src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:205-217). / BR-061: docs/zpp.schema.json gives no meaning of PlanningDependencies (UC09 Notes:67). / BR-075: docs/zpp.schema.json:185-206 declares `minimum: 0` for MostLikely/Optimistic/Pessimistic; code does not reject, it clamps (schema description says "A value below 0 is 0", "A value above ML is ML", "below ML is ML" - consistent). / BR-065: docs/zpp.schema.json:230-237 says minimum 0; code clamps in UI, rejects at compile. / BR-125: docs/zpp.schema.json:1132-1154 gives no min/max/default. / BR-111: docs/zpp.schema.json:357-366 gives no minimum. / BR-136: docs/zpp.schema.json:466-602 allows negative values. |
| Consequence | a reader of this doc expects behaviour the code does not have |
| Evidence | docs/zpp.schema.json |
| Affects | [[ENT-04 Activity\|ENT-04]]; [[ENT-06 Resource\|ENT-06]]; [[ENT-08 Work Stream\|ENT-08]]; [[ENT-10 Activity Severity\|ENT-10]]; [[ENT-11 Simulation Settings and Result\|ENT-11]]; [[ENT-14 Recovery Copy\|ENT-14]]; [[Calculations#BR-061 Planning Dependencies Schedule Like Dependencies\|BR-061]]; [[Constraints#BR-075 Estimate Ordering Rule\|BR-075]]; [[Derivations#BR-065 Minimum Free Slack Not Negative\|BR-065]]; [[Limits#BR-125 Simulation Iterations Range\|BR-125]]; [[Validations#BR-111 Severity Values Not Negative\|BR-111]]; [[Validations#BR-136 Resource Rates Not Negative\|BR-136]] |

### FND-073 Repo doc differs from code: docs/RESTFUL-API-GUIDE.md

| Field | Value |
|---|---|
| Kind | outdated-doc |
| Observation | 1 place(s): NFR-122: docs/RESTFUL-API-GUIDE.md:195 says title/detail MAY follow Accept-Language; code does not. |
| Consequence | a reader of this doc expects behaviour the code does not have |
| Evidence | docs/RESTFUL-API-GUIDE.md |
| Affects | [[NFR#NFR-122 Server Problem Texts\|NFR-122]] |

### FND-074 Repo doc differs from code: docs/BUILDING.md

| Field | Value |
|---|---|
| Kind | outdated-doc |
| Observation | 1 place(s): NFR-018: docs/BUILDING.md:5 says each project uses `net10.0`; the browser project uses `net10.0-browser`. |
| Consequence | a reader of this doc expects behaviour the code does not have |
| Evidence | docs/BUILDING.md |
| Affects | [[NFR#NFR-018 Target Frameworks\|NFR-018]] |

## Test gaps

### FND-075 Untested behaviour in UC01

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 2 of 9 acceptance scenarios have no test: AC-01.05 Unsaved changes, discard declined; AC-01.06 Open dialog cancelled |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-01 Open Project File.md (Evidence = no test) |
| Affects | [[UC01 Open Project File\|UC01]]; [[AC-01 Open Project File#AC-01.05\|AC-01.05]]; [[AC-01 Open Project File#AC-01.06\|AC-01.06]] |

### FND-076 Untested behaviour in UC02

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 1 of 9 acceptance scenarios have no test: AC-02.09 Save As dialog cancelled |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-02 Save Project File.md (Evidence = no test) |
| Affects | [[UC02 Save Project File\|UC02]]; [[AC-02 Save Project File#AC-02.09\|AC-02.09]] |

### FND-077 Untested behaviour in UC04

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 2 of 10 acceptance scenarios have no test: AC-04.09 Default file name; AC-04.10 Project change marks unchanged |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-04 Export Project Scenario to Excel.md (Evidence = no test) |
| Affects | [[UC04 Export Project Scenario to Excel\|UC04]]; [[AC-04 Export Project Scenario to Excel#AC-04.09\|AC-04.09]]; [[AC-04 Export Project Scenario to Excel#AC-04.10\|AC-04.10]] |

### FND-078 Untested behaviour in UC06

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 1 of 10 acceptance scenarios have no test: AC-06.08 Sync Today |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-06 Set Project Start and Today.md (Evidence = no test) |
| Affects | [[UC06 Set Project Start and Today\|UC06]]; [[AC-06 Set Project Start and Today#AC-06.08\|AC-06.08]] |

### FND-079 Untested behaviour in UC07

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 1 of 10 acceptance scenarios have no test: AC-07.10 Copy or link drag refused |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-07 Maintain Activities.md (Evidence = no test) |
| Affects | [[UC07 Maintain Activities\|UC07]]; [[AC-07 Maintain Activities#AC-07.10\|AC-07.10]] |

### FND-080 Untested behaviour in UC09

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 2 of 10 acceptance scenarios have no test: AC-09.06 Minimum free slack with maximum latest finish; AC-09.07 Negative minimum free slack |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-09 Define Dependencies and Constraints.md (Evidence = no test) |
| Affects | [[UC09 Define Dependencies and Constraints\|UC09]]; [[AC-09 Define Dependencies and Constraints#AC-09.06\|AC-09.06]]; [[AC-09 Define Dependencies and Constraints#AC-09.07\|AC-09.07]] |

### FND-081 Untested behaviour in UC10

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 4 of 11 acceptance scenarios have no test: AC-10.01 Add resource with defaults; AC-10.02 Duplicate one resource; AC-10.07 Negative rate rejected; AC-10.10 All explicit targets with untargeted activity |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-10 Maintain Resources.md (Evidence = no test) |
| Affects | [[UC10 Maintain Resources\|UC10]]; [[AC-10 Maintain Resources#AC-10.01\|AC-10.01]]; [[AC-10 Maintain Resources#AC-10.02\|AC-10.02]]; [[AC-10 Maintain Resources#AC-10.07\|AC-10.07]]; [[AC-10 Maintain Resources#AC-10.10\|AC-10.10]] |

### FND-082 Untested behaviour in UC11

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 2 of 9 acceptance scenarios have no test: AC-11.01 Add work stream; AC-11.02 Duplicate one work stream |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-11 Maintain Work Streams.md (Evidence = no test) |
| Affects | [[UC11 Maintain Work Streams\|UC11]]; [[AC-11 Maintain Work Streams#AC-11.01\|AC-11.01]]; [[AC-11 Maintain Work Streams#AC-11.02\|AC-11.02]] |

### FND-083 Untested behaviour in UC12

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 4 of 10 acceptance scenarios have no test: AC-12.04 Grid row commit writes targets; AC-12.08 Operator OR / AND / ACTIVE_AND; AC-12.09 Target resource not available; AC-12.10 Target work streams set phase span |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-12 Assign Resources and Work Streams.md (Evidence = no test) |
| Affects | [[UC12 Assign Resources and Work Streams\|UC12]]; [[AC-12 Assign Resources and Work Streams#AC-12.04\|AC-12.04]]; [[AC-12 Assign Resources and Work Streams#AC-12.08\|AC-12.08]]; [[AC-12 Assign Resources and Work Streams#AC-12.09\|AC-12.09]]; [[AC-12 Assign Resources and Work Streams#AC-12.10\|AC-12.10]] |

### FND-084 Untested behaviour in UC13

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 2 of 11 acceptance scenarios have no test: AC-13.06 Dialog cancelled; AC-13.08 Every-day rule cleared in dialog |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-13 Maintain Holidays and Working Days.md (Evidence = no test) |
| Affects | [[UC13 Maintain Holidays and Working Days\|UC13]]; [[AC-13 Maintain Holidays and Working Days#AC-13.06\|AC-13.06]]; [[AC-13 Maintain Holidays and Working Days#AC-13.08\|AC-13.08]] |

### FND-085 Untested behaviour in UC14

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 4 of 8 acceptance scenarios have no test: AC-14.03 Add band; AC-14.04 Duplicate band; AC-14.05 Negative value rejected; AC-14.06 Max band re-added after delete |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-14 Configure Activity Severities.md (Evidence = no test) |
| Affects | [[UC14 Configure Activity Severities\|UC14]]; [[AC-14 Configure Activity Severities#AC-14.03\|AC-14.03]]; [[AC-14 Configure Activity Severities#AC-14.04\|AC-14.04]]; [[AC-14 Configure Activity Severities#AC-14.05\|AC-14.05]]; [[AC-14 Configure Activity Severities#AC-14.06\|AC-14.06]] |

### FND-086 Untested behaviour in UC16

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 1 of 8 acceptance scenarios have no test: AC-16.08 Annotation style |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-16 Review Gantt Chart.md (Evidence = no test) |
| Affects | [[UC16 Review Gantt Chart\|UC16]]; [[AC-16 Review Gantt Chart#AC-16.08\|AC-16.08]] |

### FND-087 Untested behaviour in UC17

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 1 of 7 acceptance scenarios have no test: AC-17.06 Compilation errors give an empty chart |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-17 Review Resource Chart.md (Evidence = no test) |
| Affects | [[UC17 Review Resource Chart\|UC17]]; [[AC-17 Review Resource Chart#AC-17.06\|AC-17.06]] |

### FND-088 Untested behaviour in UC18

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 1 of 8 acceptance scenarios have no test: AC-18.06 Several series groups suppress projections |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-18 Review Earned Value Chart.md (Evidence = no test) |
| Affects | [[UC18 Review Earned Value Chart\|UC18]]; [[AC-18 Review Earned Value Chart#AC-18.06\|AC-18.06]] |

### FND-089 Untested behaviour in UC20

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 1 of 10 acceptance scenarios have no test: AC-20.10 Hide cost or billing hides blocks and copy rows |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-20 Review Project and Resource Metrics.md (Evidence = no test) |
| Affects | [[UC20 Review Project and Resource Metrics\|UC20]]; [[AC-20 Review Project and Resource Metrics#AC-20.10\|AC-20.10]] |

### FND-090 Untested behaviour in UC22

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 1 of 13 acceptance scenarios have no test: AC-22.13 Browser host refuses exports |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-22 Review and Export Simulation Results.md (Evidence = no test) |
| Affects | [[UC22 Review and Export Simulation Results\|UC22]]; [[AC-22 Review and Export Simulation Results#AC-22.13\|AC-22.13]] |

### FND-091 Untested behaviour in UC23

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 4 of 10 acceptance scenarios have no test: AC-23.01 Store progress for a day; AC-23.02 Zero or empty removes the tracker; AC-23.04 Value above 100 is clamped; AC-23.06 Page index 0 or below |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-23 Record Activity Progress.md (Evidence = no test) |
| Affects | [[UC23 Record Activity Progress\|UC23]]; [[AC-23 Record Activity Progress#AC-23.01\|AC-23.01]]; [[AC-23 Record Activity Progress#AC-23.02\|AC-23.02]]; [[AC-23 Record Activity Progress#AC-23.04\|AC-23.04]]; [[AC-23 Record Activity Progress#AC-23.06\|AC-23.06]] |

### FND-092 Untested behaviour in UC24

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 1 of 10 acceptance scenarios have no test: AC-24.08 Value above 200 is clamped |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-24 Record Resource Effort.md (Evidence = no test) |
| Affects | [[UC24 Record Resource Effort\|UC24]]; [[AC-24 Record Resource Effort#AC-24.08\|AC-24.08]] |

### FND-093 Untested behaviour in UC25

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 4 of 10 acceptance scenarios have no test: AC-25.01 Create scenario in selected folder; AC-25.02 Name empty or already used; AC-25.03 Rename loaded scenario; AC-25.09 Tag add and remove |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-25 Organise Scenarios.md (Evidence = no test) |
| Affects | [[UC25 Organise Scenarios\|UC25]]; [[AC-25 Organise Scenarios#AC-25.01\|AC-25.01]]; [[AC-25 Organise Scenarios#AC-25.02\|AC-25.02]]; [[AC-25 Organise Scenarios#AC-25.03\|AC-25.03]]; [[AC-25 Organise Scenarios#AC-25.09\|AC-25.09]] |

### FND-094 Untested behaviour in UC26

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 2 of 9 acceptance scenarios have no test: AC-26.07 Folder selected; AC-26.08 Stored metrics trusted after switch |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-26 Switch Active Scenario.md (Evidence = no test) |
| Affects | [[UC26 Switch Active Scenario\|UC26]]; [[AC-26 Switch Active Scenario#AC-26.07\|AC-26.07]]; [[AC-26 Switch Active Scenario#AC-26.08\|AC-26.08]] |

### FND-095 Untested behaviour in UC27

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 2 of 10 acceptance scenarios have no test: AC-27.03 Empty chart; AC-27.09 Folder cannot be tracked |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-27 Compare Tracked Scenarios.md (Evidence = no test) |
| Affects | [[UC27 Compare Tracked Scenarios\|UC27]]; [[AC-27 Compare Tracked Scenarios#AC-27.03\|AC-27.03]]; [[AC-27 Compare Tracked Scenarios#AC-27.09\|AC-27.09]] |

### FND-096 Untested behaviour in UC32

| Field | Value |
|---|---|
| Kind | test-gap |
| Observation | 1 of 10 acceptance scenarios have no test: AC-32.10 Running jobs finish on shutdown |
| Consequence | a change to this behaviour is not caught by the test suite |
| Evidence | Acceptance/AC-32 Start and Configure Job Server.md (Evidence = no test) |
| Affects | [[UC32 Start and Configure Job Server\|UC32]]; [[AC-32 Start and Configure Job Server#AC-32.10\|AC-32.10]] |
