# Derivations

Business rules of category **derivation**. Overview: [[RULES]].

## BR-016 Client Request Timeout Derivation

| Field | Value |
|---|---|
| Category | derivation |
| Rule | Without --server-timeout the client asks /v1/info for the server limits (30 s limit) and derives a per-request timeout covering the queue rounds in front, the job itself and a margin. --server-timeout 0 means no limit. Invalid limits from the server or a non-answer other than timeout -> no limit (warning log). Answers above 1 GiB are refused. |
| Formula / condition | rounds = ceil(MaxQueue / MaxJobs) + 1; t = (JobTimeout + MaxCompileTimeout) * rounds; timeout = min(t + max(0.1 t, 30 s), uint.Max-1 ms) |
| Enforced in | CLI (client mode) |
| On violation | request over timeout -> exit 5 Message_ServerTimedOutFromLimits / Message_ServerTimedOut; /v1/info over 30 s -> exit 5 Message_ServerLimitsTimedOut; answer too large -> exit 5 Message_ServerAnswerTooLarge |
| Applies to | [[UC31 Run Job on Remote Server\|UC31]], [[UC34 Discover API and Server Limits\|UC34]], [[SI02.06.ClientMode\|SI02.06]], [[SI01.04.GetInfo\|SI01.04]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:35:LimitsTimeout; src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:77-81:c_RequestMargin; src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:592-671:WithRequestTimeoutAsync; src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:679-699:GetRequestTimeout; src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:511-520:PostAsync; src/Zametek.ProjectPlan.CommandLine/Client/ClientSettings.cs:29-31:MaxAnswerBytes; src/Zametek.ProjectPlan.CommandLine/Client/ClientSettingsHelper.cs:113-116:Resolve |

## BR-017 Server Problem Kind To Exit Code

| Field | Value |
|---|---|
| Category | derivation |
| Rule | In client mode the server problem maps to the local exit code: compilation-failed -> 3, compilation-timed-out -> 4, project-not-readable / scenario-not-selectable / simulation-not-possible / output-failed / unexpected-error (with console) -> 1; anything else (busy after 2 min, job-timeout, 401, 3xx, unreachable, invalid answer, unknown kind) -> 5. |
| Formula / condition | see GetExitCode switch |
| Enforced in | CLI (client mode) |
| On violation | - |
| Applies to | [[UC31 Run Job on Remote Server\|UC31]], [[SI02.06.ClientMode\|SI02.06]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:497-509:PostAsync; src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:729-738:GetExitCode; src/Zametek.ProjectPlan.CommandLine/Program.cs:108-111:Main |

## BR-019 Non-Working Day Mode Selects Calendar

| Field | Value |
|---|---|
| Category | derivation |
| Rule | The scenario's NonWorkingDayMode decides which days are not working days. None: every day is a working day. Weekends: Saturday and Sunday are off, the scenario holidays are ignored. CustomCalendar: only the scenario holidays are off (weekends work unless a holiday says otherwise). |
| Formula / condition | None -> nonWorking = {}; Weekends -> nonWorking = occurrences(FREQ=WEEKLY;BYDAY=SA,SU); CustomCalendar -> nonWorking = union(occurrences(h) for h in scenario.Holidays) |
| Enforced in | calendar (desktop, zpp, serve - shared DateTimeCalculator) |
| On violation | unknown enum value -> ArgumentOutOfRangeException "Unknown NonWorkingDayMode value: <v>" (desktop); zpp/serve file check -> notAllowed (see FindChoices) |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[ENT-09 Holiday\|ENT-09]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.Common.ProjectPlan/Other/NonWorkingDayMode.cs:4:NonWorkingDayMode; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:25-29:s_WeekendCalendarEvent; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:557-596:NonWorkingDayMode; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:92-150:AddAllDays/AddBusinessDays/AddCustomCalendarDays; src/Zametek.Resource.ProjectPlan/Messages.resx:225-226:Message_UnknownNonWorkingDayMode; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:265-266:FindChoices |

- Doc note: docs/PROJECT-FILE.md:170-176 matches.

## BR-020 Default Non-Working Day Mode

| Field | Value |
|---|---|
| Category | derivation |
| Rule | A new scenario in the app takes the app setting DefaultNonWorkingDayMode (type default None). A file or workbook that omits the mode gets None. Settings from v0.6.0 map DefaultUseBusinessDays=true to Weekends. |
| Formula / condition | newScenario.mode = AppSettings.DefaultNonWorkingDayMode; file/xlsx missing -> None |
| Enforced in | UI (new scenario); file load; import |
| On violation | - |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[ENT-13 App Settings\|ENT-13]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC03 Import Project Scenario\|UC03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:123:ctor; src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs:18:DefaultNonWorkingDayMode; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:629,640:ImportScenario; src/Zametek.Data.ProjectPlan/v0_6_0/Converter.cs:70; src/Zametek.Common.ProjectPlan/Settings/ProjectScenarioDisplaySettingsModel.cs:10 |

## BR-021 Default Holidays

| Field | Value |
|---|---|
| Category | derivation |
| Rule | A new scenario gets three holidays: weekends (FREQ=WEEKLY;BYDAY=SA,SU), Christmas Day (FREQ=YEARLY;BYMONTH=12;BYMONTHDAY=25) and New Year's Day (FREQ=YEARLY;BYMONTH=1;BYMONTHDAY=1), Ids 1-3. An import with at least one holiday replaces them all; an import with none keeps the defaults. A project file that has an empty list loads empty. |
| Formula / condition | holidays = import.Holidays.Count > 0 ? import.Holidays : defaults |
| Enforced in | UI (new scenario, reset); import |
| On violation | - |
| Applies to | [[ENT-09 Holiday\|ENT-09]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC03 Import Project Scenario\|UC03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:340-370:DefaultHolidaySettings; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:110:ctor; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1477:ClearSettings; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioHelper.cs:561-581:CreateImportedHolidaySettings; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1751:ProcessProjectScenario |

## BR-023 Work Starts On Notice

| Field | Value |
|---|---|
| Category | derivation |
| Rule | When the effective start falls on another day than the requested start, the UI shows "Work starts on <weekday> <date>" next to the start picker; otherwise the note is empty. |
| Formula / condition | requested.Date == effective.Date ? "" : Label_WorkStartsOn(effective) |
| Enforced in | UI |
| On violation | - |
| Applies to | [[UC06 Set Project Start and Today\|UC06]] |
| Source | src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:273-279:m_WorkStart; src/Zametek.Resource.ProjectPlan/Labels.resx:735:Label_WorkStartsOn |

## BR-030 Holiday Rule Anchor Date

| Field | Value |
|---|---|
| Category | derivation |
| Rule | A holiday rule repeats from its StartDateTime. A holiday without StartDateTime starts from the requested ProjectStart (not the effective start), or from the start of the counted range when that is earlier. Only the date of each occurrence counts (a day is the smallest unit). A one-day holiday = its date as StartDateTime with FREQ=DAILY;COUNT=1. |
| Formula / condition | anchor = h.StartDateTime ?? min(requestedProjectStart, searchStart); nonWorkingDays += { occ.StartTime.Date } |
| Enforced in | calendar |
| On violation | - |
| Applies to | [[ENT-09 Holiday\|ENT-09]], [[ENT-03 Scenario\|ENT-03]], [[UC13 Maintain Holidays and Working Days\|UC13]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:322-365:GetNonWorkingDaysFromCalendarEvents; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:802-806:RequestedProjectStart (calculator keeps requested start); src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:641-655:ProjectStart |

- Doc note: docs/PROJECT-FILE.md:178 says the rule starts on ProjectStart when no StartDateTime; code also takes the earlier search start when the count reaches before ProjectStart.

## BR-039 Year One Placeholder Offset

| Field | Value |
|---|---|
| Category | derivation |
| Rule | A local date in year 1, or one whose UTC moment would fall outside the .NET range, keeps offset +00:00 instead of the zone offset (e.g. a file without Today = 0001-01-01). Such dates are not searched for working days (effective start = requested). |
| Formula / condition | year == 1 OR utc out of range -> offset = 0 |
| Enforced in | calendar (all GetLocal calls: start, Today, holiday start) |
| On violation | - |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[ENT-09 Holiday\|ENT-09]], [[UC06 Set Project Start and Today\|UC06]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:729-748:GetLocal; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:47-50:s_FirstSearchableDate/s_LastSearchableDate; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:858-863:FirstWorkingDayOnOrAfter |

## BR-043 Compile Input Changes

| Field | Value |
|---|---|
| Category | derivation |
| Rule | These changes mark the scenario updated AND request a compile: requested project start, graph settings, resource settings, work stream settings, holiday settings, non-working day mode, and a committed activity edit (EndEdit). Today, other display settings, metrics, simulation settings/summary, and chart-hide switches mark the scenario updated but do NOT request a compile and do not mark outputs stale. |
| Formula / condition | - |
| Enforced in | UI |
| On violation | - |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[ENT-04 Activity\|ENT-04]], [[UC06 Set Project Start and Today\|UC06]], [[UC07 Maintain Activities\|UC07]], [[UC10 Maintain Resources\|UC10]], [[UC11 Maintain Work Streams\|UC11]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC14 Configure Activity Severities\|UC14]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:793-828:RequestedProjectStart; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1000-1013:GraphSettings; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1016-1046:ResourceSettings; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1049-1070:WorkStreamSettings; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1073-1104:HolidaySettings; src/Zametek.ViewModel.ProjectPlan/Core/ProjectScenarioDisplaySettingsViewModel.cs:108-132:NonWorkingDayMode; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:1451-1475:EndEdit; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:870-886:Today (trackStaleOutputs false); src/Zametek.ViewModel.ProjectPlan/Core/ProjectScenarioDisplaySettingsViewModel.cs:80,103,174..535 (trackStaleOutputs false); src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:769-773:MarkChartVisibilityChanged; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1191-1204:SetMetric; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1233-1270:SimulationSettings/SimulationSummary |

- Doc note: ENT-03 Invariants say "most" setters request compile; confirmed list above.

## BR-050 Stored Metrics Trusted On Load

| Field | Value |
|---|---|
| Category | derivation |
| Rule | After the load compile, metrics stored in the file replace the compiled metrics (trusted, not recomputed). Exceptions: a file metrics block without headcount (Peak null) keeps the compiled headcount; an empty stored resourceMetrics list keeps the compiled one. Simulation summary from the file is kept as is. Import does not restore metrics (compiled values used). |
| Formula / condition | Metrics = file.Metrics (Headcount = compiled if file.Headcount.Peak == null); ResourceMetrics = file.ResourceMetrics if Count != 0 |
| Enforced in | load |
| On violation | - |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[ENT-12 Metrics\|ENT-12]], [[UC26 Switch Active Scenario\|UC26]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1802-1826:ProcessProjectScenario; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1674-1677:ProcessProjectScenarioImport (commented out) |

## BR-053 Slack Severity Band

| Field | Value |
|---|---|
| Category | derivation |
| Rule |  Also:  |
| Formula / condition | band = first(severities orderBy SlackLimit where TS <= SlackLimit) |
| Enforced in | output build; compile (risk metrics), graph / Gantt rendering |
| On violation | fallback colour A=255,R=G=B=0; - |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[ENT-10 Activity Severity\|ENT-10]], [[UC14 Configure Activity Severities\|UC14]], [[UC19 Inspect Arrow and Vertex Graphs\|UC19]]; [[ENT-10 Activity Severity\|ENT-10]], [[ENT-04 Activity\|ENT-04]], [[UC14 Configure Activity Severities\|UC14]], [[UC16 Review Gantt Chart\|UC16]], [[UC19 Inspect Arrow and Vertex Graphs\|UC19]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/GraphManagement/GraphSerializer/SlackColorFormatLookup.cs:16-48; GraphPresentationBuilder.cs:88-93; src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:14,35; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2686-2699:m_BuildRiskMetricsSub; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1000-1013:GraphSettings; src/Zametek.ViewModel.ProjectPlan/GraphManagement/GraphSerializer/SlackColorFormatLookup.cs:19,26-48:FindSlackColor; src/Zametek.ViewModel.ProjectPlan/MetricManagement/ActivitySeverityLookup.cs:18,25-40:FindSlackCriticalityWeight; :47-62:FindSlackFibonacciWeight |

## BR-054 Resources Disabled Means Unlimited Resources

| Field | Value |
|---|---|
| Category | derivation |
| Rule |  Also:  |
| Formula / condition | resources = AreDisabled ? [] : Resources.OrderBy(Id) |
| Enforced in | compile; UI; compile (desktop, engine) |
| On violation | transitive reduction: Message_TransitiveReductionCompilationErrors + error list, or Message_TransitiveReductionPlanChanged; - |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[UC12 Assign Resources and Work Streams\|UC12]], [[UC15 Compile Schedule\|UC15]]; [[ENT-06 Resource\|ENT-06]], [[UC10 Maintain Resources\|UC10]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:444-455:MapResourcesAndWorkStreams; src/Zametek.ViewModel.ProjectPlan/Core/CompilationScheduler.cs:180-200:ReduceTransitively; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2403-2449:RunTransitiveReduction; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:62-89:commands; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:500-502; G Zametek.Maths.Graphs.Compilers/Compilers/VertexGraphCompiler.cs:242-245:Compile |

## BR-058 Dependency Ids Distinct And Sorted

| Field | Value |
|---|---|
| Category | derivation |
| Rule | Parsed dependency ids are de-duplicated and sorted ascending; the grid shows them sorted and joined with commas; dependency lists are sorted again before save. |
| Formula / condition | ids.Distinct().Order(); display = join(",", sort(deps)) |
| Enforced in | UI; save |
| On violation | silent normalisation |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]], [[UC02 Save Project File\|UC02]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/DependenciesStringValidationRule.cs:42:Parse; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:617:DependenciesString; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:643:PlanningDependenciesString; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioHelper.cs:696-704:SortDependencies |

## BR-062 Removed Activity Leaves Dependencies

| Field | Value |
|---|---|
| Category | derivation |
| Rule | When an activity is removed, its id is taken out of the dependencies and planning dependencies of every other activity. |
| Formula / condition | for each a: a.Dependencies.Remove(id); a.PlanningDependencies.Remove(id) |
| Enforced in | UI (remove activity) |
| On violation | - |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC07 Maintain Activities\|UC07]], [[UC09 Define Dependencies and Constraints\|UC09]] |
| Source | G Compilers/VertexGraphCompiler.cs:133-158:RemoveActivity; src/Zametek.ViewModel.ProjectPlan/Core/PlanGraph.cs:188-211:RemoveActivities |

## BR-065 Minimum Free Slack Not Negative

| Field | Value |
|---|---|
| Category | derivation |
| Rule | A negative minimum free slack entered in the grid is set to 0. |
| Formula / condition | MFS < 0 ⇒ MFS = 0 |
| Enforced in | UI |
| On violation | silent clamp to 0. File / Excel import: no clamp; compile gives P0080 (see R11). |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:1097-1105:MinimumFreeSlack |

- Doc note: docs/zpp.schema.json:230-237 says minimum 0; code clamps in UI, rejects at compile.

## BR-069 Maximum Latest Finish Date Display Mode

| Field | Value |
|---|---|
| Category | derivation |
| Rule | The maximum latest finish date is stored as the first day after the last work day. In Classic display mode the grid shows one day earlier and adds one day back on entry (only if duration > 0 or the date is after the start); in Default mode it is shown and stored as is. |
| Formula / condition | Classic in: date+1; Classic out: date−1 (when duration > 0 OR CountDays(start,date) > 0); Default: identity |
| Enforced in | UI |
| On violation | - |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:1141-1176:MaximumLatestFinishDateTime; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:439-485; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:609-626 |

## BR-070 Transitive Reduction Removes Implied Dependencies

| Field | Value |
|---|---|
| Category | derivation |
| Rule | Transitive Reduction (menu) removes each user dependency or planning dependency that other links already imply. It runs on a copy compiled without resources (resource links ignored, so no user link is dropped because only a resource implies it). It is refused when the copy has any compilation error or when the plan changed meanwhile; then nothing changes. On success the reduced lists are applied and the plan is compiled. |
| Formula / condition | drop edge a→b if b is ancestor of another predecessor of a; kept Dependencies = Dependencies ∩ remaining edges; kept PlanningDependencies = PlanningDependencies ∩ remaining edges |
| Enforced in | UI (Transitive Reduction command) |
| On violation | error dialog: "The plan has compilation errors, and the transitive reduction cannot be made. Nothing was changed." + "<code>: <message>" per error; or "The dependencies of the plan were changed while the transitive reduction was made. Nothing was changed. Make the transitive reduction again."; engine refusal (unsatisfied deps / cycle): "Cannot perform transitive reduction" |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2403-2457:RunTransitiveReduction; src/Zametek.ViewModel.ProjectPlan/Core/CompilationScheduler.cs:178-203:ReduceTransitively; src/Zametek.ViewModel.ProjectPlan/Core/PlanGraph.cs:347-379:TryApplyReduction; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:647-661:RunTransitiveReductionAsync; G Compilers/VertexGraphCompiler.cs:163-180:TransitiveReduction; G Engines/VertexTransitiveReducer.cs:47-88:ReduceGraph; src/Zametek.Resource.ProjectPlan/Messages.resx:156-161; G Properties/Resources.resx:165-166 |

## BR-078 Own Estimate Follows Most Likely

| Field | Value |
|---|---|
| Category | derivation |
| Rule | An optimistic or pessimistic estimate that the Planner did not give (null) follows the most likely value. A file or workbook that has only Duration gives ML = Duration and no uncertainty. An activity has own estimates when O or P has a value (also when equal to ML). |
| Formula / condition | O = OwnO ?? ML; P = OwnP ?? ML; ML = MostLikelyDuration ?? Duration; HasOwnEstimates = OwnO != null \|\| OwnP != null |
| Enforced in | file load (mapper); Excel import (blank cell = not given); UI; Excel export |
| On violation | - |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC08 Estimate Activities\|UC08]], [[UC01 Open Project File\|UC01]], [[UC03 Import Project Scenario\|UC03]], [[UC04 Export Project Scenario to Excel\|UC04]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/EstimateHelper.cs:48-63:Effective; src/Zametek.ViewModel.ProjectPlan/ProjectPlanMapper.cs:163-164:MostLikelyOrDuration; src/Zametek.Common.ProjectPlan/Activities/ActivityModel.cs:41-45; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/DependentActivity.cs:13,27-29; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:199-218; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileExporter.cs:62-63:EstimatesOf; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:929:HasOwnEstimates; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:287,861; test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/XlsxScenarioEstimatesTests.cs:45 |

## BR-079 Most Likely Pulls Crossed Estimates

| Field | Value |
|---|---|
| Category | derivation |
| Rule | When the most likely value moves past an own optimistic or pessimistic value, that value moves to the new most likely value. Own values that are not crossed stay; null values stay null. ML = 0 sets own O and P to 0. |
| Formula / condition | OwnO' = OwnO == null ? null : clamp(OwnO, 0, ML); OwnP' = OwnP == null ? null : max(OwnP, ML); ML == 0 -> OwnO', OwnP' = 0 (if set) |
| Enforced in | UI (any estimate edit); file load / import |
| On violation | silent, no error |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC08 Estimate Activities\|UC08]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/EstimateHelper.cs:69-84:PullToMostLikely; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:306-308:ApplyEstimates; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:357-360:NormaliseEstimates; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:161,394,410,437 |

## BR-081 Duration Edit Sets Most Likely

| Field | Value |
|---|---|
| Category | derivation |
| Rule | Setting an activity duration directly sets its most likely value; the stored duration is then the PERT result of the estimates, equal to the given value only when the activity has no own estimates. |
| Formula / condition | set Duration(v) => MostLikelyDuration := v |
| Enforced in | UI / any caller of Duration setter (bulk edit, paste) |
| On violation | - |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC07 Maintain Activities\|UC07]], [[UC08 Estimate Activities\|UC08]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:846-850:Duration; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:332 |

## BR-085 Milestone Is Zero Duration

| Field | Value |
|---|---|
| Category | derivation |
| Rule | An activity with duration 0 is a milestone (dummy). ML = 0 forces O = P = 0, so a milestone has no uncertainty. On the Gantt chart a milestone gets no bar; it is drawn as a milestone arrow at its earliest start when Show Milestones is on (and not hidden). Add Milestone creates a new activity (default duration 0) placed after the selected activities, depending on them; downstream activities that depended on a selected one get the milestone added as dependency (compiled and planning lists separately). Add Milestone needs a selection and no compilation errors. |
| Formula / condition | IsDummy = Duration == 0; ML == 0 => (O,ML,P) = (0,0,0) |
| Enforced in | UI (grid, Gantt chart, Add Milestone command); engine |
| On violation | Add Milestone command disabled with no selection or with compilation errors |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC07 Maintain Activities\|UC07]], [[UC08 Estimate Activities\|UC08]], [[UC16 Review Gantt Chart\|UC16]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/EstimateHelper.cs:55-58:Effective; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:735:IsDummy; src/Zametek.ViewModel.ProjectPlan/GraphManagement/GraphSerializer/ModelExtensions.cs:7-11; src/Zametek.ViewModel.ProjectPlan/GanttChartManagement/GanttChartManagerViewModel.cs:1143-1145:bar only when Duration > 0; src/Zametek.ViewModel.ProjectPlan/GanttChartManagement/GanttChartManagerViewModel.cs:965-1005:milestone arrows; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1939-1966:AddManagedActivity; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2052-2119:AddMilestone; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivitiesManagerViewModel.cs:74-80:AddMilestoneCommand; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:437,636 |

## BR-087 Excel Computed Columns Ignored On Import

| Field | Value |
|---|---|
| Category | derivation |
| Rule | Excel export writes ExpectedDuration and StandardDeviation columns from the effective estimates; import ignores them and reads only Duration, MostLikely, Optimistic, Pessimistic (blank = not given). Duration is recomputed from estimates after import. |
| Formula / condition | - |
| Enforced in | import; export |
| On violation | - (values in computed columns silently ignored) |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC03 Import Project Scenario\|UC03]], [[UC04 Export Project Scenario to Excel\|UC04]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileExporter.cs:38-63; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:65-68,199-218; test/Zametek.ViewModel.ProjectPlan.Tests/Xlsx/XlsxScenarioEstimatesTests.cs:59,99,114 |

## BR-089 Pre-1.3 Times Read In Local Zone

| Field | Value |
|---|---|
| Category | derivation |
| Rule | Files before v0.3.0 hold times without UTC offset; they are read in the clock's local time zone during upgrade. Texts that look like dates stay texts (no date re-parsing by the JSON reader); JSON null keeps the member default. |
| Formula / condition | version < v0.3.0 -> Upgrade(localNow, localTimeZone, ...) |
| Enforced in | file load |
| On violation | - |
| Applies to | [[ENT-01 Project\|ENT-01]], [[UC01 Open Project File\|UC01]], [[SI03.01.ProjectFileZpp\|SI03.01]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileOpen.cs:50-85; src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileOpen.cs:171-187:ParseKeepingTexts |

## BR-090 Empty Id Gets New Guid

| Field | Value |
|---|---|
| Category | derivation |
| Rule | A project id or scenario id that is Guid.Empty (e.g. missing in file) is replaced by a new GUID at runtime. |
| Formula / condition | id == Guid.Empty ? Guid.NewGuid() : id |
| Enforced in | file load / settings service |
| On violation | silent replace |
| Applies to | [[ENT-01 Project\|ENT-01]], [[ENT-02 Scenario Node\|ENT-02]], [[UC01 Open Project File\|UC01]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:171:ProjectId; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:197:ScenarioId |

## BR-092 Scenario To Load

| Field | Value |
|---|---|
| Category | derivation |
| Rule | The scenario loaded on open is the Files item of `Current`; else the Files item of the last node. When Files has several items for one node the last one counts. If neither has data, the engine refuses (`hasNoData`); the desktop loads nothing for it. |
| Formula / condition | idx = lastIndex(Files, Current) ?? lastIndex(Files, Nodes[^1].Id) ?? null |
| Enforced in | file load (desktop), CLI/API pre-load check |
| On violation | engine: hasNoData "has no data for the scenario '{0}', which the plan loads"; desktop: silent (no scenario processed) |
| Applies to | [[ENT-01 Project\|ENT-01]], [[ENT-02 Scenario Node\|ENT-02]], [[UC01 Open Project File\|UC01]], [[UC26 Switch Active Scenario\|UC26]], [[SI03.01.ProjectFileZpp\|SI03.01]] |
| Source | src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:44-62:IndexOfScenarioToLoad; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:77-85:FindProjectProblems; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:380-393:LastIndexOfFile; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2423-2447:ProcessProject; src/Zametek.Resource.ProjectPlan/Messages.resx:246 |

## BR-106 Tracked Metrics Source

| Field | Value |
|---|---|
| Category | derivation |
| Rule | Tracked-scenario metrics are built from all tracked, non-folder nodes that hold a scenario, with path "A > B > C" (cycle-safe walk). Only the current scenario gets fresh metrics on the desktop; other tracked scenarios use their stored metrics. The engine (`--compile-tracked`) checks and compiles each tracked scenario on its own; a refused or timed-out one has no metrics but the job goes on. |
| Formula / condition | tracked = {n \| n.IsTracked && !n.IsFolder && n.Scenario != null}; metrics[current] = core.Metrics |
| Enforced in | UI compare; CLI/API |
| On violation | engine: per-scenario errors (plan check codes, P0080, compile timeout code) |
| Applies to | [[ENT-02 Scenario Node\|ENT-02]], [[UC27 Compare Tracked Scenarios\|UC27]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1891-1929:BuildTrackedMetrics; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1931-1950:GetNodePath; src/Zametek.Engine.ProjectPlan/JobRunner.cs:700-773 |

## BR-113 Default Severity Bands

| Field | Value |
|---|---|
| Category | derivation |
| Rule | A new scenario, or a scenario whose loaded or imported severity list is empty, gets four default bands: slack ≤1 (black, weight 4, φ³), ≤9 (red, 3, φ²), ≤25 (gold, 2, φ¹), Max (green, 1, φ⁰). φ = golden ratio. |
| Formula / condition | φ = (1+√5)/2; FibonacciWeight = φ^k, k = 3,2,1,0 |
| Enforced in | new scenario; file load; import |
| On violation | empty list silently replaced by defaults |
| Applies to | [[ENT-10 Activity Severity\|ENT-10]], [[UC14 Configure Activity Severities\|UC14]], [[UC01 Open Project File\|UC01]], [[UC03 Import Project Scenario\|UC03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:18,298-324; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioHelper.cs:668-691:CompleteGraphSettings |

- Doc note: ProjectScenarioHelper.cs:666 refers to docs/PROJECT-FILE.md for omitted lists; that doc does not mention ActivitySeverities.

## BR-124 API Metric Non-Finite Values Null

| Field | Value |
|---|---|
| Category | derivation |
| Rule | In the API / command-line metrics response, a metric that is NaN or infinite is written as null. |
| Formula / condition | IsFinite(v) ? v : null |
| Enforced in | API; CLI |
| On violation | value replaced by null |
| Applies to | [[ENT-12 Metrics\|ENT-12]], [[UC28 Compile Project from Command Line\|UC28]], [[UC33 Submit Compile Job via API\|UC33]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Responses/MetricsResponse.cs:145 |

## BR-129 Simulation Seed Choice

| Field | Value |
|---|---|
| Category | derivation |
| Rule | When "new seed each run" is on, a desktop run draws a cryptographically random 64-bit seed; otherwise the saved seed is used. CLI / job runs always use the saved seed. The used seed is written back to the settings and kept in the summary, so the same seed, plan and settings repeat the result. |
| Formula / condition | seed = UseRandomSeed && !useSavedSeed ? RandomNumberGenerator : Seed |
| Enforced in | UI (run); CLI |
| On violation | - |
| Applies to | [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC30 Simulate from Command Line\|UC30]] |
| Source | src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:292-297:NewSeed; :998-1001; :1041-1042; src/Zametek.ViewModel.ProjectPlan/Simulation/SimulationAnalyzer.cs:91 |

## BR-137 New Resource Defaults

| Field | Value |
|---|---|
| Category | derivation |
| Rule | A new resource gets the next id, unit cost and billing = scenario defaults, fixed cost and billing 0, not explicit target, not inactive, a random colour and no trackers. A new scenario has default unit cost and billing 1.0. |
| Formula / condition | UnitCost = DefaultUnitCost; UnitBilling = DefaultUnitBilling; FixedCost = FixedBilling = 0 |
| Enforced in | UI (Add resource); new scenario |
| On violation | - |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[UC10 Maintain Resources\|UC10]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:178-215:AddManagedResourceAsync; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:330-336 |

## BR-146 Unmatched Schedule Uses Default Rates

| Field | Value |
|---|---|
| Category | derivation |
| Rule | A resource series without a matching resource (e.g. infinite-resource lanes) uses the scenario default unit cost and billing, fixed 0, Direct/None types and is titled "Resource n"; a resource with empty name is titled "Resource {id}". |
| Formula / condition | unitCost = DefaultUnitCost if no resource match |
| Enforced in | resource chart / metrics |
| On violation | - |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[UC17 Review Resource Chart\|UC17]], [[UC20 Review Project and Resource Metrics\|UC20]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:44-110:CalculateResourceSeriesSet |

## BR-151 MS Project Resources Are Explicit Targets

| Field | Value |
|---|---|
| Category | derivation |
| Rule | Resources imported from MS Project are explicit targets and active. |
| Formula / condition | IsExplicitTarget = true; IsInactive = false |
| Enforced in | import |
| On violation | - |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[UC03 Import Project Scenario\|UC03]], [[SI03.02.MicrosoftProjectImport\|SI03.02]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Files/MicrosoftProjectFileImporter.cs:174-182 |

## BR-154 Zero Progress Removes Tracker

| Field | Value |
|---|---|
| Category | derivation |
| Rule | A progress value that is empty or 0 removes the activity tracker for that day; only values above 0 are stored. Excel import and the 0.3->0.4 upgrade also drop zeros. |
| Formula / condition | store iff value != null && value > 0 |
| Enforced in | UI; import; file load (upgrade) |
| On violation | silent removal / skip |
| Applies to | [[ENT-05 Activity Tracker\|ENT-05]], [[UC23 Record Activity Progress\|UC23]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]].ExcelScenarioWorkbook |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:76-96:SetDayPercentageCompleted; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:499-501; src/Zametek.Data.ProjectPlan/v0_4_0/Converter.cs:173 |

## BR-155 Empty Effort Cell Removes Booking

| Field | Value |
|---|---|
| Category | derivation |
| Rule | Clearing a timesheet cell removes the booking; an explicit 0 is kept as a booking. A resource day with no bookings is pruned and not saved. Excel import keeps only values above 0. |
| Formula / condition | null -> unbook; 0..200 -> book; day saved iff bookings.Count > 0 |
| Enforced in | UI; save; import |
| On violation | silent removal / prune |
| Applies to | [[ENT-07 Resource Tracker\|ENT-07]], [[UC24 Record Resource Effort\|UC24]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]].ExcelScenarioWorkbook |
| Source | src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceActivitySelectorViewModel.cs:324-357:SetPercentageWorked; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs:183-215:CloneTrackers; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs:217-234:RefreshIndex; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:546 |

## BR-160 Last Tracker Is Highest Day

| Field | Value |
|---|---|
| Category | derivation |
| Rule | The last tracker of an activity is the one with the highest day; its value is the activity's "% completed". For a resource the last tracker is the highest day with bookings, and per activity the highest day that books it. These drive the jump buttons and the forward/back/in-place symbol. |
| Formula / condition | last = max(Time); symbol: none if null, forwards if last > index, backwards if last < index, else in place |
| Enforced in | UI |
| On violation | - |
| Applies to | [[ENT-05 Activity Tracker\|ENT-05]], [[ENT-07 Resource Tracker\|ENT-07]], [[UC23 Record Activity Progress\|UC23]], [[UC24 Record Resource Effort\|UC24]], [[UC07 Maintain Activities\|UC07]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:98-111:SetLastTracker; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:148-174:LastTrackerValue/SearchSymbol; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs:96-109,155-172:GetLastTrackerIndex |

## BR-161 Tracking Series Scope

| Field | Value |
|---|---|
| Category | derivation |
| Rule | The earned value series cover only activities that are not "has no effort", ordered by earliest finish then earliest start. Total working time = sum of (resources allocated x duration). Effort series are built only when resources exist and are not disabled. With no activities the series stay empty; with compilation errors the chart is empty. |
| Formula / condition | totalWorkingTime = sum(AllocatedToResources.Count * Duration) over activities where !HasNoEffort; HasResources = Resources.Count > 0 && !AreDisabled |
| Enforced in | compile (series cascade); UI (chart) |
| On violation | empty series / empty chart |
| Applies to | [[UC18 Review Earned Value Chart\|UC18]], [[UC15 Compile Schedule\|UC15]], [[ENT-04 Activity\|ENT-04]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:257-263:CalculateTrackingSeriesSet; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:319-322; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:633; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:182-186:m_HasResources; src/Zametek.ViewModel.ProjectPlan/EarnedValueChartManagement/EarnedValueChartManagerViewModel.cs:888-917:BuildEarnedValueChartPlotModel |

## BR-167 Resource Series Grouping And Scale

| Field | Value |
|---|---|
| Category | derivation |
| Rule | No selected resources (or no resources): whole-project series. Combine on: selected resources are summed as step series into one set. Combine off: one series set per resource. Percentages use the own plan total ("scale to own plan") or the whole project total. Projections and milestones are drawn only when one series set is shown. |
| Formula / condition | combined(t) = sum_r last value_r(<= t); pct = 100*value/(ScaleToOwnPlan ? sum own totals : project total); show projections iff groups <= 1 |
| Enforced in | UI (chart) |
| On violation | projections and milestones suppressed with several groups |
| Applies to | [[UC18 Review Earned Value Chart\|UC18]] |
| Source | src/Zametek.ViewModel.ProjectPlan/EarnedValueChartManagement/EarnedValueChartManagerViewModel.cs:251-265:RescalePoints; src/Zametek.ViewModel.ProjectPlan/EarnedValueChartManagement/EarnedValueChartManagerViewModel.cs:267-344:GatherEarnedValueSeriesGroups; src/Zametek.ViewModel.ProjectPlan/EarnedValueChartManagement/EarnedValueChartManagerViewModel.cs:363-368; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:952-1004:CombineStepSeries; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:1047-1149:CombineResourceTrackingSeries |
