# Limits

Business rules of category **limit**. Overview: [[RULES]].

## BR-010 Server Limits Defaults And Bounds

| Field | Value |
|---|---|
| Category | limit |
| Rule | Limits: MaxJobs (default CPU count, >=1), MaxQueue (default 2 x MaxJobs, >=0), MaxConnections (default max(100, 2 x MaxJobs + MaxQueue + 10), >=1, and when set must be > MaxJobs + MaxQueue), MaxUploadMegabytes (50, >=1), MaxChartWidth/Height (5000, >=1), MaxSimulationIterations (100000, 1..1000000), JobTimeoutSeconds (120, 1..4294967), MaxCompileTimeoutMilliseconds (60000, >=1). Precedence: default < zpp-serve.json < ZPP_<Name> env < option. Unknown keys in zpp-serve.json are refused; unknown ZPP_ env vars are ignored. |
| Formula / condition | MaxConnections_default = clamp(2j + q + 10, 100, int.Max); set MaxConnections > j + q; JobTimeout <= (uint.Max-1)/1000 |
| Enforced in | CLI (serve start-up) |
| On violation | exit 2, Message_ServeLimitTooLow ("{0} ({1}) must be at least {2}."), Message_ServeLimitTooHigh, Message_ServeConnectionsNotAboveJobs, Message_ServeSettingNotKnown, Message_ServeSettingsNotValid |
| Applies to | [[UC32 Start and Configure Job Server\|UC32]], [[UC34 Discover API and Server Limits\|UC34]], [[SI02.07.ServeCommand\|SI02.07]], [[SI01.04.GetInfo\|SI01.04]], [[SI01.08.ServerTransportAndSecurity\|SI01.08]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/ServeLimits.cs:10-55:ServeLimits; src/Zametek.ProjectPlan.CommandLine/Server/ServeLimits.cs:36-37:DefaultMaxConnections; src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:410-500:ResolveLimits; Zametek.Maths.Graphs 4.2.0 Zametek.Maths.Graphs.Primitives/Entities/GraphLimits.cs:63:MaximumSimulationIterations |

## BR-011 Job Concurrency And Busy Rejection

| Field | Value |
|---|---|
| Category | limit |
| Rule | compile and scenarios requests share a concurrency limiter: MaxJobs run at once, MaxQueue wait (oldest first); more are refused. /v1/info, /v1/jobs, description, schema and health are not limited by it. Connections above MaxConnections are closed with no answer. |
| Formula / condition | running <= MaxJobs; waiting <= MaxQueue; else 503 |
| Enforced in | API (rate limiter, Kestrel MaxConcurrentConnections) |
| On violation | 503 problem+json kind busy, Retry-After: 5, Message_ServeBusy ("The server is running all the jobs it can ... Try again shortly.") |
| Applies to | [[UC31 Run Job on Remote Server\|UC31]], [[UC33 Submit Compile Job via API\|UC33]], [[SI01.01.CompileProject\|SI01.01]], [[SI01.02.ListScenarios\|SI01.02]], [[SI01.08.ServerTransportAndSecurity\|SI01.08]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:255-274:Build; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:72:RetryAfterSeconds; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:316-335:Build; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:466:ConfigureKestrel |

## BR-012 Job Timeout

| Field | Value |
|---|---|
| Category | limit |
| Rule | A compile or scenarios job gets JobTimeoutSeconds from the moment the endpoint starts, before the body is read, so the limit bounds upload and job together. A job past it stops before its next step. Shutdown lets running jobs finish within the same limit. |
| Formula / condition | CancelAfter(JobTimeoutSeconds) started before ReadFormAsync |
| Enforced in | API |
| On violation | 503 problem+json kind job-timeout, Retry-After: 5, Message_ServeJobTimedOut ("The job ran for longer than the server's limit of {0} seconds, and was stopped."); upload timeout adds Connection: close (Message_ServeUploadTimedOut); warning log. Client: not retried, exit 5. |
| Applies to | [[UC31 Run Job on Remote Server\|UC31]], [[UC33 Submit Compile Job via API\|UC33]], [[SI01.01.CompileProject\|SI01.01]], [[SI01.02.ListScenarios\|SI01.02]], [[SI01.08.ServerTransportAndSecurity\|SI01.08]], [[SI02.06.ClientMode\|SI02.06]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:459-465:CompileAnswerAsync; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:608:ListScenariosAnswerAsync; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:729-744:ReadFormAsync; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:924-936:TimedOut; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:246:Build; src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:468-471:PostAsync |

## BR-013 Upload And Options Size Limits

| Field | Value |
|---|---|
| Category | limit |
| Rule | The whole request body may not exceed MaxUploadMegabytes x 1 MiB. The options part may not exceed 64 KB and JSON nesting depth 16. |
| Formula / condition | body <= MaxUploadMegabytes * 1048576; options bytes <= 65536; depth <= 16 |
| Enforced in | API (Kestrel MaxRequestBodySize, FormOptions, endpoint) |
| On violation | 413 problem+json, Message_ServeRequestTooLarge ("The request is larger than the {0} MB the server accepts."), Message_ServeOptionsTooLarge + errors[].code tooLarge; depth over 16 -> 400 malformed-request (Message_ServeErrorMustBeJson) |
| Applies to | [[UC33 Submit Compile Job via API\|UC33]], [[UC34 Discover API and Server Limits\|UC34]], [[SI01.01.CompileProject\|SI01.01]], [[SI01.02.ListScenarios\|SI01.02]], [[SI01.08.ServerTransportAndSecurity\|SI01.08]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:203,239-243:Build; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:462:ConfigureKestrel; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:745-748:ReadFormAsync; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:804-849:ReadOptionsJsonAsync; src/Zametek.ProjectPlan.CommandLine/Options/CompileOptionsHelper.cs:17,23,75:Read |

## BR-018 Import Problems Capped In API

| Field | Value |
|---|---|
| Category | limit |
| Rule | A project-not-readable problem lists at most 100 import or plan problems; the detail says how many there were in total. |
| Formula / condition | errors = issues.Take(100) |
| Enforced in | API |
| On violation | 422 project-not-readable with first 100 errors |
| Applies to | [[UC33 Submit Compile Job via API\|UC33]], [[SI01.01.CompileProject\|SI01.01]], [[SI01.02.ListScenarios\|SI01.02]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:38:c_MaximumImportProblems; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:959-980:FailedAsync |

## BR-025 Calendar Must Have Working Days

| Field | Value |
|---|---|
| Category | limit |
| Rule |  Also:  |
| Formula / condition | FirstWorkingDayOnOrAfter(requested) != null AND (maxEFT == 0 OR TryAddDays(effectiveStart, maxEFT)); MaximumNonWorkingRun = 366 |
| Enforced in | compile (desktop, zpp, serve - CoreViewModel shared); compile (UI and engine paths using CoreViewModel) |
| On violation | P0080 "The calendar has no working day in the {366} days from {start:d}." or P0080 "The calendar has more than {366} days in a row that are not working days, before the schedule finishes."; P0080 Message_CalendarHasNoWorkingDay "The calendar has no working day in the {0} days from {1:d}." / Message_CalendarHasLongRunOfDaysOff "The calendar has more than {0} days in a row that are not working days, before the schedule finishes." |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[ENT-09 Holiday\|ENT-09]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC15 Compile Schedule\|UC15]], [[UC28 Compile Project from Command Line\|UC28]], [[SI01.01.CompileProject\|SI01.01]], [[SI02.01.CompileCommand\|SI02.01]]; [[ENT-03 Scenario\|ENT-03]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC15 Compile Schedule\|UC15]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:45:MaximumNonWorkingRun; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:186-203:AddNonWorkingDays; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:824-833:TryAddDays; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:475-524:WithCalendarCheck; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2328:compile; src/Zametek.Resource.ProjectPlan/Messages.resx:426-430:Message_CalendarHasNoWorkingDay/Message_CalendarHasLongRunOfDaysOff; src/Zametek.Resource.ProjectPlan/Messages.resx:426-431 |

- Doc note: docs/PROJECT-FILE.md:190-194 matches.

## BR-026 Maximum Holiday Count

| Field | Value |
|---|---|
| Category | limit |
| Rule | A scenario can have at most 1,000 holidays. |
| Formula / condition | holidays.Count <= 1000 |
| Enforced in | file load (desktop open + recovery copy); zpp/serve load and import |
| On violation | desktop: open refused "The file cannot be opened. The scenario "{name}" has {n} holidays, and the calendar takes {1000} at most."; zpp/serve: P0080 limits message (no load); desktop xlsx/MSP import: no count check found |
| Applies to | [[ENT-09 Holiday\|ENT-09]], [[UC01 Open Project File\|UC01]], [[UC05 Recover Unsaved Work\|UC05]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[UC28 Compile Project from Command Line\|UC28]], [[SI01.01.CompileProject\|SI01.01]], [[SI02.01.CompileCommand\|SI02.01]], [[SI02.02.ImportCommand\|SI02.02]] |
| Source | src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:26:MaximumHolidayCount; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:180-188:FindProblem; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:716,740-746:ThrowIfHolidaysNotAllowed; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:493-513:FindLimitViolations; src/Zametek.Engine.ProjectPlan/JobRunner.cs:256-258,287,725-729; src/Zametek.Resource.ProjectPlan/Messages.resx:969-970:Message_ProjectTooManyHolidays |

## BR-032 Holiday Dialog Input Bounds

| Field | Value |
|---|---|
| Category | limit |
| Rule | In the holiday dialog: end "after N occurrences" N = 1-99; repeat interval = 1-99; day of month = 1-31; frequencies offered: none, daily, weekly, monthly, yearly. End is never / on date (UNTIL) / after count - only one of them. |
| Formula / condition | 1 <= COUNT <= 99; 1 <= INTERVAL <= 99; 1 <= BYMONTHDAY <= 31; COUNT xor UNTIL |
| Enforced in | UI (spinner limits) |
| On violation | spinner clamps value (no message) |
| Applies to | [[ENT-09 Holiday\|ENT-09]], [[UC13 Maintain Holidays and Working Days\|UC13]] |
| Source | src/Zametek.View.ProjectPlan/HolidaySettingsManagement/HolidayEditView.axaml:108-113 (count), :191-200 (interval), :281-282,:360-361 (interval), :300-301,:392-393 (month day), :147-175 (frequency buttons); src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayEditViewModel.cs:487-503 (until xor count) |

## BR-034 Dates Within Time Limit Of Start

| Field | Value |
|---|---|
| Category | limit |
| Rule |  Also:  |
| Formula / condition | \|date.Date - ProjectStart.Date\| <= 100000 days; date.Date < ProjectStart.Date -> warning |
| Enforced in | zpp/serve load; xlsx import; CLI/API pre-load check; Excel import (Activities sheet) |
| On violation | outOfRange "must be within 100,000 days of ProjectStart"; before start: warning outOfRange "is {d}, before ProjectStart ({s}), and so the schedule uses day 0 for activity {id}" (job goes on); outOfRange "must be within {0:N0} days of ProjectStart"; import: outOfRange at the cell, import stops |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[ENT-04 Activity\|ENT-04]], [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC07 Maintain Activities\|UC07]], [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC28 Compile Project from Command Line\|UC28]], [[SI01.01.CompileProject\|SI01.01]], [[SI02.01.CompileCommand\|SI02.01]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]]; [[ENT-01 Project\|ENT-01]], [[UC03 Import Project Scenario\|UC03]], [[SI03.01.ProjectFileZpp\|SI03.01]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/PlanDateCheck.cs:35-36:IsFarFromStart; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:208-224,456-470:AddIfFar; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:472-491:AddIfBeforeStart; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:253-263:ReportIfFarFromStart; Zametek.Maths.Graphs 4.2.0 Zametek.Maths.Graphs.Primitives/Entities/GraphLimits.cs:31:MaximumTimeValue; src/Zametek.Resource.ProjectPlan/Messages.resx:237,240; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:255-263:ReportIfFarFromStart; MG Zametek.Maths.Graphs.Primitives/Entities/GraphLimits.cs:31:MaximumTimeValue; src/Zametek.Resource.ProjectPlan/Messages.resx:240 |

## BR-044 Compile Timeout

| Field | Value |
|---|---|
| Category | limit |
| Rule | A compile is cancelled when it runs longer than the compile timeout. Desktop default 5000 ms (app setting CompilationTimeoutMilliseconds); 0 or less = no limit. CLI --compile-timeout default 5000 ms (0 = no limit), exit code 4 on timeout. serve: default min(5000, MaxCompileTimeoutMilliseconds), request value must be 1 ms..MaxCompileTimeoutMilliseconds (default 60000). The budget covers only the compile itself, not lock wait or snapshot copy. Also applies to transitive reduction and to the arrow/vertex graph build. |
| Formula / condition | timeoutMs <= 0 -> no watchdog; else cancel after timeoutMs |
| Enforced in | compile (UI, CLI, API) |
| On violation | GraphCompilationTimeoutException, Message_CompilationTimedOut "The compilation did not complete within the time limit of {0} ms and was cancelled. Raise the compilation timeout to allow longer."; CLI ExitCode.CompilationTimeout; API ProblemKind.CompilationTimedOut + Message_ServeCompilationTimedOut; serve value out of range -> ProblemCodes.OutOfRange |
| Applies to | [[UC15 Compile Schedule\|UC15]], [[UC28 Compile Project from Command Line\|UC28]], [[SI01.01.CompileProject\|SI01.01]], [[SI02.01.CompileCommand\|SI02.01]] |
| Source | src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs:8,34; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/CompilationTimeoutHelper.cs:31-36,52-60,70-83; src/Zametek.ViewModel.ProjectPlan/Core/CompilationScheduler.cs:146-155:Compile; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2313,2405; src/Zametek.ProjectPlan.CommandLine/Options/Options.cs:109-110; src/Zametek.ProjectPlan.CommandLine/Options/CompileOptionsHelper.cs:113-115,686-694; src/Zametek.ProjectPlan.CommandLine/Server/ServeLimits.cs:55; src/Zametek.ProjectPlan.CommandLine/Console/JobConsoleHelper.cs:127-129; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:1014-1017; src/Zametek.Resource.ProjectPlan/Messages.resx:471-473 |

- Doc note: timeout value not user-editable in desktop UI found; it is in app settings file only (VersionMapper.cs:794 ignores it for v0.6.0 settings files -> default). User (Q-04): the desktop compile timeout is an internal setting, not a user-facing option.

## BR-066 Constraint Values Within Limits

| Field | Value |
|---|---|
| Category | limit |
| Rule | MinimumEarliestStartTime, MaximumLatestFinishTime and MinimumFreeSlack (and Duration) must lie in 0..100000 days. |
| Formula / condition | 0 ≤ value ≤ GraphLimits.MaximumTimeValue (100000) when set |
| Enforced in | compile |
| On violation | P0080 "Values or counts outside the supported limits:" + "Activity <id> -> <name> is <v>, which is outside the supported range of 0 to 100000" |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]], [[UC15 Compile Schedule\|UC15]] |
| Source | G Extensions/LimitChecker.cs:37-43,65-89:FindLimitViolations; GP Entities/GraphLimits.cs:31,37; G Builders/VertexGraphBuilder.cs:1528-1538 |

## BR-083 Shortest Drag Duration

| Field | Value |
|---|---|
| Category | limit |
| Rule | A Gantt drag cannot make a bar shorter than the shortest duration its estimates allow: estimates stop moving down where O reaches 0 or ML reaches 1. Never less than 1 day; a milestone (ML 0) can only be dragged up to 1 day or more. The bar end is held at that minimum while dragging and the tooltip shows "Duration: n (+/-diff)". |
| Formula / condition | Shortest = Expected(O,ML,P) - min(O, ML - 1); bar end >= start + Shortest; final = max(Shortest, asked) |
| Enforced in | UI (Gantt chart drag) |
| On violation | silent: bar stops at minimum, duration set to the minimum |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC16 Review Gantt Chart\|UC16]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/EstimateHelper.cs:114-128:ShortestDurationOfADrag; src/Zametek.ViewModel.ProjectPlan/GanttChartManagement/GanttChartManagerViewModel.cs:1213-1232:AnnotatedBar.MinimumDuration/MinimumValue; src/Zametek.View.ProjectPlan/GanttChartManagement/GanttChartManagerView.axaml.cs:127,135-154,195-201; src/Zametek.View.ProjectPlan/GanttChartManagement/GanttChartManagerView.axaml.cs:248:MinimumEnd; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:211,232,480 |

## BR-086 Duration Within Graph Limits

| Field | Value |
|---|---|
| Category | limit |
| Rule | The compiler accepts a scheduled duration only from 0 to 100,000 days (GraphLimits.MaximumTimeValue). A larger PERT result (e.g. huge ML) is not clamped by the app; the compile fails. For simulation an estimate set outside the limit falls back to a fixed estimate of Duration clamped to 0..100,000 (simulation is not started for a plan the compile refuses). |
| Formula / condition | 0 <= Duration <= 100000; DurationEstimate: P <= 100000 |
| Enforced in | compile (VertexGraphCompiler limit check); simulation input |
| On violation | P0080 "Activity <id> -> Duration is <v>, which is outside the supported range of 0 to 100000"; simulation: silent fallback to fixed estimate |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC15 Compile Schedule\|UC15]], [[UC21 Run Monte Carlo Simulation\|UC21]] |
| Source | G Zametek.Maths.Graphs.Primitives/Entities/GraphLimits.cs:31,37; G Zametek.Maths.Graphs.Compilers/Extensions/LimitChecker.cs:39,68-90:AddRangeViolation; G Zametek.Maths.Graphs.Compilers/Builders/VertexGraphBuilder.cs:1528-1538:P0080; G Zametek.Maths.Graphs.Primitives/Entities/DurationEstimate.cs:38-41; src/Zametek.ViewModel.ProjectPlan/Core/PlanGraph.cs:582-599:EstimatesOf; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/EstimateHelper.cs:26-28 remark; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:62,70 |

## BR-096 Compiler Count Limits

| Field | Value |
|---|---|
| Category | limit |
| Rule |  Also:  |
| Formula / condition | activities <= 2000; activeResources <= 1000; workStreams <= 100; holidays <= 1000 |
| Enforced in | CLI/API pre-load (file, import, each tracked scenario); compile (all hosts); compile (engine LimitChecker, PlanCheck for CLI/server) |
| On violation | P0080 "Values or counts outside the supported limits:" + per line "The number of {0} is {1}, which exceeds the maximum supported count of {2}"; job status CompilationErrors without load; tracked scenario gets P0080 and no metrics; P0080 limit violation; compile stops, no schedule. |
| Applies to | [[ENT-01 Project\|ENT-01]], [[UC01 Open Project File\|UC01]], [[UC03 Import Project Scenario\|UC03]], [[UC27 Compare Tracked Scenarios\|UC27]], [[SI03.01.ProjectFileZpp\|SI03.01]], [[SI03.02.MicrosoftProjectImport\|SI03.02]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]]; [[ENT-06 Resource\|ENT-06]], [[ENT-08 Work Stream\|ENT-08]], [[UC10 Maintain Resources\|UC10]], [[UC11 Maintain Work Streams\|UC11]], [[UC15 Compile Schedule\|UC15]], [[UC28 Compile Project from Command Line\|UC28]], [[UC33 Submit Compile Job via API\|UC33]] |
| Source | src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:333-357,493-525:FindLimitViolations; src/Zametek.Engine.ProjectPlan/JobRunner.cs:189-200:LimitsResult; src/Zametek.Engine.ProjectPlan/JobRunner.cs:256-261,283-291,725-730; MG Zametek.Maths.Graphs.Primitives/Entities/GraphLimits.cs:44,51,56; MG Zametek.Maths.Graphs.Compilers/Builders/VertexGraphBuilder.cs:1528-1538; src/Zametek.Resource.ProjectPlan/Messages.resx:234,255; G Zametek.Maths.Graphs.Primitives/Entities/GraphLimits.cs:51,56; G Zametek.Maths.Graphs.Compilers/Extensions/LimitChecker.cs:29-30; G Zametek.Maths.Graphs.Compilers/Builders/VertexGraphBuilder.cs:1528-1538; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:500-506 |

## BR-098 Workbook Size Limits

| Field | Value |
|---|---|
| Category | limit |
| Rule | An Excel workbook import stops at once when it unpacks to more than 100 MB, has more than 10,000 rows on a sheet or more than 10,000,000 cells read, cannot be opened, or holds a formula without a cached result. At most 10,000 problems are kept (rest counted). |
| Formula / condition | unpacked <= 100 MB; rows/sheet <= 10000; cells <= 10000000 |
| Enforced in | Excel import (UI, CLI, API) |
| On violation | workbookTooLarge / tooManyRows / tooManyCells / unreadableWorkbook / formulaWithoutResult; ScenarioImportException, nothing imported |
| Applies to | [[UC03 Import Project Scenario\|UC03]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxWorkbookReader.cs:39,45,51; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxWorkbookReader.cs:96-122,150-152,175-180,298-303,342; src/Zametek.ViewModel.ProjectPlan/Xlsx/ImportIssueCollector.cs:15:MaximumKept; src/Zametek.Common.ProjectPlan/Projects/ImportIssueCodes.cs:10-77 |

## BR-110 Settings Defaults And Limits

| Field | Value |
|---|---|
| Category | limit |
| Rule | Recent files list: newest first, no duplicates (platform path comparer), length <= MaxRecentProjectFilePaths (default 10, negative -> 0). Compile timeout default 5,000 ms; <= 0 disables the watchdog. KeepRecoveryCopy default true. |
| Formula / condition | recent = distinct([new] + old).Take(max(0, Max)); timeout <= 0 -> no limit |
| Enforced in | settings service; compile |
| On violation | silent trim / no timeout |
| Applies to | [[ENT-13 App Settings\|ENT-13]], [[UC01 Open Project File\|UC01]], [[UC02 Save Project File\|UC02]], [[SI03.08.AppSettingsFiles\|SI03.08]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Files/RecentProjectFileHelper.cs:36-64:Record; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/CompilationTimeoutHelper.cs:31-36:CreateTimeoutSource; src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs:8,26,34,38 |

## BR-125 Simulation Iterations Range

| Field | Value |
|---|---|
| Category | limit |
| Rule | A simulation run needs 1 to 1 000 000 iterations (default 5000). A job request may set a lower cap; settings above that cap refuse the run. Settings outside the range can be saved and loaded; they are checked only when a run starts. |
| Formula / condition | 1 <= Iterations <= 1 000 000; job: Iterations <= request.MaximumSimulationIterations |
| Enforced in | UI (run); CLI / API job |
| On violation | UI error dialog, no run: "The number of iterations must be from 1 to {0}." (src/Zametek.Resource.ProjectPlan/Messages.resx:138); job: SimulationException InvalidSettings same text; above cap: SimulationFailure.IterationsAboveLimit "The simulation of the plan has {0} iterations, and a run can have {1} at most." (src/Zametek.Resource.ProjectPlan/Messages.resx:135) |
| Applies to | [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC30 Simulate from Command Line\|UC30]], [[UC31 Run Job on Remote Server\|UC31]] |
| Source | src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:300-308:FindInvalidSetting; :1018-1024:RunAsync; src/Zametek.Engine.ProjectPlan/JobRunner.cs:786-792,806-812:ValidateSimulation; LIB Zametek.Maths.Graphs.Primitives/Entities/GraphLimits.cs:63; LIB Zametek.Maths.Graphs.Primitives/Entities/SimulationSettings.cs:19,40-45 |

- Doc note: docs/zpp.schema.json:1132-1154 gives no min/max/default.

## BR-131 Simulation Histogram Bins

| Field | Value |
|---|---|
| Category | limit |
| Rule | The histogram has at most 100 bins: bin width = max(1, ceil(range/100)) days, range = max − min + 1. Each bin keeps a cumulative share (S-curve) and weights split over the 8 heaviest paths plus one "other" group. |
| Formula / condition | binWidth = max(1, ceil((max−min+1)/100)); cumulativeShare_b = Σcount_<=b / n |
| Enforced in | run (analysis) |
| On violation | - |
| Applies to | [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC22 Review and Export Simulation Results\|UC22]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Simulation/SimulationAnalyzer.cs:24,35,120-123,158-218 |

## BR-152 Progress Percentage Range

| Field | Value |
|---|---|
| Category | limit |
| Rule | Activity % complete per day is entered between 0 and 100 in the progress grid. File load and Excel import have no upper check. |
| Formula / condition | 0 <= PercentageComplete <= 100 (UI editor only) |
| Enforced in | UI |
| On violation | UI: NumericUpDown clamps to 0..100. Import / .zpp: value taken as is (schema has no min/max). |
| Applies to | [[ENT-05 Activity Tracker\|ENT-05]], [[UC23 Record Activity Progress\|UC23]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]].ExcelScenarioWorkbook, [[SI03.01.ProjectFileZpp\|SI03.01]].ProjectFileZpp |
| Source | src/Zametek.View.ProjectPlan/TrackingManagement/DataGridProgressTrackingColumn.cs:75-76:Minimum/Maximum; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:499-508:ImportWorksheetActivityTrackers; docs/zpp.schema.json:302-304 |

## BR-153 Effort Percentage Range

| Field | Value |
|---|---|
| Category | limit |
| Rule | Resource % worked per activity per day is entered between 0 and 200 in the timesheet. File load and Excel import have no upper check. |
| Formula / condition | 0 <= PercentageWorked <= 200 (UI editor only) |
| Enforced in | UI |
| On violation | UI: NumericUpDown clamps to 0..200. Import / .zpp: value taken as is. |
| Applies to | [[ENT-07 Resource Tracker\|ENT-07]], [[UC24 Record Resource Effort\|UC24]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]].ExcelScenarioWorkbook |
| Source | src/Zametek.View.ProjectPlan/TrackingManagement/DataGridTimesheetDayColumn.cs:79-80:Minimum/Maximum; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:544-566:ImportWorksheetResourceTrackers; docs/zpp.schema.json:579-581 |

## BR-158 Tracking Window Of 15 Days

| Field | Value |
|---|---|
| Category | limit |
| Rule | The progress grid and the timesheet show 15 consecutive days starting at the tracker index. The tracker index (page index - 1) is never below 0; a tracker day = tracker index + column offset. |
| Formula / condition | DayCount = 15; TrackerIndex = max(0, PageIndex - 1); Time = TrackerIndex + dayOffset |
| Enforced in | UI |
| On violation | page index <= 0 sets tracker index 0 |
| Applies to | [[ENT-05 Activity Tracker\|ENT-05]], [[ENT-07 Resource Tracker\|ENT-07]], [[UC23 Record Activity Progress\|UC23]], [[UC24 Record Resource Effort\|UC24]] |
| Source | src/Zametek.ViewModel.ProjectPlan/TrackingManagement/TrackingHelper.cs:17:DayCount; src/Zametek.ViewModel.ProjectPlan/TrackingManagement/TrackingManagerViewModel.cs:180-196:PageIndex; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:63-96; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs:63-94 |
