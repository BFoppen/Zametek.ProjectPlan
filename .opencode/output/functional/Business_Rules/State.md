# State

Business rules of category **state**. Overview: [[RULES]].

## BR-001 CLI Exit Code Contract

| Field | Value |
|---|---|
| Category | state |
| Rule | Every zpp run ends with a fixed exit code: 0 success (also --help, --version), 1 runtime failure, 2 usage error, 3 compilation errors, 4 compilation timeout, 5 server failure, 130 cancelled (Ctrl+C / SIGTERM). A run whose chart/graph export failed ends 1 even when the rest succeeded. |
| Formula / condition | UsageException -> 2; ServerException -> 5; GraphCompilationTimeoutException -> 4; JobStatus.CompilationErrors -> 3; CompletedWithErrors -> 1; OperationCanceled by user -> 130; other exception -> 1 |
| Enforced in | CLI (local run, client run, serve) |
| On violation | - |
| Applies to | [[UC28 Compile Project from Command Line\|UC28]], [[UC29 Generate Reports from Command Line\|UC29]], [[UC30 Simulate from Command Line\|UC30]], [[UC31 Run Job on Remote Server\|UC31]], [[UC32 Start and Configure Job Server\|UC32]], [[SI02.01.CompileCommand\|SI02.01]], [[SI02.02.ImportCommand\|SI02.02]], [[SI02.03.ListScenariosCommand\|SI02.03]], [[SI02.04.OutputOptions\|SI02.04]], [[SI02.05.SimulateCommand\|SI02.05]], [[SI02.06.ClientMode\|SI02.06]], [[SI02.07.ServeCommand\|SI02.07]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Console/ExitCode.cs:4:ExitCode; src/Zametek.ProjectPlan.CommandLine/Program.cs:95-116:Main; src/Zametek.ProjectPlan.CommandLine/Program.cs:570-590:OnParseErrors; src/Zametek.ProjectPlan.CommandLine/Console/JobConsoleHelper.cs:33-37,86:WriteResultAsync; src/Zametek.ProjectPlan.CommandLine/Console/JobConsoleHelper.cs:94-133:WriteFailureAsync; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:155-162:RunAsync; src/Zametek.ProjectPlan.CommandLine/Client/JobTranscriptHelper.cs:76:PlayAsync |

## BR-024 Calendar Change Recounts Activity Dates

| Field | Value |
|---|---|
| Category | state |
| Rule |  Also:  |
| Formula / condition | on change(start \| mode \| holidays): UpdateProjectStart(); PlanGraph.UpdateEarliestStartAndLatestFinishDateTimes(); IsProjectScenarioUpdated = true; RequestCompilation() |
| Enforced in | UI; file load; import; load |
| On violation | - |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[ENT-04 Activity\|ENT-04]], [[ENT-09 Holiday\|ENT-09]], [[UC06 Set Project Start and Today\|UC06]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC15 Compile Schedule\|UC15]]; [[ENT-03 Scenario\|ENT-03]], [[ENT-04 Activity\|ENT-04]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:793-828:RequestedProjectStart; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1073-1104:HolidaySettings; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:241-246:RefreshActivityDateTimes; src/Zametek.ViewModel.ProjectPlan/Core/ProjectScenarioDisplaySettingsViewModel.cs:108-132:NonWorkingDayMode; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1736-1748:ProcessProjectScenario; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:851-867:UpdateProjectStart; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1091-1101:HolidaySettings; src/Zametek.ViewModel.ProjectPlan/Core/ProjectScenarioDisplaySettingsViewModel.cs:120-130:NonWorkingDayMode |

## BR-038 Today Is A Local Date

| Field | Value |
|---|---|
| Category | state |
| Rule | Today is stored in the local time zone of the calculator clock. A new scenario starts with requested start = effective start = Today = the local start of today. Changing Today marks the scenario updated (without marking outputs stale) and requests no compile; charts redraw. The "Sync Today" command sets Today to the machine's DateTime.Today. |
| Formula / condition | Today = GetLocal(value.DateTime); new scenario: start = Today = GetLocalToday() |
| Enforced in | UI; file load; import |
| On violation | - |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[UC06 Set Project Start and Today\|UC06]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:869-886:Today; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:101-104:ctor; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:721-748:GetLocalToday/GetLocal; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:524:SyncToday; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:902-910:Today |

- Doc note: docs/ARCHITECTURE.md:534 says the app never uses DateTime.Today; SyncToday uses it (src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:524).

## BR-041 Auto Compile On Edit

| Field | Value |
|---|---|
| Category | state |
| Rule | With Auto Compile on, every change of a compile input (activity edit commit, start date, calendar, holidays, resources, work streams, graph settings) triggers a compile on a background thread. Auto Compile is on at app start. Switching it on compiles nothing by itself; the next edit does. |
| Formula / condition | compile due = AutoCompile AND inputRevision != snapshotRevision |
| Enforced in | UI (desktop/browser) |
| On violation | - (Auto Compile off: edits only mark inputs changed; no compile until Compile command) |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[ENT-04 Activity\|ENT-04]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:346:ctor (AutoCompile = true); src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:946-963:AutoCompile (AbsorbPendingInputs); src/Zametek.ViewModel.ProjectPlan/Core/CompilationScheduler.cs:252-258:IsDue/HasUnabsorbedInputs/AbsorbPendingInputs; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:570-582:RequestCompilation; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2556-2648:StartSubscriptions (UncompiledSub, CompileOnSettingsUpdateSub) |

## BR-042 Manual Compile Always Runs

| Field | Value |
|---|---|
| Category | state |
| Rule | The Compile command always compiles, also when Auto Compile is off and nothing changed. It first revises the trackers, then compiles. After a manual compile, pending auto-compiles drain only if Auto Compile is on. |
| Formula / condition | - |
| Enforced in | UI (Compile menu) |
| On violation | any exception (incl. timeout) shown in error dialog Title_Error with ex.Message |
| Applies to | [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:216:CompileCommand; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:620-641:ForceCompileAsync; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2293:RunCompile; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2381-2384:RunCompile(drainAfter) |

## BR-045 Timeout Keeps Previous Results And Turns Auto Compile Off

| Field | Value |
|---|---|
| Category | state |
| Rule | When a compile times out, nothing is published: the previous compilation and outputs stay on display, outputs are flagged stale, and Auto Compile is switched off so the next edit does not hang again. On scenario load/switch/import a timeout still completes the load (scenario whole, no new outputs), marks outputs stale and then reports the timeout. |
| Formula / condition | - |
| Enforced in | compile (UI) |
| On violation | HasStaleOutputs = true; AutoCompile = false; error logged "Compilation was cancelled after {ms}ms"; manual compile shows dialog; automatic compile swallows exception (no dialog) |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[UC15 Compile Schedule\|UC15]], [[UC26 Switch Active Scenario\|UC26]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:596-605:AbandonCompilation; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2361-2368:RunCompile; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:372-383:RunBuildCascade; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2634-2642:CompileOnSettingsUpdateSub; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1784-1800,1835-1840:ProcessProjectScenario; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1658-1672,1686-1691:ProcessProjectScenarioImport; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:958-991 |

## BR-047 Compilation Errors Suppress Outputs

| Field | Value |
|---|---|
| Category | state |
| Rule | When a compile has errors, HasCompilationErrors is set; arrow graph and vertex graph are empty and network, risk and financial/headcount metrics are not calculated (empty models). The output dock shows the error list. |
| Formula / condition | HasCompilationErrors = CompilationErrors.Any() |
| Enforced in | compile (UI) |
| On violation | errors listed; warning logged once on transition into failing state "Compilation failed with {n} error(s)" |
| Applies to | [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2341-2345,2370-2376:RunCompile; src/Zametek.ViewModel.ProjectPlan/Core/CompilationOutputService.cs:116-148; src/Zametek.ViewModel.ProjectPlan/Services/MetricCalculationService.cs:90,123,154 |

## BR-048 Unsaved And Stale Flags

| Field | Value |
|---|---|
| Category | state |
| Rule | IsProjectScenarioUpdated = scenario has unsaved changes; HasStaleOutputs = shown outputs no longer match the plan. Marking a compile-input change sets both. Publishing a compile also marks the scenario updated (file holds compiled values) but does not count as a change for save. Save clears IsProjectScenarioUpdated (and stale). Load/switch clears IsProjectScenarioUpdated; import sets it true. Reset clears both. |
| Formula / condition | MarkProjectScenario(v): HasStaleOutputs = v; IsProjectScenarioUpdated = v; non-input setters use trackStaleOutputs:false |
| Enforced in | UI |
| On violation | - |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[UC15 Compile Schedule\|UC15]], [[UC26 Switch Active Scenario\|UC26]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:639-676:IsProjectScenarioUpdated/MarkProjectScenario; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:683-696:HasStaleOutputs; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:248-257:SetIsProjectScenarioUpdated; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2347:RunCompile; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:783:Save; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1831-1833:ProcessProjectScenario; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1682-1684:ProcessProjectScenarioImport; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1537-1541:ResetProjectScenario |

- Doc note: flag is a title marker only; stale outputs indicator in window via src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:286-288.

## BR-049 Scenario Load Always Compiles

| Field | Value |
|---|---|
| Category | state |
| Rule | Loading or switching a scenario (and importing one) always compiles and builds all outputs in one bulk update, ignoring Auto Compile. Settings are applied in fixed order (start, today, non-working day mode, holidays, work streams, resources, graph settings, layouts, activities, trackers, rest of display settings) before the compile. Switching first saves the current scenario into the project (BuildProject); no unsaved-changes prompt. |
| Formula / condition | - |
| Enforced in | load; scenario switch; import |
| On violation | load error -> previous scenario restored (RestoreProjectScenario); timeout -> see R6 |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[UC26 Switch Active Scenario\|UC26]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1703-1801:ProcessProjectScenario; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1596-1672:ProcessProjectScenarioImport; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:954-991:LoadProjectScenarioFileInternal; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1007-1024:RestoreProjectScenario; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1583:ImportProjectScenarioFileAsync (RunAutoCompile after import) |

## BR-055 Automatic Work Failure Keeps Auto Compile

| Field | Value |
|---|---|
| Category | state |
| Rule | A non-timeout exception in automatic compile, output build or risk metric build is logged and flags outputs stale; Auto Compile stays on so the next edit can retry. |
| Formula / condition | - |
| Enforced in | compile (UI) |
| On violation | log "The {AutomaticWork} failed"; HasStaleOutputs = true; no dialog |
| Applies to | [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:618-622:AbandonAutomaticWork; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2643-2647,2676-2680,2696-2699 |

## BR-080 Reset Estimates

| Field | Value |
|---|---|
| Category | state |
| Rule | Reset estimates clears own O and P of the selected activities, so they follow ML again; ML and so the duration of an activity with no spread stay. Needs one or more selected rows. Activities without own estimates are skipped and do not mark the plan as updated. Field errors on O/P are cleared. Auto-compile runs after. |
| Formula / condition | OwnO, OwnP := null where HasOwnEstimates |
| Enforced in | UI (ResetEstimatesCommand) |
| On violation | command disabled with no selection; nothing changes for rows without own estimates |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC08 Estimate Activities\|UC08]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivitiesManagerViewModel.cs:45:ResetEstimatesCommand; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivitiesManagerViewModel.cs:259-273:ResetEstimatesInternal; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2231-2263:ResetActivityEstimates; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:931-936:ResetEstimates; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:500,526,550,579 |

## BR-084 Gantt Drag Cancel

| Field | Value |
|---|---|
| Category | state |
| Rule | A drag whose release does not arrive (pointer capture lost, e.g. Alt+Tab, or a move with no button down) stops with no change to the plan; the bar goes back to where the drag began. |
| Formula / condition | - |
| Enforced in | UI (Gantt chart) |
| On violation | drag cancelled, no edit |
| Applies to | [[UC16 Review Gantt Chart\|UC16]] |
| Source | src/Zametek.View.ProjectPlan/GanttChartManagement/GanttChartManagerView.axaml.cs:116-121:Gantt_PointerMoved; src/Zametek.View.ProjectPlan/GanttChartManagement/GanttChartManagerView.axaml.cs:213-225:Gantt_PointerCaptureLost; src/Zametek.View.ProjectPlan/GanttChartManagement/GanttChartManagerView.axaml.cs:227-243:CancelResizeDrag |

## BR-102 Save Clears Changes Only If Unchanged

| Field | Value |
|---|---|
| Category | state |
| Rule | A save clears the change marks only if neither the scenario revision nor the project revision moved during the write; otherwise the marks stay so the next save writes the change. Saved file: Current = loaded scenario, nodes ordered by CreatedOn, root tags not saved. |
| Formula / condition | revBefore == revAfter (scenario and project) -> reset marks |
| Enforced in | UI save |
| On violation | marks stay (title keeps asterisk) |
| Applies to | [[ENT-01 Project\|ENT-01]], [[ENT-02 Scenario Node\|ENT-02]], [[UC02 Save Project File\|UC02]] |
| Source | src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:762-784:SaveProjectFileInternalAsync; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2555-2576; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2627-2642:BuildProject |

## BR-108 Recovery Copy Lifecycle

| Field | Value |
|---|---|
| Category | state |
| Rule | One recovery copy per session, written every 5 minutes only when KeepRecoveryCopy is on, the project has unsaved changes and revisions differ from the last copy. The copy is deleted as soon as the project has no changes (save, close). Explicit copies (error, opened) ignore setting and revisions. End(keepCopy:false) waits at most 5 s for a running write. |
| Formula / condition | write if KeepRecoveryCopy && ProjectHasChanges && revisions != copied && !HasEnded |
| Enforced in | desktop only |
| On violation | silent skip; IO errors only logged |
| Applies to | [[ENT-14 Recovery Copy\|ENT-14]], [[UC05 Recover Unsaved Work\|UC05]], [[SI03.07.RecoveryCopies\|SI03.07]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:25:Interval; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:84:EndWait; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:132-142:WriteCopyIfChangedAsync; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:363-370; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:390-397:OnMainPropertyChanged; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:76-105 |

## BR-127 Simulation Needs Compiled Plan With Activities

| Field | Value |
|---|---|
| Category | state |
| Rule | A simulation run is refused when the plan has compilation errors or no activities. Only one run at a time; a second request while running is ignored. |
| Formula / condition | !HasCompilationErrors && activities.Count > 0 && !running |
| Enforced in | UI (run); CLI |
| On violation | "The plan has compilation errors, and cannot be simulated." (src/Zametek.Resource.ProjectPlan/Messages.resx:129); "The plan has no activities to simulate." (src/Zametek.Resource.ProjectPlan/Messages.resx:141); second run: silent no-op |
| Applies to | [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC30 Simulate from Command Line\|UC30]] |
| Source | src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:1008-1012,1026-1036:RunAsync |

## BR-134 Simulation Result Belongs To Revision

| Field | Value |
|---|---|
| Category | state |
| Rule | A result is kept only for the scenario revision it started on; if the scenario loads or resets during the run the result is thrown away. After a recompile the result is marked stale but kept. |
| Formula / condition | stale = hasResult && (hasStaleOutputs \|\| resultRevision != compilationRevision) |
| Enforced in | UI (run) |
| On violation | result discarded (load/reset) or shown as stale (recompile) |
| Applies to | [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC22 Review and Export Simulation Results\|UC22]] |
| Source | src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:198-206; :1044-1047,1087-1091,1116; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1274-1285:TrySetSimulationSummary |

## BR-138 Inactive Resource Excluded From Scheduling

| Field | Value |
|---|---|
| Category | state |
| Rule | An inactive resource is removed before scheduling, checks and limit counting. The infinite-resources test runs on the full list first, so a list with only inactive resources is scheduled with zero finite resources (not infinite). |
| Formula / condition | filtered = resources.Where(!IsInactive); infinite = resources.Count == 0 |
| Enforced in | compile (engine, simulation) |
| On violation | silent; targets on that resource may then raise P0060 (R7) |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[UC10 Maintain Resources\|UC10]], [[UC15 Compile Schedule\|UC15]], [[UC21 Run Monte Carlo Simulation\|UC21]] |
| Source | G Zametek.Maths.Graphs.Compilers/Compilers/VertexGraphCompiler.cs:243-245:Compile; G Zametek.Maths.Graphs.Compilers/Builders/VertexGraphBuilder.cs:988-991; G Zametek.Maths.Graphs.Compilers/Engines/SimulationIterationRunner.cs:86; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:502 |

- Doc note: UI tooltip Tooltip_IsInactive says "Disabled" (VM resx); business term inactive differs from scenario AreDisabled.

## BR-149 Removed Resource Or Work Stream Dropped From Targets

| Field | Value |
|---|---|
| Category | state |
| Rule | Removing a resource or work stream asks no confirmation; activities silently drop the id from their targets and the plan recompiles. Unknown target ids in a file give warning notFound and the desktop load drops them. |
| Formula / condition | - |
| Enforced in | UI; file load |
| On violation | silent drop; file warning notFound |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[ENT-06 Resource\|ENT-06]], [[ENT-08 Work Stream\|ENT-08]], [[UC10 Maintain Resources\|UC10]], [[UC11 Maintain Work Streams\|UC11]], [[UC12 Assign Resources and Work Streams\|UC12]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ResourceSelectorViewModel.cs:142-148; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:485-498; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1036; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:217-250; src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:170-204; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:273-276,299-300 |

## BR-150 Hidden From Charts Does Not Recompile

| Field | Value |
|---|---|
| Category | state |
| Rule | Changing only IsHiddenFromCharts of a resource or work stream marks the scenario changed but does not recompile; any other resource or work stream change pushes settings to activities and requests compilation. |
| Formula / condition | - |
| Enforced in | UI |
| On violation | - |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[ENT-08 Work Stream\|ENT-08]], [[UC10 Maintain Resources\|UC10]], [[UC11 Maintain Work Streams\|UC11]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:183-202; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:333-341,469-490; src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:238-249; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:714-771,1016-1070 |

## BR-169 Tracker Edit Triggers Recompile

| Field | Value |
|---|---|
| Category | state |
| Rule | A progress or timesheet edit commits through the row EndEdit, marks the scenario updated and requests a compile; the compile rebuilds the tracking series. A timesheet day is only created while the resource is in edit mode. ReviseTrackers only raises a revision counter. |
| Formula / condition | - |
| Enforced in | UI |
| On violation | edit for non-bookable activity cancelled |
| Applies to | [[UC23 Record Activity Progress\|UC23]], [[UC24 Record Resource Effort\|UC24]], [[UC18 Review Earned Value Chart\|UC18]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/TrackingManagement/TimesheetCellViewModel.cs:61-98; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs:63-94; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1428-1435:ReviseTrackers; src/Zametek.ViewModel.ProjectPlan/Core/CompilationOutputService.cs:74-78 |
