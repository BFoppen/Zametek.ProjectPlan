# Non-functional properties

What the code and build do today for each quality (ISO 25010 groups). Facts, not targets. Properties that are business rules link the BR instead of repeating it.

| ID | Property | Quality |
|---|---|---|
| NFR-001 | Logging Desktop Rolling File | maintainability |
| NFR-002 | Logging Browser Console | maintainability |
| NFR-003 | Logging CLI To Stderr | maintainability |
| NFR-004 | Logging Server Text Or Json | maintainability |
| NFR-005 | Logging Abstraction In Libraries | maintainability |
| NFR-006 | Server Configuration Layers | maintainability |
| NFR-007 | Analyzers And Warnings | maintainability |
| NFR-008 | Code Style And Line Endings | maintainability |
| NFR-009 | Format Checks In Hook And CI | maintainability |
| NFR-010 | Pre-Commit Hook | maintainability |
| NFR-011 | Test Projects And Frameworks | maintainability |
| NFR-012 | Contract Tests For Versions And Docs | maintainability |
| NFR-013 | CI Workflow | maintainability |
| NFR-014 | API Description Lint | maintainability |
| NFR-015 | Branch Flow And Action Pinning | maintainability |
| NFR-016 | Package Sources And Local Library Override | maintainability |
| NFR-017 | Single Version Source And Symbols | maintainability |
| NFR-018 | Target Frameworks | portability |
| NFR-019 | SDK Pinning | portability |
| NFR-020 | Operating Systems And Architectures | portability |
| NFR-021 | Self-Contained Single-File Publish | portability |
| NFR-022 | Linux Native Dependencies | portability |
| NFR-023 | WebAssembly Head | portability |
| NFR-024 | Browser Settings Not Persisted | portability |
| NFR-025 | Platform-Specific Paths And Sockets | portability |
| NFR-026 | Release Workflow | portability |
| NFR-027 | MSI Installer | portability |
| NFR-028 | MSIX Packages | portability |
| NFR-029 | No Container Image | portability |
| NFR-030 | Warm Server Engine | performance |
| NFR-031 | Thread Pool Reserve For Requests | performance |
| NFR-032 | Simulation Processor Share | performance |
| NFR-033 | Desktop Simulation Off UI Thread | performance |
| NFR-034 | Compile On Copies Single Drainer | performance |
| NFR-035 | Delayed Busy Overlay | performance |
| NFR-036 | Rx Work On Task Pool | performance |
| NFR-037 | Plot Memory Retirement | performance |
| NFR-038 | Raster Export Size Cap | performance |
| NFR-039 | Server Response Compression And Caching | performance |
| NFR-040 | Server Lean Host And In-Memory Uploads | performance |
| NFR-041 | Lazy Static Font And Resource Caches | performance |
| NFR-042 | Off-UI-Thread Saves | performance |
| NFR-043 | Atomic File Writes | reliability |
| NFR-044 | Locked File Retry And In-Place Fallback | reliability |
| NFR-045 | Periodic Recovery Copy | reliability |
| NFR-046 | Crash-Safe Recovery Sessions | reliability |
| NFR-047 | Unhandled Error Fail-Safe End | reliability |
| NFR-048 | Process Crash Logging | reliability |
| NFR-049 | Startup Failure Visible | reliability |
| NFR-050 | Unreadable Settings Fallback | reliability |
| NFR-051 | Desktop Close Guard | reliability |
| NFR-052 | Desktop Logging | reliability |
| NFR-053 | Compilation Watchdog | reliability |
| NFR-054 | Server Job Timeout And Graceful Stop | reliability |
| NFR-055 | Server Admission Control | reliability |
| NFR-056 | Job Isolation Per Scope | reliability |
| NFR-057 | Partial Output On Job Failure | reliability |
| NFR-058 | CLI Two-Step Interrupt | reliability |
| NFR-059 | Client Retry With Backoff | reliability |
| NFR-060 | Client Timeouts | reliability |
| NFR-061 | Stale Unix Socket Recovery | reliability |
| NFR-062 | Server Uniform Error Answers | reliability |
| NFR-063 | Thread-Safe View Model State | reliability |
| NFR-064 | Browser Session-Only State | reliability |
| NFR-065 | Simulation Runs In Chunks Of 64 | performance |
| NFR-066 | No Performance Targets In Code | performance |
| NFR-067 | API Key Authentication | security |
| NFR-068 | TLS Transport | security |
| NFR-069 | Client Key Protection | security |
| NFR-070 | Client Server Address Validation | security |
| NFR-071 | Unix Socket Access Control | security |
| NFR-072 | Response Hardening Headers | security |
| NFR-073 | Generic Error Answers | security |
| NFR-074 | Request Input Limits | security |
| NFR-075 | File Import Hardening | security |
| NFR-076 | Log Injection Escape | security |
| NFR-077 | Minimal Host Configuration | security |
| NFR-078 | Outbound Links Fixed | security |
| NFR-079 | Supply Chain Pinning | security |
| NFR-080 | Dependency Update Scanning | security |
| NFR-081 | Least Privilege Workflows | security |
| NFR-082 | Release Integrity | security |
| NFR-083 | MSIX Signing | security |
| NFR-084 | Release Symbols Path Scrub | security |
| NFR-085 | Vulnerability Reporting Policy | security |
| NFR-086 | Project File Versions | compatibility |
| NFR-087 | Legacy Time Zone Read | compatibility |
| NFR-088 | App Settings Versions | compatibility |
| NFR-089 | Project File Schema | compatibility |
| NFR-090 | API Path Versioning | compatibility |
| NFR-091 | OpenAPI Contract | compatibility |
| NFR-092 | Breaking Change Gate | compatibility |
| NFR-093 | Tolerant Client Strict Server | compatibility |
| NFR-094 | Content Negotiation | compatibility |
| NFR-095 | Version Introspection | compatibility |
| NFR-096 | Interoperability Import Formats | compatibility |
| NFR-097 | Interoperability Export Formats | compatibility |
| NFR-098 | Windows Package Compatibility | compatibility |
| NFR-099 | Signing Outside The Repo | security |
| NFR-100 | Browser Head Sets No Security Headers | security |
| NFR-101 | Portfolio Extension Reserved But Unused | compatibility |
| NFR-102 | Single Language User Texts | usability |
| NFR-103 | Culture Aware Numbers And Dates | usability |
| NFR-104 | Unknown Culture Rejected | usability |
| NFR-105 | Seven Selectable Themes | usability |
| NFR-106 | CLI Output Theme | usability |
| NFR-107 | Keyboard Shortcuts | usability |
| NFR-108 | No Undo | usability |
| NFR-109 | Unsaved Changes Confirmation | usability |
| NFR-110 | Dock And Grid Layout Persistence | usability |
| NFR-111 | Main Window Placement Remembered | usability |
| NFR-112 | Browser Settings Last For The Page | usability |
| NFR-113 | Recent Files And Persistent Defaults | usability |
| NFR-114 | Help Menu Links | usability |
| NFR-115 | Tooltips | usability |
| NFR-116 | Error Dialogs And Toasts | usability |
| NFR-117 | Busy Indicator | usability |
| NFR-118 | Startup And Crash Messages | usability |
| NFR-119 | CLI Help And Version Text | usability |
| NFR-120 | CLI Argument Error Messages | usability |
| NFR-121 | CLI Cancel Feedback | usability |
| NFR-122 | Server Problem Texts | usability |
| NFR-123 | Theme Colours From Semi Package | usability |

## Performance

### NFR-030 Warm Server Engine

| Field | Value |
|---|---|
| Quality | performance |
| Fact | `zpp serve` builds the engine once per process and runs a warm-up (sample plan through every output, raster then vector, plus a 200-iteration simulation) before `/health/ready` reports ready; `/health/live` answers as soon as it listens. Failed warm-up leaves the server not ready and logs why. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]], [[CMP-02 Engine\|CMP-02 Engine]]; server |
| Configurable | fixed in code (200 iterations, embedded `warm-up.zpp`) |
| Rules | - |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/WarmUpService.cs:23:c_WarmUpIterations; src/Zametek.ProjectPlan.CommandLine/Server/WarmUpService.cs:114:ExecuteAsync; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:373:MapHealthChecks; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:151:RunAsync |

- Doc note: docs/COMMAND-LINE.md:261 says a plan that takes a new zpp process ~750 ms takes a warm server ~25 ms (measurement, not in code)

### NFR-031 Thread Pool Reserve For Requests

| Field | Value |
|---|---|
| Quality | performance |
| Fact | server raises the thread-pool minimum to ProcessorCount + the most threads that MaxJobs simulations can take (sum of P/i), so status requests are not starved by `Parallel.For` simulations; the minimum only goes up. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]], [[CMP-02 Engine\|CMP-02 Engine]]; server |
| Configurable | derived from MaxJobs (default ProcessorCount) |
| Rules | [[Limits#BR-010 Server Limits Defaults And Bounds\|BR-010]], [[Limits#BR-011 Job Concurrency And Busy Rejection\|BR-011]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:178:KeepThreadsForRequests; src/Zametek.Engine.ProjectPlan/Miscellaneous/SimulationProcessorShare.cs:39:MostThreads |

### NFR-032 Simulation Processor Share

| Field | Value |
|---|---|
| Quality | performance |
| Fact | each simulation that starts gets processors / (simulations running, itself included), at least 1, kept until it ends; a single zpp job gets all processors. Result does not depend on thread count. A request may set MaximumSimulationThreads instead. |
| Where | [[CMP-02 Engine\|CMP-02 Engine]]; CLI, server |
| Configurable | `MaximumSimulationThreads` of the job request; else fixed rule |
| Rules | [[Limits#BR-125 Simulation Iterations Range\|BR-125]] |
| Source | src/Zametek.Engine.ProjectPlan/Miscellaneous/SimulationProcessorShare.cs:53:Begin; src/Zametek.Engine.ProjectPlan/JobRunner.cs:385:RunAsync |

### NFR-033 Desktop Simulation Off UI Thread

| Field | Value |
|---|---|
| Quality | performance |
| Fact | desktop simulation runs on `Task.Run` with `MaxDegreeOfParallelism` (default -1 = ProcessorCount); progress reported at most every 0.1 s and logged at most every 2 s; one run at a time (second request ignored). |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]]; desktop, browser |
| Configurable | MaxDegreeOfParallelism property, default -1 |
| Rules | [[Limits#BR-125 Simulation Iterations Range\|BR-125]], [[State#BR-134 Simulation Result Belongs To Revision\|BR-134]] |
| Source | src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:94:s_ProgressInterval; :98:s_LogInterval; :910:m_MaxDegreeOfParallelism; :1009:RunAsync; :1082:RunAsync |

### NFR-034 Compile On Copies Single Drainer

| Field | Value |
|---|---|
| Quality | performance |
| Fact | auto-compile works on a snapshot copy of the plan; at most one thread compiles; edits made during a compile are batched into one later compile, never cancelled into the running one; older snapshots never publish over newer ones (ticket). |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]]; desktop, browser, CLI, server |
| Configurable | auto compile on/off (setting) |
| Rules | [[State#BR-041 Auto Compile On Edit\|BR-041]], [[State#BR-042 Manual Compile Always Runs\|BR-042]], [[State#BR-045 Timeout Keeps Previous Results And Turns Auto Compile Off\|BR-045]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CompilationScheduler.cs:72:TryClaimPublication; :91:TakeSnapshot; :220:Drain |

### NFR-035 Delayed Busy Overlay

| Field | Value |
|---|---|
| Quality | performance |
| Fact | busy overlay for compile appears only after 250 ms of busy; clearing is immediate, so quick auto-compiles never flip the overlay. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]]; desktop, browser |
| Configurable | fixed in code (250 ms) |
| Rules | - |
| Source | src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:237:delayedCoreBusy |

### NFR-036 Rx Work On Task Pool

| Field | Value |
|---|---|
| Quality | performance |
| Fact | chart/graph rebuilds (Gantt, resource, earned value, scenario, arrow/vertex graph, output, tracking) observe on `RxSchedulers.TaskpoolScheduler`; UI-bound state goes back via `MainThreadScheduler`. Headless engine uses `InlineUIDispatcher`. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-02 Engine\|CMP-02 Engine]]; desktop, browser, CLI, server |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ViewModel.ProjectPlan/GanttChartManagement/GanttChartManagerViewModel.cs:1825; src/Zametek.ViewModel.ProjectPlan/GraphManagement/ArrowGraphManagerViewModel.cs:346; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:2568; src/Zametek.Engine.ProjectPlan/ServiceCollectionExtensions.cs:28:AddSingleton |

### NFR-037 Plot Memory Retirement

| Field | Value |
|---|---|
| Quality | performance |
| Fact | each replaced ScottPlot `Plot` (unmanaged Skia memory) is disposed one generation late via the UI dispatcher, so the working set does not grow per rebuild; cost is one retained plot per chart. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]]; desktop, browser, CLI, server |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ViewModel.ProjectPlan/Charts/PlotRetirer.cs:35:PlotRetirer; :50:Retire |

### NFR-038 Raster Export Size Cap

| Field | Value |
|---|---|
| Quality | performance |
| Fact | raster graph exports are scaled down to fit 8,192 x 8,192 px (256 MiB) and side <= 65,500 px; prevents 32-bit byte-count wrap crash in Avalonia and JPEG encoder crash. |
| Where | [[CMP-11 Graphs Avalonia\|CMP-11 Graphs Avalonia]]; desktop, CLI, server |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.Graphs.Avalonia/Export/RasterSizeLimit.cs:15:MaxPixelCount; :18:MaxSideLength; :24:FitScale |

### NFR-039 Server Response Compression And Caching

| Field | Value |
|---|---|
| Quality | performance |
| Fact | JSON, problem, OpenAPI and schema answers are compressed (Brotli, Gzip, level Fastest, also over https); zip not recompressed. Fixed bodies (OpenAPI, schema, info) have strong ETags per encoding, compressed lazily once; Cache-Control `public, max-age=3600` (description/schema), `private, max-age=60` (info), else `no-store`. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:225:AddResponseCompression; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:49:c_InfoCacheControl; :51:c_DescriptionCacheControl; :82:s_Description; src/Zametek.ProjectPlan.CommandLine/Server/ResponseHeadersMiddleware.cs:18:c_NoStore |

### NFR-040 Server Lean Host And In-Memory Uploads

| Field | Value |
|---|---|
| Quality | performance |
| Fact | server uses `WebApplication.CreateEmptyBuilder` + `UseKestrelCore` (no appsettings.json watch, slow start on Linux avoided); multipart upload kept in memory up to the upload limit (no temp file spill). |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | buffer = MaxUploadMegabytes (default 50) |
| Rules | [[Limits#BR-013 Upload And Options Size Limits\|BR-013]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:210:Build; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:239:Configure<FormOptions> |

### NFR-041 Lazy Static Font And Resource Caches

| Field | Value |
|---|---|
| Quality | performance |
| Fact | chart and graph typefaces load once (`Lazy<SKTypeface>`), SKFont cached per (family,size,weight) under lock; PlanCheck caches reflected properties per type; engine set-up (ReactiveUI core, fonts) runs once per process. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-11 Graphs Avalonia\|CMP-11 Graphs Avalonia]], [[CMP-02 Engine\|CMP-02 Engine]]; all |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ViewModel.ProjectPlan/Charts/ChartFonts.cs:66:s_Regular; src/Zametek.Graphs.Avalonia/Rendering/GraphFonts.cs:26; src/Zametek.Graphs.Avalonia/Rendering/InteractiveGraphRenderer.cs:29:s_FontCache; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:35:s_Properties; src/Zametek.Engine.ProjectPlan/ProjectPlanEngine.cs:13:Initialize |

### NFR-042 Off-UI-Thread Saves

| Field | Value |
|---|---|
| Quality | performance |
| Fact | async saves build the file in memory then run the disk write (flush + rename + retry wait) on `Task.Run`, off the desktop UI thread; desktop startup composition runs on a background task behind a splash. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-04 Desktop\|CMP-04 Desktop]]; desktop |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ViewModel.ProjectPlan/Files/FileStreamHelper.cs:49:SaveAsync; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:167:OnFrameworkInitializationCompleted |

### NFR-065 Simulation Runs In Chunks Of 64

| Field | Value |
|---|---|
| Quality | performance |
| Fact | Monte Carlo iterations are split into chunks of 64, each with its own random generator seeded from the run seed; chunks run in parallel and the result does not depend on thread count or order. Cancellation is checked between chunks. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-02 Engine\|CMP-02 Engine]]; UI, CLI, server |
| Configurable | fixed in code (Zametek.Maths.Graphs 4.2.0 ChunkSize = 64) |
| Rules | - |
| Source | Zametek.Maths.Graphs 4.2.0 Zametek.Maths.Graphs.Compilers/Compilers/ScheduleSimulator.cs:61:ChunkSize; Zametek.Maths.Graphs 4.2.0 Zametek.Maths.Graphs.Compilers/Compilers/ScheduleSimulator.cs:240-258:Run |

### NFR-066 No Performance Targets In Code

| Field | Value |
|---|---|
| Quality | performance |
| Fact | The code and CI define no latency or throughput targets and run no benchmarks; the only time bound in CI is the job timeout of 60 minutes. Run times in the docs are measurements, not checked values. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]], [[CMP-12 ViewModel\|CMP-12 ViewModel]]; CI |
| Configurable | - |
| Rules | - |
| Source | .github/workflows/ci.yml:24:timeout-minutes |

- Doc note: docs/COMMAND-LINE.md:261 gives about 750 ms versus about 25 ms per run (measurement)

## Reliability

### NFR-043 Atomic File Writes

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | every save, export, settings/layout and recovery write builds content then writes `<name>.tmp` in the same folder, flushes to disk, and replaces the target (`File.Replace` on Windows keeps attributes/ACL/creation time; atomic `File.Move` overwrite elsewhere; keeps Unix mode; follows links). Temp file deleted in `finally`. Graph library keeps its own identical copy. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-11 Graphs Avalonia\|CMP-11 Graphs Avalonia]], [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-06 Command Line\|CMP-06 Command Line]]; desktop, CLI, server |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ViewModel.ProjectPlan/Files/FileStreamHelper.cs:12:TemporaryExtension; :92:Write; :130:Write; :227:TakePlace; src/Zametek.Graphs.Avalonia/Internal/FileStreamHelper.cs:53; src/Zametek.ProjectPlan.CommandLine/Console/FileJobSink.cs:35:WriteOutputAsync |

- Doc note: docs/TODO.md:262 notes fixed `.tmp` name collides with a user file of that name and with two concurrent writers

### NFR-044 Locked File Retry And In-Place Fallback

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | replacing a target held by another program is retried for 2 s at 100 ms pauses; then (or when no temp file can be created, or file is read-only) it writes in place and raises `WroteInPlace`, which desktop logs as warning. In-place write can leave a partial file. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-11 Graphs Avalonia\|CMP-11 Graphs Avalonia]]; desktop, CLI, server |
| Configurable | fixed in code (2 s / 100 ms) |
| Rules | - |
| Source | src/Zametek.ViewModel.ProjectPlan/Files/FileStreamHelper.cs:15:s_RetryTime; :16:s_RetryPause; :201:PutInPlace; :259:WriteInPlace; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:96:RegisterGlobalExceptionHandlers |

### NFR-045 Periodic Recovery Copy

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | desktop writes a recovery copy every 5 min when the plan has changes not yet copied (revision counters); one write at a time (an interval during a write is skipped); copy removed when plan has no changes; end waits up to 5 s for an in-flight copy. Copies live in `<settings>/recovery`, not next to user files. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-04 Desktop\|CMP-04 Desktop]]; desktop |
| Configurable | on/off via Settings "Keep a Recovery Copy" (`KeepRecoveryCopy`); interval fixed 5 min |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]], [[State#BR-048 Unsaved And Stale Flags\|BR-048]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:25:Interval; :42:m_Gate; :84:EndWait; :119:WriteCopyIfChangedAsync; :242:End; src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingFileHelper.cs:101:DefaultRecoveryFolderLocation |

- Doc note: docs/TODO.md:46 records the open question of making the 5 min configurable

### NFR-046 Crash-Safe Recovery Sessions

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | each session holds a `<id>.lock` file (FileShare.None, DeleteOnClose) that the OS releases however the process ends; a copy whose lock nobody holds is a left copy and is offered at next start (Open / Not now / Delete). Copy file written before its info file; left `.tmp` parts of dead sessions are removed; unreadable info degrades to a copy with no title. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-04 Desktop\|CMP-04 Desktop]]; desktop |
| Configurable | fixed in code |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:38:BeginSession; :69:WriteCopyAsync; :110:FindLeftCopies; :155:RemoveLeftTemporaryFiles; :181:IsAlive; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:183:OfferLeftCopiesAsync |

### NFR-047 Unhandled Error Fail-Safe End

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | an unhandled exception on the UI thread or in a ReactiveUI command/subscription is logged, a recovery copy is written (waits max 15 s), the user is told, and the app ends with exit code 1; after 5 exceptions it ends without waiting for the user. Close after error asks nothing. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-04 Desktop\|CMP-04 Desktop]]; desktop |
| Configurable | fixed in code (15 s, 5) |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Recovery/UnhandledErrorHandler.cs:23:CopyTimeLimit; :28:MostExceptions; :95:Handle; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:61:UnhandledErrors; :243:Dispatcher.UIThread.UnhandledException; src/Zametek.ProjectPlan.Desktop/Program.cs:41:BuildAvaloniaApp |

### NFR-048 Process Crash Logging

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | desktop and browser hook `AppDomain.UnhandledException` (Fatal log) and `TaskScheduler.UnobservedTaskException` (Error log, not marked observed). Desktop on a terminating non-UI exception writes a recovery copy (max 15 s) then flushes the log. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-05 Browser\|CMP-05 Browser]]; desktop, browser |
| Configurable | fixed in code |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| Source | src/Zametek.ProjectPlan.Desktop/App.axaml.cs:93:RegisterGlobalExceptionHandlers; :234:s_KeepCopyBeforeTheEnd; src/Zametek.ProjectPlan.Browser/App.axaml.cs:43:RegisterGlobalExceptionHandlers |

### NFR-049 Startup Failure Visible

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | desktop startup errors are logged Fatal, written to stderr and shown in a StartupFailureWindow; app exits with code 1 on close (or at once if the window fails). Browser paints the error text on the page. Splash cancel ends startup. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-05 Browser\|CMP-05 Browser]]; desktop, browser |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ProjectPlan.Desktop/App.axaml.cs:315:OnFrameworkInitializationCompleted; :456:ShowStartupFailure; src/Zametek.ProjectPlan.Browser/App.axaml.cs:107:BuildRootView |

### NFR-050 Unreadable Settings Fallback

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | a settings file that cannot be parsed does not stop startup: defaults are used, the file is moved to `<name>.bad` (overwrite), error logged, user warned once. Corrupt data-grid layout file resets to default with a warning. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-04 Desktop\|CMP-04 Desktop]]; desktop |
| Configurable | fixed in code |
| Rules | [[Limits#BR-110 Settings Defaults And Limits\|BR-110]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:39:SettingServiceBase; :113:SetAside; src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingService.cs:49; :78; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:283 |

### NFR-051 Desktop Close Guard

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | window close is cancelled while a save, save-as or export runs, and asks to confirm when the project has unsaved changes; window placement save errors are logged, not thrown. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-04 Desktop\|CMP-04 Desktop]]; desktop |
| Configurable | fixed in code |
| Rules | [[State#BR-048 Unsaved And Stale Flags\|BR-048]] |
| Source | src/Zametek.ProjectPlan.Desktop/App.axaml.cs:206:WindowCloseGuard; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/WindowCloseGuard.cs:21; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:383:KeepPlacement |

### NFR-052 Desktop Logging

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | desktop logs with Serilog to `<settings>/logs/app-.log`, rolling daily, 7 files kept, level Information; browser logs to the developer console (Error+ on stderr); CLI/server log to stderr (text or JSON, `--verbose` widens). |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-05 Browser\|CMP-05 Browser]], [[CMP-06 Command Line\|CMP-06 Command Line]]; desktop, browser, CLI, server |
| Configurable | CLI/server `--verbose`, `--log-format`; desktop fixed |
| Rules | - |
| Source | src/Zametek.ProjectPlan.Desktop/App.axaml.cs:36:ConfigureSerilog; src/Zametek.ProjectPlan.Browser/App.axaml.cs:34:ConfigureSerilog; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:398:CreateLogger |

### NFR-053 Compilation Watchdog

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | each compile (plan, transitive reduction, arrow graph) runs under a CancellationTokenSource timer; compilers check the token between phases and in resource scheduling; a timeout becomes `GraphCompilationTimeoutException`, nothing is published and previous results stay whole. Budget <= 0 disables. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-02 Engine\|CMP-02 Engine]]; desktop, browser, CLI, server |
| Configurable | `CompilationTimeoutMilliseconds` setting / CLI compile timeout option |
| Rules | [[Limits#BR-044 Compile Timeout\|BR-044]], [[State#BR-045 Timeout Keeps Previous Results And Turns Auto Compile Off\|BR-045]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/CompilationTimeoutHelper.cs:31:CreateTimeoutSource; :71:Run; src/Zametek.ViewModel.ProjectPlan/Core/CompilationScheduler.cs:148:Compile; src/Zametek.ViewModel.ProjectPlan/Services/GraphCompilationService.cs:67 |

### NFR-054 Server Job Timeout And Graceful Stop

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | a server job's time limit starts before the body is read (bounds upload + job); linked to client abort; timeout answers 503 problem `JobTimeout`. Job's calendar stops on cancel (`WorkCancellation`). Host shutdown lets running jobs finish within JobTimeoutSeconds. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]], [[CMP-02 Engine\|CMP-02 Engine]]; server |
| Configurable | JobTimeoutSeconds (zpp-serve.json, `ZPP_JobTimeoutSeconds`, option) |
| Rules | [[Limits#BR-012 Job Timeout\|BR-012]], [[Limits#BR-011 Job Concurrency And Busy Rejection\|BR-011]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:462:CompileAnswerAsync; :559; :608:ListScenariosAnswerAsync; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:246:HostOptions; src/Zametek.Engine.ProjectPlan/JobRunner.cs:124:RunAsync |

### NFR-055 Server Admission Control

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | jobs pass a concurrency limiter (permits MaxJobs, queue MaxQueue, oldest first); over-limit answers 503 Busy with `Retry-After: 5`; status/health/description paths bypass the limiter; Kestrel `MaxConcurrentConnections` bounds all connections; API-key check runs before the limiter. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | MaxJobs, MaxQueue, MaxConnections (defaults in ServeLimits) |
| Rules | [[Limits#BR-010 Server Limits Defaults And Bounds\|BR-010]], [[Limits#BR-011 Job Concurrency And Busy Rejection\|BR-011]], [[Limits#BR-013 Upload And Options Size Limits\|BR-013]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:72:RetryAfterSeconds; :255:AddRateLimiter; :466:MaxConcurrentConnections; src/Zametek.ProjectPlan.CommandLine/Server/ServeLimits.cs:13:MaxJobs |

### NFR-056 Job Isolation Per Scope

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | every engine job gets its own DI scope (project, view models, clock, dialog sink), disposed at job end, so one job leaves nothing for the next; running-job list is bounded by concurrent jobs and keeps nothing after a job ends. |
| Where | [[CMP-02 Engine\|CMP-02 Engine]], [[CMP-06 Command Line\|CMP-06 Command Line]]; CLI, server |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.Engine.ProjectPlan/JobRunner.cs:113:RunAsync; src/Zametek.ProjectPlan.CommandLine/Server/RunningJobs.cs:9:RunningJobs; :26:Begin |

### NFR-057 Partial Output On Job Failure

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | a chart/graph that fails does not stop the job (CompletedWithErrors, rest produced); job cancel stops before next step, output during cancel not stored, outputs already stored stay whole; simulation stops between chunks. |
| Where | [[CMP-02 Engine\|CMP-02 Engine]], [[CMP-06 Command Line\|CMP-06 Command Line]]; CLI, server |
| Configurable | fixed in code |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]], [[State#BR-047 Compilation Errors Suppress Outputs\|BR-047]] |
| Source | src/Zametek.Engine.ProjectPlan/JobRunner.cs:88:RunAsync; src/Zametek.ProjectPlan.CommandLine/Console/InterruptHandler.cs:6:InterruptHandler |

### NFR-058 CLI Two-Step Interrupt

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | first SIGINT/SIGTERM cancels the run (message, exit code Cancelled); second signal is not handled and the OS kills the process. Platforms without signal support keep default behaviour. Server uses host signal handling. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; CLI |
| Configurable | fixed in code |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Console/InterruptHandler.cs:48:Handle; src/Zametek.ProjectPlan.CommandLine/Program.cs:83; src/Zametek.ProjectPlan.CommandLine/Program.cs:95 |

### NFR-059 Client Retry With Backoff

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | `zpp --server` retries 503 Busy (not JobTimeout) honouring Retry-After (min 1 s, default 5 s), doubling per try up to 30 s (or server value if larger), +0-25 % jitter, for at most 2 min total. No redirects followed; loopback bypasses proxy. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; CLI |
| Configurable | fixed in code (BusyLimit 2 min) |
| Rules | [[Limits#BR-011 Job Concurrency And Busy Rejection\|BR-011]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:32:BusyLimit; :56:s_DefaultRetryAfter; :62:s_LongestBackOff; :395:PostAsync; :570:GetBackOff; :216:CreateHandler |

### NFR-060 Client Timeouts

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | connect timeout 30 s; limits query 30 s; per-request timeout from `--server-timeout` (0 = none) or computed from server limits: (JobTimeout + MaxCompileTimeout) x (queue rounds + 1) + max(10 %, 30 s), capped at ~49 days; answer size cap 1 GiB; progress polled after 2 s, every 2 s (min 1 s), only when log shows Information. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; CLI |
| Configurable | `--server-timeout` (ms); else derived |
| Rules | [[Limits#BR-012 Job Timeout\|BR-012]], [[Limits#BR-044 Compile Timeout\|BR-044]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:35:LimitsTimeout; :65:s_ConnectTimeout; :69:s_FirstProgressWait; :679:GetRequestTimeout; src/Zametek.ProjectPlan.CommandLine/Client/ClientSettings.cs:31:DefaultMaxAnswerBytes; src/Zametek.ProjectPlan.CommandLine/Client/ClientSettingsHelper.cs:113 |

### NFR-061 Stale Unix Socket Recovery

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | on start the server probes an existing socket file (2 s answer limit); a socket nothing listens on is removed so a killed server can restart; a live one is a start failure; folders/other files are a usage error. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | fixed in code |
| Rules | [[Security#BR-008 Local-Only Access Without Key\|BR-008]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Sockets/UnixSocketFileHelper.cs:24:s_AnswerLimit; :30:PrepareAsync; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:140 |

### NFR-062 Server Uniform Error Answers

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | unexpected exceptions and unmatched routes become problem-details answers (exception handler + status-code pages); server returns exit code success when stopped as asked, usage error or failure otherwise; log flushed in `finally`. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server, CLI |
| Configurable | fixed in code |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:300:UseExceptionHandler; :157:RunAsync; src/Zametek.ProjectPlan.CommandLine/Program.cs:103 |

### NFR-063 Thread-Safe View Model State

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | shared view-model state is guarded by `Lock` objects and Interlocked revision counters; simulation results are written only if the scenario revision still matches (compare-and-write in core), else discarded. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]]; desktop, browser, CLI, server |
| Configurable | fixed in code |
| Rules | [[State#BR-134 Simulation Result Belongs To Revision\|BR-134]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:250; src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:1088; :1116:TrySetSimulationSummary |

### NFR-064 Browser Session-Only State

| Field | Value |
|---|---|
| Quality | reliability |
| Fact | browser settings, dock/grid layouts and recents live in memory for the page lifetime only; lost on reload; no recovery copy registered in browser module. |
| Where | [[CMP-05 Browser\|CMP-05 Browser]]; browser |
| Configurable | fixed in code |
| Rules | [[Limits#BR-110 Settings Defaults And Limits\|BR-110]] |
| Source | src/Zametek.ProjectPlan.Browser/BrowserSettingService.cs:23:BrowserSettingService; src/Zametek.ProjectPlan.Browser/BrowserPlatformModule.cs:12:Load |

## Security

### NFR-067 API Key Authentication

| Field | Value |
|---|---|
| Quality | security |
| Fact | zpp serve guards /v1 with one shared bearer API key; a server without key accepts only local, non-browser requests. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | --api-key-file / ZPP_API_KEY (no default); --allow-host |
| Rules | [[Security#BR-006 API Key Strength And Requirement\|BR-006]], [[Security#BR-007 API Key Check On Requests\|BR-007]], [[Security#BR-008 Local-Only Access Without Key\|BR-008]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:304:BuildApp; src/Zametek.ProjectPlan.CommandLine/Server/ApiKeyMiddleware.cs:16:c_Scheme; src/Zametek.ProjectPlan.CommandLine/Server/LocalRequestMiddleware.cs:1 |

- Doc note: -

### NFR-068 TLS Transport

| Field | Value |
|---|---|
| Quality | security |
| Fact | https listeners use the given certificate plus chain, TLS 1.2/1.3 only; plain http off-machine only with a TLS proxy declared. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | --certificate, --certificate-key, --behind-tls-proxy |
| Rules | [[Security#BR-009 Transport Security Of Server\|BR-009]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:59:TlsProtocols; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:442:CreateHttpsOptions; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:135 |

- Doc note: -

### NFR-069 Client Key Protection

| Field | Value |
|---|---|
| Quality | security |
| Fact | zpp client refuses key over non-loopback plain http, follows no redirect, and bypasses env proxy for loopback and sockets. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; CLI |
| Configurable | --allow-key-over-http (default off); --api-key-file / ZPP_API_KEY |
| Rules | [[Security#BR-005 API Key Not Over Plain HTTP\|BR-005]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Client/ClientSettingsHelper.cs:92:Resolve; src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:216:CreateHandler |

- Doc note: -

### NFR-070 Client Server Address Validation

| Field | Value |
|---|---|
| Quality | security |
| Fact | --server / ZPP_SERVER must be http(s) without user-info, query or fragment, or unix:<path>; else usage error before any send. Answer body capped at 1 GiB. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; CLI |
| Configurable | --server, ZPP_SERVER; MaxAnswerBytes fixed 1L<<30 |
| Rules | - |
| Source | src/Zametek.ProjectPlan.CommandLine/Client/ClientSettingsHelper.cs:137:ParseServer; src/Zametek.ProjectPlan.CommandLine/Client/ClientSettings.cs:31:DefaultMaxAnswerBytes; src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:206:CreateClient |

- Doc note: -

### NFR-071 Unix Socket Access Control

| Field | Value |
|---|---|
| Quality | security |
| Fact | Unix socket restricted to current user right after bind (mode 0600 on Unix, ACL on Windows). |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | socket listen address; restriction fixed |
| Rules | [[Security#BR-009 Transport Security Of Server\|BR-009]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:250:BuildApp; src/Zametek.ProjectPlan.CommandLine/Sockets/UnixSocketFileHelper.cs:126; src/Zametek.ProjectPlan.CommandLine/Sockets/UnixSocketFileHelper.cs:144 |

- Doc note: -

### NFR-072 Response Hardening Headers

| Field | Value |
|---|---|
| Quality | security |
| Fact | every response gets Request-Id, X-Content-Type-Options: nosniff, Cache-Control: no-store (unless set); no Server header; no HSTS, no CORS. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | fixed in code |
| Rules | [[Security#BR-009 Transport Security Of Server\|BR-009]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/ResponseHeadersMiddleware.cs:51:InvokeAsync; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:461:ConfigureKestrel |

- Doc note: docs/API.md:876 records HSTS/CORS absence as deviation SEC-3/SEC-15.

### NFR-073 Generic Error Answers

| Field | Value |
|---|---|
| Quality | security |
| Fact | unexpected exceptions and unanswered statuses become application/problem+json with generic text naming only trace id. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:300:BuildApp; src/Zametek.ProjectPlan.CommandLine/Problems/ProblemHelper.cs:173:WriteUnexpectedErrorAsync; src/Zametek.Resource.ProjectPlan/Messages.resx:711:Message_ServeUnexpectedError |

- Doc note: -

### NFR-074 Request Input Limits

| Field | Value |
|---|---|
| Quality | security |
| Fact | body, multipart, options size/depth, connections, job concurrency and time are bounded; unknown options members refused (strict JSON). |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | MaxUploadMegabytes, MaxConnections, MaxJobs, MaxQueue, JobTimeoutSeconds (zpp-serve.json / ZPP_* / option) |
| Rules | [[Limits#BR-010 Server Limits Defaults And Bounds\|BR-010]], [[Limits#BR-011 Job Concurrency And Busy Rejection\|BR-011]], [[Limits#BR-012 Job Timeout\|BR-012]], [[Limits#BR-013 Upload And Options Size Limits\|BR-013]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:462:ConfigureKestrel; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:239; src/Zametek.ProjectPlan.CommandLine/Options/CompileOptionsHelper.cs:23:c_MaxDepth; src/Zametek.ProjectPlan.CommandLine/Json/JobJsonHelper.cs:17:ServerOptions |

- Doc note: -

### NFR-075 File Import Hardening

| Field | Value |
|---|---|
| Quality | security |
| Fact | workbook import is bounded by unpacked size, rows and cells (zip-bomb check before read); server accepts only .xlsx imports, MPP/XML only locally via MPXJ. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-06 Command Line\|CMP-06 Command Line]]; desktop, CLI, server |
| Configurable | fixed in code |
| Rules | [[Limits#BR-098 Workbook Size Limits\|BR-098]], [[Limits#BR-018 Import Problems Capped In API\|BR-018]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxWorkbookReader.cs:133:UnpackedLength; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxWorkbookReader.cs:171:CountCells; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:511; src/Zametek.ProjectPlan.CommandLine/Client/ClientSettingsHelper.cs:80:Resolve; src/Zametek.ViewModel.ProjectPlan/Files/MicrosoftProjectFileImporter.cs:156 |

- Doc note: -

### NFR-076 Log Injection Escape

| Field | Value |
|---|---|
| Quality | security |
| Fact | text log escapes control chars and U+2028/2029 in all property values; JSON log relies on JSON encoding; API key never logged. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | --log-format text\|json |
| Rules | [[Security#BR-007 API Key Check On Requests\|BR-007]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Logging/LogEscapeSink.cs:15:LogEscapeSink; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:419:CreateLogger |

- Doc note: -

### NFR-077 Minimal Host Configuration

| Field | Value |
|---|---|
| Quality | security |
| Fact | server uses empty WebApplication builder: no appsettings.json, no env config except what ServeSettingsHelper reads. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | fixed in code |
| Rules | [[Limits#BR-010 Server Limits Defaults And Bounds\|BR-010]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:210:BuildApp |

- Doc note: -

### NFR-078 Outbound Links Fixed

| Field | Value |
|---|---|
| Quality | security |
| Fact | desktop opens only hard-coded https URLs via shell; server fetches no URL and calls no other API. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]]; desktop |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/UriHelper.cs:7:LinkMainPage; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/UriHelper.cs:35:Open |

- Doc note: docs/API.md:858 says server never fetches a URL (consistent).

### NFR-079 Supply Chain Pinning

| Field | Value |
|---|---|
| Quality | security |
| Fact | NuGet restore limited to nuget.org with source mapping; workflow actions pinned to commit SHA; Spectral and oasdiff pinned, oasdiff SHA-256 checked; runner images pinned; SDK 10.0.404 pinned. |
| Where | [[CMP-01 Data\|CMP-01 Data]]..[[CMP-12 ViewModel\|CMP-12 ViewModel]]; build |
| Configurable | nuget.config; dependabot.yml |
| Rules | - |
| Source | nuget.config:11:packageSources; .github/workflows/ci.yml:28; .github/workflows/ci.yml:43:OASDIFF_VERSION; .github/workflows/ci.yml:62; .github/workflows/ci.yml:73; global.json:3:version |

- Doc note: -

### NFR-080 Dependency Update Scanning

| Field | Value |
|---|---|
| Quality | security |
| Fact | Dependabot updates only github-actions weekly to develop; no NuGet ecosystem, no CodeQL/secret scan workflow. NU1903 advisories surface as warnings (no WarnAsError). |
| Where | build |
| Configurable | .github/dependabot.yml |
| Rules | - |
| Source | .github/dependabot.yml:6:package-ecosystem; .github/workflows/ci.yml:117; makefile:62:lint |

- Doc note: -

### NFR-081 Least Privilege Workflows

| Field | Value |
|---|---|
| Quality | security |
| Fact | workflow token read-only by default; check-ci has actions:read only; only create-release has contents:write; untrusted refs (tag, head_ref) passed via env not script text; release tag checked against SemVer and requires passed CI. |
| Where | build |
| Configurable | fixed in workflows |
| Rules | - |
| Source | .github/workflows/release.yml:12:permissions; .github/workflows/release.yml:53; .github/workflows/release.yml:282; .github/workflows/release.yml:24:check-tag; .github/workflows/release.yml:49:check-ci; .github/workflows/enforce-master-source.yml:18 |

- Doc note: -

### NFR-082 Release Integrity

| Field | Value |
|---|---|
| Quality | security |
| Fact | release publishes SHA256SUMS.txt for all archives; release created as draft and made public after all uploads. Zip/tar archives are not code-signed. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-06 Command Line\|CMP-06 Command Line]]; release |
| Configurable | fixed in release.yml |
| Rules | - |
| Source | .github/workflows/release.yml:298:Write the checksums; .github/workflows/release.yml:359:createRelease; .github/workflows/release.yml:402:updateRelease |

- Doc note: -

### NFR-083 MSIX Signing

| Field | Value |
|---|---|
| Quality | security |
| Fact | MSIX packages signed with cert thumbprint B7F0...5593, SHA256 timestamp digest, publisher CN=ztkadmin, capability runFullTrust; build-msix.ps1 signs only with -Sign. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-06 Command Line\|CMP-06 Command Line]]; Windows packages |
| Configurable | build-msix.ps1 -Sign (default off) |
| Rules | - |
| Source | pkg/Zametek.ProjectPlan.Desktop.WapPackager/Zametek.ProjectPlan.Desktop.WapPackager.wapproj:57; pkg/Zametek.ProjectPlan.Desktop.WapPackager/Zametek.ProjectPlan.Desktop.WapPackager.wapproj:60; pkg/Zametek.ProjectPlan.Desktop.WapPackager/Package.appxmanifest:13; pkg/Zametek.ProjectPlan.Desktop.WapPackager/Package.appxmanifest:72; build-msix.ps1:125 |

- Doc note: -

### NFR-084 Release Symbols Path Scrub

| Field | Value |
|---|---|
| Quality | security |
| Fact | Release builds embed PDBs with /_/ source paths (ContinuousIntegrationBuild) and strip package .pdb files from publish (non-browser). |
| Where | [[CMP-01 Data\|CMP-01 Data]]..[[CMP-12 ViewModel\|CMP-12 ViewModel]]; release |
| Configurable | Configuration=Release |
| Rules | - |
| Source | Directory.Build.props:29:DebugType; Directory.Build.props:47:ContinuousIntegrationBuild; Directory.Build.targets:82:RemoveSymbolFilesFromThePublish |

- Doc note: -

### NFR-085 Vulnerability Reporting Policy

| Field | Value |
|---|---|
| Quality | security |
| Fact | SECURITY.md routes reports to GitHub private advisories; only newest release gets fixes; scope zpp serve, file reads, packages. API.md holds OWASP API Top 10 review repeated each release. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; repo |
| Configurable | - |
| Rules | - |
| Source | SECURITY.md:5; SECURITY.md:15; SECURITY.md:19; docs/API.md:846:Security review |

- Doc note: -

### NFR-099 Signing Outside The Repo

| Field | Value |
|---|---|
| Quality | security |
| Fact | The MSIX package is signed with a certificate referenced only by thumbprint (SHA256 timestamp digest); the certificate itself is not in the repo. The MSI project has no signing settings. Release zip and tar archives are not code-signed. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-06 Command Line\|CMP-06 Command Line]]; packaging |
| Configurable | PackageCertificateThumbprint in the .wapproj |
| Rules | - |
| Source | pkg/Zametek.ProjectPlan.Desktop.WapPackager/Zametek.ProjectPlan.Desktop.WapPackager.wapproj:57-61:AppxPackageSigningEnabled; pkg/Zametek.ProjectPlan.MsiPackager/Zametek.ProjectPlan.MsiPackager.wixproj:1 |

### NFR-100 Browser Head Sets No Security Headers

| Field | Value |
|---|---|
| Quality | security |
| Fact | The browser head's index.html sets no Content-Security-Policy and no subresource integrity; response headers are left to the web host, which is not part of the repo. |
| Where | [[CMP-05 Browser\|CMP-05 Browser]]; browser |
| Configurable | host configuration (outside the repo) |
| Rules | - |
| Source | src/Zametek.ProjectPlan.Browser/wwwroot/index.html:1-36 |

## Usability

### NFR-102 Single Language User Texts

| Field | Value |
|---|---|
| Quality | usability |
| Fact | All user texts (menus, labels, titles, tooltips, messages, enums, themes) come from neutral .resx files: 12 in Resource (~1100 entries) and 3 in Graphs Avalonia; no culture-specific satellite .resx file exists in the repo, so the UI text is English only. |
| Where | [[CMP-09 Resource\|CMP-09 Resource]], [[CMP-11 Graphs Avalonia\|CMP-11 Graphs Avalonia]], [[CMP-10 View\|CMP-10 View]], [[CMP-12 ViewModel\|CMP-12 ViewModel]] |
| Configurable | fixed in code (no language setting) |
| Rules | - |
| Source | src/Zametek.Resource.ProjectPlan/Messages.resx:177:Message_CompilationErrors; src/Zametek.Resource.ProjectPlan/Themes.resx:126:Theme_Default; src/Zametek.Resource.ProjectPlan/Menus.Designer.cs:50:Culture; src/Zametek.Graphs.Avalonia/Graphs_Messages.resx; git ls-files "*.resx" (15 files, none with culture suffix) |

### NFR-103 Culture Aware Numbers And Dates

| Field | Value |
|---|---|
| Quality | usability |
| Fact | Numbers, dates and percentages shown to the user and cells read from imported workbooks are formatted and parsed with the current culture of the process (the machine's culture). |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-06 Command Line\|CMP-06 Command Line]] |
| Configurable | OS culture; for zpp serve `--culture <name>` (default the machine's), applied to the whole process before any formatting |
| Rules | - |
| Source | src/Zametek.ViewModel.ProjectPlan/Xlsx/ImportRow.cs:185:TryParse(CurrentCulture); src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:563:Label_SimulationMean; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:279:Label_WorkStartsOn; src/Zametek.ProjectPlan.CommandLine/Server/ServeOptions.cs:59:Culture; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:121:DefaultThreadCurrentCulture; src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:392:ResolveCulture |

### NFR-104 Unknown Culture Rejected

| Field | Value |
|---|---|
| Quality | usability |
| Fact | `zpp serve --culture` accepts only predefined cultures; an unknown name ends with a usage error that says the name is not a culture the machine knows. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]] |
| Configurable | `--culture` |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:401:GetCultureInfo(predefinedOnly); src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:405:Message_CultureNotKnown; src/Zametek.Resource.ProjectPlan/Messages.resx:516:Message_CultureNotKnown |

### NFR-105 Seven Selectable Themes

| Field | Value |
|---|---|
| Quality | usability |
| Fact | Settings > Themes offers seven radio items: Default (follows the system), Light, Dark and the Semi themes Aquatic, Desert, Dusk, NightSky; the choice sets the application theme variant at once and maps to a Light or Dark base theme for charts and graphs. |
| Where | [[CMP-10 View\|CMP-10 View]], [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-03 Shell\|CMP-03 Shell]] |
| Configurable | menu choice, persisted as `SelectedTheme` in user settings (default empty -> Default) |
| Rules | - |
| Source | src/Zametek.View.ProjectPlan/MainView.axaml:236:Menu_Themes; src/Zametek.View.ProjectPlan/Miscellaneous/ThemeHelper.cs:10:GetThemeVariant; src/Zametek.View.ProjectPlan/MainView.axaml.cs:140:UpdateTheme; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:805:ChangeThemeAsync; src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs:24:SelectedTheme; src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingService.cs:274:SelectedTheme |

### NFR-106 CLI Output Theme

| Field | Value |
|---|---|
| Quality | usability |
| Fact | The command line has no UI theme; charts and graphs it writes use `--base-theme` (Light or Dark, default Light). |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]] |
| Configurable | `-t/--base-theme` default Light |
| Rules | - |
| Source | src/Zametek.ProjectPlan.CommandLine/Options/Options.cs:100:BaseTheme; src/Zametek.Common.ProjectPlan/Other/BaseTheme.cs:5:BaseTheme |

### NFR-107 Keyboard Shortcuts

| Field | Value |
|---|---|
| Quality | usability |
| Fact | The main view binds seven shortcuts, also shown in the menus: Ctrl+O open, Ctrl+S save, Ctrl+D show dates, Ctrl+F classic dates, Ctrl+W hide cost, Ctrl+E hide billing, Ctrl+L save layout; no other key bindings or access keys exist in the views. |
| Where | [[CMP-10 View\|CMP-10 View]] |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.View.ProjectPlan/MainView.axaml:19:KeyBindings; src/Zametek.View.ProjectPlan/MainView.axaml:81:InputGesture; src/Zametek.View.ProjectPlan/MainView.axaml:276:InputGesture="Ctrl+L"; grep `KeyBinding\|HotKey\|AccessKey` src/**/*.axaml (only MainView) |

### NFR-108 No Undo

| Field | Value |
|---|---|
| Quality | usability |
| Fact | The application has no undo or redo command; protection against lost edits is the unsaved-changes confirmation and the recovery copy. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-10 View\|CMP-10 View]] |
| Configurable | - |
| Rules | [[State#BR-048 Unsaved And Stale Flags\|BR-048]], [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| Source | grep `(?i)undo\|redo` src/**/*.cs,*.axaml (no command); src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1320:ProjectHasChanges; src/Zametek.Resource.ProjectPlan/Messages.resx:282:Message_ProjectUnsavedChanges |

### NFR-109 Unsaved Changes Confirmation

| Field | Value |
|---|---|
| Quality | usability |
| Fact | Open, close of the project, close of the window (title bar or File > Exit) and other replacing actions ask an OK/Cancel question when the project has unsaved changes; the window waits for a save or export in progress before it closes. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-10 View\|CMP-10 View]] |
| Configurable | fixed in code |
| Rules | [[State#BR-048 Unsaved And Stale Flags\|BR-048]] |
| Source | src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1320:OpenProjectFileAsync; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:206:WindowCloseGuard; src/Zametek.View.ProjectPlan/MainView.axaml.cs:47:ExitRequested; src/Zametek.View.ProjectPlan/Miscellaneous/DialogService.cs:209:ShowConfirmationAsync |

### NFR-110 Dock And Grid Layout Persistence

| Field | Value |
|---|---|
| Quality | usability |
| Fact | Settings > Save Layout (Ctrl+L) writes the dock layout and the data grid column layouts; Reset Dock Layout restores the defaults; at start a saved dock layout that cannot be read, cannot start, or lacks a tool of this version is replaced by the default layout with a log warning. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-10 View\|CMP-10 View]], [[CMP-04 Desktop\|CMP-04 Desktop]] |
| Configurable | files `DockLayout.json`, `DataGridLayout.json` next to `UserSettings.json` in `~/.zametek/projectplan.net` (fallback AppData/Zametek/projectplan.net) |
| Rules | - |
| Source | src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1126:SaveLayout; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1160:RestoreLayout; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1270:ResetLayout; src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingFileHelper.cs:14:c_DockLayout; src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingService.cs:78:DataGridLayout catch |

### NFR-111 Main Window Placement Remembered

| Field | Value |
|---|---|
| Quality | usability |
| Fact | The desktop head tracks the main window position, size and maximized state and saves it at close; the next start uses it to place the window. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]] |
| Configurable | `MainWindowPlacement` in user settings |
| Rules | - |
| Source | src/Zametek.ProjectPlan.Desktop/App.axaml.cs:262:MainWindowPlacementRule.Decide; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:433:Closed; src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingService.cs:330:MainWindowPlacement |

### NFR-112 Browser Settings Last For The Page

| Field | Value |
|---|---|
| Quality | usability |
| Fact | In the browser head the theme, layouts and recent files are kept only in memory for the page; a reload loses them, and File > Exit is hidden. |
| Where | [[CMP-05 Browser\|CMP-05 Browser]], [[CMP-10 View\|CMP-10 View]] |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ProjectPlan.Browser/BrowserSettingService.cs:10:BrowserSettingService; src/Zametek.ProjectPlan.Browser/App.axaml.cs:95:CanExit; src/Zametek.View.ProjectPlan/MainView.axaml.cs:59:CanExit |

### NFR-113 Recent Files And Persistent Defaults

| Field | Value |
|---|---|
| Quality | usability |
| Fact | The desktop keeps a recent-files list (max 10) and default display settings (show dates, classic dates, non-working days, hide cost/billing) that each change saves at once to the user settings file. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-12 ViewModel\|CMP-12 ViewModel]] |
| Configurable | `MaxRecentProjectFilePaths` default 10 in UserSettings.json; Settings > Default Settings menu |
| Rules | [[Limits#BR-110 Settings Defaults And Limits\|BR-110]] |
| Source | src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs:26:MaxRecentProjectFilePaths; src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingService.cs:357:RecordRecentProjectFilePath; src/Zametek.View.ProjectPlan/MainView.axaml:177:Menu_DefaultSettings |

### NFR-114 Help Menu Links

| Field | Value |
|---|---|
| Quality | usability |
| Fact | Help menu opens the GitHub wiki (Documentation), the issue tracker (Report Issue), README (Donate) and LICENSE in the browser, and shows an About box; there is no built-in help content. |
| Where | [[CMP-10 View\|CMP-10 View]], [[CMP-12 ViewModel\|CMP-12 ViewModel]] |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.View.ProjectPlan/MainView.axaml:308:Menu_Help; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/UriHelper.cs:9:s_LinkDocumentation; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1662:OpenDocumentationAsync |

### NFR-115 Tooltips

| Field | Value |
|---|---|
| Quality | usability |
| Fact | Views carry 94 `ToolTip.Tip` hints, all taken from ToolTips.resx; no `AutomationProperties` (screen-reader names) are set in any view. |
| Where | [[CMP-10 View\|CMP-10 View]], [[CMP-09 Resource\|CMP-09 Resource]] |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.View.ProjectPlan/MainView.axaml:377:ToolTip_SyncToday; src/Zametek.Resource.ProjectPlan/ToolTips.resx (69 entries); grep `ToolTip.Tip` *.axaml = 94, `AutomationProperties\|TabIndex\|AccessKey` = 0 |

### NFR-116 Error Dialogs And Toasts

| Field | Value |
|---|---|
| Quality | usability |
| Fact | A failed user action shows a modal error box (title "Error", exception message) centred on the main window; compilation errors also show an error toast (max 3 at once, closable); a red border around the window marks compilation errors or stale outputs. |
| Where | [[CMP-10 View\|CMP-10 View]], [[CMP-12 ViewModel\|CMP-12 ViewModel]] |
| Configurable | fixed in code |
| Rules | [[State#BR-047 Compilation Errors Suppress Outputs\|BR-047]], [[State#BR-048 Unsaved And Stale Flags\|BR-048]] |
| Source | src/Zametek.View.ProjectPlan/Miscellaneous/DialogService.cs:71:ShowErrorAsync; src/Zametek.View.ProjectPlan/MainView.axaml.cs:27:c_MaxToastItems; src/Zametek.View.ProjectPlan/MainView.axaml.cs:161:ShowCompilationError; src/Zametek.View.ProjectPlan/MainView.axaml:47:Border.error; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1336:catch ShowErrorAsync |

### NFR-117 Busy Indicator

| Field | Value |
|---|---|
| Quality | usability |
| Fact | While the application is busy, opening, saving, importing, exporting or closing, the view shows a loading overlay with "Please wait" and a wait cursor. |
| Where | [[CMP-10 View\|CMP-10 View]] |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.View.ProjectPlan/MainView.axaml:52:LoadingContainer; src/Zametek.View.ProjectPlan/MainView.axaml.cs:94:m_UpdateCursorSub; src/Zametek.View.ProjectPlan/MainView.axaml.cs:134:UpdateCursor |

### NFR-118 Startup And Crash Messages

| Field | Value |
|---|---|
| Quality | usability |
| Fact | A start failure shows a window with a selectable message and an OK button, then exit code 1; an unhandled error writes a recovery copy if there are changes, tells the user which case applies, and ends the application. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-12 ViewModel\|CMP-12 ViewModel]] |
| Configurable | fixed in code |
| Rules | [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| Source | src/Zametek.ProjectPlan.Desktop/App.axaml.cs:456:ShowStartupFailure; src/Zametek.ProjectPlan.Desktop/Views/StartupFailureWindow.cs:20:StartupFailureWindow; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:225:UnhandledErrorHandler; src/Zametek.ViewModel.ProjectPlan/Recovery/UnhandledErrorHandler.cs:129:Message_UnhandledError |

### NFR-119 CLI Help And Version Text

| Field | Value |
|---|---|
| Quality | usability |
| Fact | `zpp --help` and `zpp serve --help` print a heading with name and version, copyright, any parse errors, a USAGE block (lines fit 80 columns) and every option with its help text; `--version` prints only the name and version; help exits 0, a parse error exits with the usage-error code. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]] |
| Configurable | fixed in code |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Program.cs:570:OnParseErrors; src/Zametek.ProjectPlan.CommandLine/Program.cs:596:DisplayHelp; src/Zametek.ProjectPlan.CommandLine/Options/Options.cs:58:Usage; src/Zametek.ProjectPlan.CommandLine/Server/ServeOptions.cs:30:Usage; src/Zametek.ProjectPlan.CommandLine/Options/Options.cs:73:Option HelpText |

### NFR-120 CLI Argument Error Messages

| Field | Value |
|---|---|
| Quality | usability |
| Fact | Before parsing, zpp refuses an unknown word, an option given twice, a missing or extra value, with a one-line message on stderr that names the argument and points to `zpp --help` (or `zpp serve --help`); enum values are case-insensitive. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]] |
| Configurable | fixed in code |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Options/ArgumentsHelper.cs:311:NotAnOptionOrValue; src/Zametek.ProjectPlan.CommandLine/Options/ArgumentsHelper.cs:229:Message_OptionGivenMoreThanOnce; src/Zametek.ProjectPlan.CommandLine/Program.cs:24:c_HelpCommand; src/Zametek.ProjectPlan.CommandLine/Program.cs:66:CaseInsensitiveEnumValues; src/Zametek.ProjectPlan.CommandLine/Program.cs:103:UsageException; src/Zametek.Resource.ProjectPlan/Messages.resx:609:Message_ArgumentNotOptionOrValue |

### NFR-121 CLI Cancel Feedback

| Field | Value |
|---|---|
| Quality | usability |
| Fact | The first Ctrl+C or SIGTERM makes zpp say it stops after the current step and ends with "The run was cancelled."; a second Ctrl+C ends the process at once. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]] |
| Configurable | fixed in code |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Console/InterruptHandler.cs:58:Message_RunStopping; src/Zametek.ProjectPlan.CommandLine/Program.cs:95:OperationCanceledException; src/Zametek.Resource.ProjectPlan/Messages.resx:864:Message_RunCancelled |

### NFR-122 Server Problem Texts

| Field | Value |
|---|---|
| Quality | usability |
| Fact | zpp serve answers errors as RFC 9457 problem+json with a fixed English title per kind and a type URL that points to its section in docs/API.md; text does not follow Accept-Language. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]] |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ProjectPlan.CommandLine/Problems/ProblemHelper.cs:15:MediaType; src/Zametek.ProjectPlan.CommandLine/Problems/ProblemHelper.cs:18:TypeBase; src/Zametek.ProjectPlan.CommandLine/Problems/ProblemHelper.cs:73:GetTitle; grep `Accept-Language` src (none) |

- Doc note: docs/RESTFUL-API-GUIDE.md:195 says title/detail MAY follow Accept-Language; code does not.

### NFR-123 Theme Colours From Semi Package

| Field | Value |
|---|---|
| Quality | usability |
| Fact | Theme colours come from the Semi.Avalonia 12.1.0.1 theme variants (Aquatic, Desert, Dusk, NightSky plus Light / Dark); the repo defines no high-contrast variant and overrides only a few brushes (editable grid cells, button and text box backgrounds). Contrast ratios are not set or checked in this repo. |
| Where | [[CMP-10 View\|CMP-10 View]], [[CMP-03 Shell\|CMP-03 Shell]]; UI |
| Configurable | theme setting (app settings), CLI --base-theme |
| Rules | - |
| Source | src/Zametek.View.ProjectPlan/Miscellaneous/ThemeHelper.cs:10-21:GetThemeVariant; src/Zametek.Shell.ProjectPlan/Themes/AppResources.axaml:1-41; src/Zametek.View.ProjectPlan/Zametek.View.ProjectPlan.csproj:22:Semi.Avalonia |

## Maintainability

### NFR-001 Logging Desktop Rolling File

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | The desktop app logs through Serilog at Information and above to a daily rolling file `app-<date>.log` in `<settings folder>/logs`, keeping 7 files; unhandled, unobserved-task and startup exceptions are logged as Fatal/Error and the log is flushed at exit. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-03 Shell\|CMP-03 Shell]]; desktop |
| Configurable | fixed in code (level, rolling interval, retained count); the folder follows env var `HOME` (else user profile) as `.zametek/projectplan.net`, fallback `APPDATA`/`Zametek/projectplan.net`, fallback app base directory |
| Rules | - |
| Source | src/Zametek.ProjectPlan.Desktop/App.axaml.cs:36-46:ConfigureSerilog; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:99-127:UnhandledException; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:119,190:Log.CloseAndFlush; src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingFileHelper.cs:18-79:ProductSettingsFolderLocation; src/Zametek.ProjectPlan.Desktop/Zametek.ProjectPlan.Desktop.csproj:54:Serilog.Sinks.File |

### NFR-002 Logging Browser Console

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | The web app logs through Serilog at Information and above to the browser console only (Error and above on stderr); there is no file sink. |
| Where | [[CMP-05 Browser\|CMP-05 Browser]]; browser |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ProjectPlan.Browser/App.axaml.cs:34-37:ConfigureSerilog; src/Zametek.ProjectPlan.Browser/Zametek.ProjectPlan.Browser.csproj:25-27:Serilog.Sinks.Console |

### NFR-003 Logging CLI To Stderr

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | `zpp` writes its log to stderr only, so stdout carries only parseable output; the level is Warning, or Information with `--verbose`; values are escaped so a line end in a value cannot split a log line; invariant culture. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; CLI |
| Configurable | `--verbose` (default off) |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Program.cs:138-163:ConfigureSerilog; src/Zametek.ProjectPlan.CommandLine/Program.cs:78:ConfigureSerilog(options.Verbose); src/Zametek.ProjectPlan.CommandLine/Logging/LogEscapeSink.cs:1:LogEscapeSink |

### NFR-004 Logging Server Text Or Json

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | `zpp serve` logs to stderr as text (`[HH:mm:ss LVL] <trace id> message`) or one JSON object per line, enriched with the request id that the response returns as `Request-Id`; without `--verbose`, Microsoft and Zametek categories are cut to Warning except hosting lifetime and the server namespace (Information); health-check logs are suppressed below Fatal. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | `--log-format Text\|Json` (default Text), `--verbose` (default off) |
| Rules | - |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:63:TextLogTemplate; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:398-437:CreateLogger; src/Zametek.ProjectPlan.CommandLine/Server/ServeOptions.cs:65:LogFormat; src/Zametek.ProjectPlan.CommandLine/Logging/LogFormat.cs:4-12:LogFormat; src/Zametek.ProjectPlan.CommandLine/Logging/TraceIdEnricher.cs:1:TraceIdEnricher; src/Zametek.ProjectPlan.CommandLine/Logging/LogJsonFormatter.cs:1:LogJsonFormatter |

### NFR-005 Logging Abstraction In Libraries

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | Library code (view models, engine) depends only on `Microsoft.Extensions.Logging` `ILogger<T>`; each head bridges it to its own Serilog logger (`SerilogLoggerFactory` in the UI shell, `AddSerilog` in CLI and server). |
| Where | [[CMP-02 Engine\|CMP-02 Engine]], [[CMP-03 Shell\|CMP-03 Shell]], [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-06 Command Line\|CMP-06 Command Line]] |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.Shell.ProjectPlan/CompositionRoot.cs:61-70:SerilogLoggerFactory; src/Zametek.ViewModel.ProjectPlan/Zametek.ViewModel.ProjectPlan.csproj:44:Microsoft.Extensions.Logging.Abstractions; src/Zametek.Engine.ProjectPlan/Zametek.Engine.ProjectPlan.csproj:12-15:Microsoft.Extensions.Logging; src/Zametek.ProjectPlan.CommandLine/Program.cs:168-178:BuildServices; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:220:AddSerilog |

### NFR-006 Server Configuration Layers

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | `zpp serve` settings come from defaults, then `zpp-serve.json` beside the executable, then `ZPP_<Name>` environment variables (`__` for nesting), then command-line options; the file is read once at start (no reload), unknown names in the file are refused, and the host reads no `appsettings.json`. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | `zpp-serve.json`, `ZPP_*` env vars, `ZPP_API_KEY`, `ZPP_CERTIFICATE_PASSWORD`, CLI options; client side `ZPP_SERVER` |
| Rules | [[Limits#BR-010 Server Limits Defaults And Bounds\|BR-010]], [[Security#BR-006 API Key Strength And Requirement\|BR-006]], [[Security#BR-009 Transport Security Of Server\|BR-009]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:16-27:SettingsFilename; src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:409-458:ResolveLimits; src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:502-512:FromEnvironment; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:207-213:CreateEmptyBuilder; src/Zametek.ProjectPlan.CommandLine/Client/ClientSettingsHelper.cs:11:ServerVariable |

### NFR-007 Analyzers And Warnings

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | No project sets `TreatWarningsAsErrors`, `AnalysisLevel` or `EnforceCodeStyleInBuild`; the SDK default analyzers apply; all projects enable nullable reference types; the view-model project suppresses `IKVM0100;IKVM0101`; the CI build runs without `/WarnAsError` because of transitive NU1903 advisories. |
| Where | [[COMPONENTS\|all components]]; build |
| Configurable | fixed in project files |
| Rules | - |
| Source | src/*/*.csproj:4-7:Nullable; src/Zametek.ViewModel.ProjectPlan/Zametek.ViewModel.ProjectPlan.csproj:18:NoWarn; .github/workflows/ci.yml:114-121:Build; makefile:62-63:lint |

### NFR-008 Code Style And Line Endings

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | `.editorconfig` sets UTF-8, LF, 4-space indent (2 for axaml/xaml, project, json and yaml files), trimmed trailing whitespace and final newline; private field prefixes `m_`, `s_` (static), `c_` (const) at severity suggestion; IDE0130 off; `.gitattributes` forces LF for all text files. |
| Where | [[COMPONENTS\|all components]]; repository |
| Configurable | `.editorconfig`, `.gitattributes` |
| Rules | - |
| Source | .editorconfig:1-60:root; .gitattributes:3:eol=lf |

### NFR-009 Format Checks In Hook And CI

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | `dotnet format whitespace`, `style` and `analyzers` with `--verify-no-changes` on `Zametek.ProjectPlan.slnf` run in the pre-commit hook and as three separate CI steps; a failure stops the commit or the CI run. |
| Where | [[COMPONENTS\|all components]]; repository, CI |
| Configurable | `make format`, `make format-check` |
| Rules | - |
| Source | .husky/pre-commit:6-25:dotnet format; .github/workflows/ci.yml:100-112:Check whitespace; makefile:56-60:format |

### NFR-010 Pre-Commit Hook

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | A Husky.Net 0.9.1 pre-commit hook runs the three format checks, a Debug build and all tests (hang timeout 10 min) on the solution filter; the hook is installed automatically by `dotnet tool restore` + `dotnet husky install` before each restore, which cannot fail the build. |
| Where | repository |
| Configurable | `HUSKY=0` skips installation; `git commit --no-verify` skips the hook; `make hooks` installs by hand |
| Rules | - |
| Source | .husky/pre-commit:1-43:pre-commit; .config/dotnet-tools.json:5-10:husky; Directory.Build.targets:15-26:HuskyInstall; makefile:49-51:hooks |

### NFR-011 Test Projects And Frameworks

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | Six test projects (Data, Engine, Graphs.Avalonia, CommandLine, View, ViewModel) use xUnit 2.9.3, Shouldly 4.3.0, Microsoft.NET.Test.Sdk 18.10.1 and coverlet.collector 10.0.1; UI tests run on Avalonia.Headless; plus one manual WinExe TestApp for the graph control. |
| Where | [[CMP-01 Data\|CMP-01 Data]], [[CMP-02 Engine\|CMP-02 Engine]], [[CMP-06 Command Line\|CMP-06 Command Line]], [[CMP-10 View\|CMP-10 View]], [[CMP-11 Graphs Avalonia\|CMP-11 Graphs Avalonia]], [[CMP-12 ViewModel\|CMP-12 ViewModel]]; test |
| Configurable | - |
| Rules | - |
| Source | test/Zametek.Data.ProjectPlan.Tests/Zametek.Data.ProjectPlan.Tests.csproj:104-116:PackageReference; test/Zametek.View.ProjectPlan.Tests/Zametek.View.ProjectPlan.Tests.csproj:13:Avalonia.Headless; test/Zametek.Graphs.Avalonia.Tests/HeadlessSessionFixture.cs:1:HeadlessSessionFixture; test/Zametek.Graphs.Avalonia.TestApp/Zametek.Graphs.Avalonia.TestApp.csproj:3:WinExe; Zametek.ProjectPlan.slnf:17-23:projects |

### NFR-012 Contract Tests For Versions And Docs

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | Tests hold build artefacts to the code: `AppVersionTests` checks the version in assemblies, both MSIX manifests, the MSI, doc examples and the notices; `ThirdPartyNoticesTests` checks that every package `zpp` ships is in `THIRD-PARTY-NOTICES.txt`; `OpenApiContractTests` hold `docs/openapi.yaml` to the server. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; test |
| Configurable | - |
| Rules | - |
| Source | test/Zametek.ProjectPlan.CommandLine.Tests/AppVersionTests.cs:18-71:AppVersionTests; test/Zametek.ProjectPlan.CommandLine.Tests/ThirdPartyNoticesTests.cs:1:ThirdPartyNoticesTests; test/Zametek.ProjectPlan.CommandLine.Tests/Server/OpenApiContractTests.cs:1:OpenApiContractTests; Directory.Build.props:2-9:Version |

### NFR-013 CI Workflow

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | `ci.yml` runs on push and pull request to `develop` and `master` on `ubuntu-24.04` (timeout 60 min, read-only token, PR runs cancel older ones): Spectral lint of the API description, oasdiff breaking-change check against the last release tag, SDK 10.0.404, wasm-tools workload, Maven cache, restore, three format checks, Release build, tests with TRX results, ViewModel tests again in `Pacific/Kiritimati` and `America/Los_Angeles`, upload of results. |
| Where | [[COMPONENTS\|all components]]; CI |
| Configurable | workflow file; `WASM_WORKLOAD=0` at restore |
| Rules | - |
| Source | .github/workflows/ci.yml:3-24:on; .github/workflows/ci.yml:30-64:Lint the API description; .github/workflows/ci.yml:66-98:Setup .NET; .github/workflows/ci.yml:123-152:Run tests |

### NFR-014 API Description Lint

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | `docs/openapi.yaml` is linted with Spectral 6.15.0 using `spectral:oas` plus project rules (lower-case paths, lowerCamelCase properties) at fail severity warn, and compared with oasdiff 1.34.1 (checksum-pinned) to the newest `vX.Y.Z` tag, failing on breaking changes. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; CI |
| Configurable | `.spectral.yaml`; `make lint-api` |
| Rules | - |
| Source | .spectral.yaml:1-30:rules; .github/workflows/ci.yml:30-64:oasdiff; makefile:65-66:lint-api |

### NFR-015 Branch Flow And Action Pinning

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | Pull requests to `master` must come from `develop` (workflow fails otherwise); every action is pinned to a full commit SHA and Dependabot proposes weekly updates of GitHub Actions against `develop`. |
| Where | repository; CI |
| Configurable | workflow files |
| Rules | - |
| Source | .github/workflows/enforce-master-source.yml:3-27:check-source-branch; .github/dependabot.yml:1-10:updates; .github/workflows/ci.yml:28:actions/checkout |

### NFR-016 Package Sources And Local Library Override

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | NuGet restores from nuget.org only, with source mapping `*` to nuget.org; an untracked `Zametek.Maths.Graphs.local.targets` lets one machine build against the library source, and the MSI build and `build-msix.ps1` refuse to run while that file exists. |
| Where | [[COMPONENTS\|all components]]; build |
| Configurable | `nuget.config`; presence of `Zametek.Maths.Graphs.local.targets` |
| Rules | - |
| Source | nuget.config:9-19:packageSources; Directory.Build.targets:73-74:Import; pkg/Zametek.ProjectPlan.MsiPackager/Zametek.ProjectPlan.MsiPackager.wixproj:42-48:CheckTheInstallerInputs; build-msix.ps1:39-44:localLibraryTargets |

### NFR-017 Single Version Source And Symbols

| Field | Value |
|---|---|
| Quality | maintainability |
| Fact | `Directory.Build.props` holds the version (`0.11.0-rc.1`, no commit hash in informational version); Release builds embed portable PDBs, use `/_/` source paths (except test projects) and drop package `.pdb` files from non-browser publishes. |
| Where | [[COMPONENTS\|all components]]; build |
| Configurable | `VersionPrefix`, `VersionSuffix` |
| Rules | - |
| Source | Directory.Build.props:11-17:VersionPrefix; Directory.Build.props:28-48:DebugType; Directory.Build.targets:82-88:RemoveSymbolFilesFromThePublish |

## Portability

### NFR-018 Target Frameworks

| Field | Value |
|---|---|
| Quality | portability |
| Fact | All libraries, the desktop app, the CLI and the tests target `net10.0`; the web app targets `net10.0-browser` with the `Microsoft.NET.Sdk.WebAssembly` SDK. |
| Where | [[COMPONENTS\|all components]] |
| Configurable | fixed in project files |
| Rules | - |
| Source | src/Zametek.Common.ProjectPlan/Zametek.Common.ProjectPlan.csproj:4:TargetFramework; src/Zametek.ProjectPlan.Desktop/Zametek.ProjectPlan.Desktop.csproj:4:TargetFramework; src/Zametek.ProjectPlan.CommandLine/Zametek.ProjectPlan.CommandLine.csproj:5:TargetFramework; src/Zametek.ProjectPlan.Browser/Zametek.ProjectPlan.Browser.csproj:1-4:TargetFramework |

- Doc note: docs/BUILDING.md:5 says each project uses `net10.0`; the browser project uses `net10.0-browser`.

### NFR-019 SDK Pinning

| Field | Value |
|---|---|
| Quality | portability |
| Fact | `global.json` requires SDK 10.0.100 with `rollForward: latestFeature` (stays on .NET 10, because the .NET 11 MSBuild breaks IKVM.Maven.Sdk tasks, MSB4217); CI and release install SDK 10.0.404. |
| Where | build |
| Configurable | `global.json`; `dotnet-version` in workflows |
| Rules | - |
| Source | global.json:2-5:sdk; .github/workflows/ci.yml:66-73:Setup .NET; .github/workflows/release.yml:124-128:Setup .NET |

### NFR-020 Operating Systems And Architectures

| Field | Value |
|---|---|
| Quality | portability |
| Fact | Desktop and CLI are released self-contained for win-x64, win-x86, win-arm64, linux-x64, linux-arm64, osx-x64 and osx-arm64; the solution has platforms Any CPU, ARM64, x64, x86; `PlatformTarget` is not set, so the RID decides the architecture. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-06 Command Line\|CMP-06 Command Line]] |
| Configurable | `make ... OS=win\|linux\|osx ARCH=x64\|x86\|arm64` (default win, x64) |
| Rules | - |
| Source | .github/workflows/release.yml:112-118:build-windows; .github/workflows/release.yml:170-176:build-linux; .github/workflows/release.yml:224-230:build-macos; Zametek.ProjectPlan.slnx:2-7:Configurations; src/Zametek.ProjectPlan.Desktop/Zametek.ProjectPlan.Desktop.csproj:28-34:PlatformTarget; makefile:4-7:ARCH |

### NFR-021 Self-Contained Single-File Publish

| Field | Value |
|---|---|
| Quality | portability |
| Fact | Release publishes are self-contained single files (`projectplandotnet`, `zpp`) that self-extract all content, so the IKVM OpenJDK image of MPXJ lies on disk; `SelfContained`/`PublishSingleFile` are passed on the command line only; `THIRD-PARTY-NOTICES.txt` sits next to the executable. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-06 Command Line\|CMP-06 Command Line]], [[CMP-12 ViewModel\|CMP-12 ViewModel]] |
| Configurable | publish command line (`make publish-desktop`, `make publish-cli`) |
| Rules | - |
| Source | src/Zametek.ProjectPlan.Desktop/Zametek.ProjectPlan.Desktop.csproj:11-27:IncludeAllContentForSelfExtract; src/Zametek.ProjectPlan.CommandLine/Zametek.ProjectPlan.CommandLine.csproj:8-20:IncludeAllContentForSelfExtract; src/Zametek.ProjectPlan.Desktop/Zametek.ProjectPlan.Desktop.csproj:64:THIRD-PARTY-NOTICES.txt; makefile:34-38:publish-desktop; .github/workflows/release.yml:135-145:Publish Desktop |

### NFR-022 Linux Native Dependencies

| Field | Value |
|---|---|
| Quality | portability |
| Fact | Graphics libraries reference `SkiaSharp.NativeAssets.Linux.NoDependencies` 3.119.4 so Skia runs on Linux without system Skia; Svg.Skia is held at 5.1.1 to stay on SkiaSharp 3; the desktop app on Linux/WSL may need fontconfig, freetype, libICE, libSM, GTK3. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-11 Graphs Avalonia\|CMP-11 Graphs Avalonia]], [[CMP-12 ViewModel\|CMP-12 ViewModel]]; desktop, CLI |
| Configurable | - |
| Rules | - |
| Source | src/Zametek.Graphs.Avalonia/Zametek.Graphs.Avalonia.csproj:25-30:SkiaSharp.NativeAssets.Linux.NoDependencies; src/Zametek.ViewModel.ProjectPlan/Zametek.ViewModel.ProjectPlan.csproj:48:SkiaSharp.NativeAssets.Linux.NoDependencies; docs/BUILDING.md:192-204:Linux and WSL |

### NFR-023 WebAssembly Head

| Field | Value |
|---|---|
| Quality | portability |
| Fact | The web app is an Avalonia WebAssembly app needing the `wasm-tools` workload (restored automatically for `-browser` targets, failure ignored); publish gives a static AppBundle site; rendering tries WebGL2, WebGL1, then Software2D; a service worker is registered for saving on browsers without File System Access API; MS Project import is replaced by an unavailable importer. |
| Where | [[CMP-05 Browser\|CMP-05 Browser]] |
| Configurable | `WASM_WORKLOAD=0` skips the auto restore; `make workloads`, `make publish-browser`, `make run-browser` |
| Rules | - |
| Source | src/Zametek.ProjectPlan.Browser/Zametek.ProjectPlan.Browser.csproj:1-31:WasmAllowUndefinedSymbols; Directory.Build.targets:50-63:WasmWorkloadRestore; src/Zametek.ProjectPlan.Browser/Program.cs:21-47:StartBrowserAppAsync; src/Zametek.ProjectPlan.Browser/BrowserPlatformModule.cs:30:IMicrosoftProjectFileImporter; src/Zametek.ProjectPlan.Browser/UnavailableMicrosoftProjectFileImporter.cs:23:UnavailableMicrosoftProjectFileImporter; makefile:40-44:publish-browser |

### NFR-024 Browser Settings Not Persisted

| Field | Value |
|---|---|
| Quality | portability |
| Fact | The web app keeps settings in memory only; they do not survive a page reload. |
| Where | [[CMP-05 Browser\|CMP-05 Browser]] |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ProjectPlan.Browser/BrowserSettingService.cs:14-23:BrowserSettingService |

### NFR-025 Platform-Specific Paths And Sockets

| Field | Value |
|---|---|
| Quality | portability |
| Fact | Desktop settings, logs and recovery copies live under `HOME/.zametek/projectplan.net` (fallback `APPDATA/Zametek/projectplan.net`, then the app folder); the server's Unix socket code branches on `OperatingSystem.IsWindows()`; `zpp-serve.json` is read beside the process path, or the app base directory under `dotnet`. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-06 Command Line\|CMP-06 Command Line]] |
| Configurable | env vars `HOME`, `APPDATA` |
| Rules | - |
| Source | src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingFileHelper.cs:18-105:ProductSettingsFolderLocation; src/Zametek.ProjectPlan.CommandLine/Sockets/UnixSocketFileHelper.cs:120-135:IsWindows; src/Zametek.ProjectPlan.CommandLine/Sockets/UnixSocketHelper.cs:31:ReadPath; src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:137-143:GetSettingsDirectory |

### NFR-026 Release Workflow

| Field | Value |
|---|---|
| Quality | portability |
| Fact | A tag `vX.Y.Z[-pre]` triggers `release.yml`: SemVer check, check that a `ci.yml` run passed for the commit, matrix builds on windows-2025, ubuntu-24.04 and macos-26, zip (Windows) or tar.gz (Linux/macOS) per app and RID, `SHA256SUMS.txt`, then a draft GitHub release made public after all uploads (pre-release if the tag has a hyphen); no Maven cache in release builds. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-06 Command Line\|CMP-06 Command Line]]; release |
| Configurable | tag name |
| Rules | - |
| Source | .github/workflows/release.yml:3-35:check-tag; .github/workflows/release.yml:49-106:check-ci; .github/workflows/release.yml:108-276:build-windows; .github/workflows/release.yml:278-409:create-release |

### NFR-027 MSI Installer

| Field | Value |
|---|---|
| Quality | portability |
| Fact | A WiX 5 project builds an x64-only MSI `projectplandotnet.<Version>.installer.x64.msi` from the win-x64 publish with Desktop and CLI features, embedded cab and major upgrade allowing same version; the build stops if the platform is not x64, the publish is missing or older than the source; CI does not build it. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-06 Command Line\|CMP-06 Command Line]]; Windows |
| Configurable | `VersionPrefix`/`Version` from `Directory.Build.props` |
| Rules | - |
| Source | pkg/Zametek.ProjectPlan.MsiPackager/Zametek.ProjectPlan.MsiPackager.wixproj:1-83:CheckTheInstallerInputs; pkg/Zametek.ProjectPlan.MsiPackager/Package.wxs:14-43:Package; Zametek.ProjectPlan.slnx:12-15:MsiPackager |

### NFR-028 MSIX Packages

| Field | Value |
|---|---|
| Quality | portability |
| Fact | Two Windows Application Packaging projects make `.msixbundle` files for x86, x64 and arm64 (Windows 10 19041 minimum, target 22621, desktop min 14393 in manifest, `runFullTrust`, app execution aliases); `build-msix.ps1` needs Visual Studio MSBuild via vswhere, sets `RuntimeIdentifiers=win-x64;win-x86;win-arm64`, forces restore and fails when no new bundle is written; unsigned by default; CI does not build them. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-06 Command Line\|CMP-06 Command Line]]; Windows |
| Configurable | `build-msix.ps1 -Target Desktop\|CommandLine\|Both -Configuration -BundlePlatforms (x86\|x64\|arm64) -BuildMode SideloadOnly\|StoreUpload -Platform -Sign -Clean` |
| Rules | - |
| Source | build-msix.ps1:1-168:msbuildArgs; pkg/Zametek.ProjectPlan.Desktop.WapPackager/Zametek.ProjectPlan.Desktop.WapPackager.wapproj:54-66:TargetPlatformMinVersion; pkg/Zametek.ProjectPlan.Desktop.WapPackager/Package.appxmanifest:11-72:Identity; pkg/Zametek.ProjectPlan.CommandLine.WapPackager/Package.appxmanifest:11-63:Identity |

### NFR-029 No Container Image

| Field | Value |
|---|---|
| Quality | portability |
| Fact | The repository has no Dockerfile or container build; `zpp serve` ships only inside the CLI archives and installers. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]] |
| Configurable | - |
| Rules | - |
| Source | git ls-files (no Dockerfile/.dockerignore outside .opencode); .github/workflows/release.yml:141-145:Publish CLI |

## Compatibility

### NFR-086 Project File Versions

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | .zpp is versioned JSON; reader accepts 16 versions (0.1.0 original, v0.1.0..v0.6.2) and upgrades stepwise; save always writes ProjectLatest v0.6.2; unknown version refused with "unknown version '{0}'". |
| Where | [[CMP-01 Data\|CMP-01 Data]], [[CMP-12 ViewModel\|CMP-12 ViewModel]]; desktop, CLI, server |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.Data.ProjectPlan/Versions.cs:22:ProjectLatest; src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileOpen.cs:44:OpenProjectFileAsync; src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileOpen.cs:161; src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileSave.cs:27; src/Zametek.Resource.ProjectPlan/Messages.resx:504:Message_UnknownProjectFileVersion |

- Doc note: -

### NFR-087 Legacy Time Zone Read

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | files before v0.3.0 hold times without UTC offset and are read in the local time zone; null members keep model defaults. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]]; desktop, CLI |
| Configurable | fixed in code |
| Rules | [[State#BR-038 Today Is A Local Date\|BR-038]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileOpen.cs:50; src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileOpen.cs:17:s_ReadSettings |

- Doc note: -

### NFR-088 App Settings Versions

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | settings file versions v0.3.0, v0.4.1, v0.4.4, v0.6.0, v0.6.1 upgraded; latest v0.6.1; unknown version gives defaults; unreadable file renamed to .bad. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]]; desktop |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.Data.ProjectPlan/Versions.cs:23:AppSettingsLatest; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:73; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:113:SetAside |

- Doc note: -

### NFR-089 Project File Schema

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | docs/zpp.schema.json (JSON Schema 2020-12) describes v0.6.2; served at /v1/schemas/project without key; test holds schema equal to latest classes. |
| Where | [[CMP-01 Data\|CMP-01 Data]], [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | fixed (embedded resource) |
| Rules | [[Security#BR-007 API Key Check On Requests\|BR-007]] |
| Source | docs/zpp.schema.json:2; src/Zametek.ProjectPlan.CommandLine/Zametek.ProjectPlan.CommandLine.csproj:54; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:230:GetProjectSchemaAsync; test/Zametek.Data.ProjectPlan.Tests/ProjectFileSchemaTests.cs:57 |

- Doc note: -

### NFR-090 API Path Versioning

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | all API operations under /v1 (one version for whole API); health probes outside /v1; OpenAPI info.version 1.0.0. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:42:ApiPath; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:316:BuildApp; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:373; docs/openapi.yaml:39 |

- Doc note: -

### NFR-091 OpenAPI Contract

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | docs/openapi.yaml (OpenAPI 3.1.0) embedded and served at /v1/openapi as application/openapi+yaml or YAML with ETag; contract tests hold routes, responses, schemas, security to the server. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | fixed (embedded resource) |
| Rules | - |
| Source | docs/openapi.yaml:1; src/Zametek.ProjectPlan.CommandLine/Zametek.ProjectPlan.CommandLine.csproj:52; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:62:DescriptionMediaType; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:209:GetDescriptionAsync; test/Zametek.ProjectPlan.CommandLine.Tests/Server/OpenApiContractTests.cs:118 |

- Doc note: -

### NFR-092 Breaking Change Gate

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | CI lints openapi.yaml with Spectral (naming, problem+json, Request-Id, Retry-After, WWW-Authenticate rules) and fails on oasdiff breaking changes vs. newest vX.Y.Z release tag. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; build |
| Configurable | .spectral.yaml; OASDIFF_VERSION 1.34.1 |
| Rules | - |
| Source | .github/workflows/ci.yml:34; .github/workflows/ci.yml:64; .spectral.yaml:6:extends |

- Doc note: docs/API.md:880 describes same rule.

### NFR-093 Tolerant Client Strict Server

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | server reads/writes JSON strictly (unmapped members disallowed); client skips unknown members so newer server answers still read; enums by name, ISO 8601 durations, camelCase. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; CLI, server |
| Configurable | fixed in code |
| Rules | - |
| Source | src/Zametek.ProjectPlan.CommandLine/Json/JobJsonHelper.cs:17:ServerOptions; src/Zametek.ProjectPlan.CommandLine/Json/JobJsonHelper.cs:22:ClientOptions; src/Zametek.ProjectPlan.CommandLine/Json/JobJsonHelper.cs:36 |

- Doc note: -

### NFR-094 Content Negotiation

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | compile answers JSON or application/zip by Accept; errors always application/problem+json; brotli/gzip compression; OPTIONS lists methods and Accept-Post. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server |
| Configurable | Accept header per request |
| Rules | - |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:225:AddResponseCompression; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:346; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:250:GetOptionsAsync; .spectral.yaml:58:zpp-problem-media-type |

- Doc note: -

### NFR-095 Version Introspection

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | GET /v1/info returns app version, culture, IANA time zone, limits; single app version in Directory.Build.props (0.11.0-rc.1) checked against manifests and docs by AppVersionTests. |
| Where | [[CMP-06 Command Line\|CMP-06 Command Line]]; server, build |
| Configurable | VersionPrefix / VersionSuffix |
| Rules | [[Limits#BR-010 Server Limits Defaults And Bounds\|BR-010]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Responses/InfoResponse.cs:5:InfoResponse; Directory.Build.props:12:VersionPrefix; test/Zametek.ProjectPlan.CommandLine.Tests/AppVersionTests.cs:1 |

- Doc note: -

### NFR-096 Interoperability Import Formats

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | import of Microsoft Project .mpp and .xml (MPXJ UniversalProjectReader, content-detected) and Excel .xlsx; extensions case-insensitive; server imports .xlsx only. |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-06 Command Line\|CMP-06 Command Line]]; desktop, CLI, server |
| Configurable | fixed in code |
| Rules | [[Limits#BR-098 Workbook Size Limits\|BR-098]] |
| Source | src/Zametek.Common.ProjectPlan/Other/ProjectScenarioImportFormat.cs:6; src/Zametek.ViewModel.ProjectPlan/Files/FileFormatHelper.cs:28; src/Zametek.ViewModel.ProjectPlan/Files/MicrosoftProjectFileImporter.cs:156; src/Zametek.ViewModel.ProjectPlan/Zametek.ViewModel.ProjectPlan.csproj:45:MPXJ.Net |

- Doc note: -

### NFR-097 Interoperability Export Formats

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | export .xlsx scenario; charts as jpeg/png/bmp/webp/svg/pdf; graphs as jpeg/png/pdf/svg/GraphML/GraphViz .dot; schedule/simulation CSV (comma, RFC-style quoting, invariant culture). |
| Where | [[CMP-12 ViewModel\|CMP-12 ViewModel]], [[CMP-11 Graphs Avalonia\|CMP-11 Graphs Avalonia]]; desktop, CLI |
| Configurable | chosen by file extension |
| Rules | - |
| Source | src/Zametek.Common.ProjectPlan/Other/ProjectScenarioExportFormat.cs:5; src/Zametek.Common.ProjectPlan/Other/ChartImageFormat.cs:5; src/Zametek.Common.ProjectPlan/Other/GraphExportFormat.cs:6; src/Zametek.Graphs.Avalonia/Export/GraphFileExtensions.cs:20:GetFileFormat; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/CsvText.cs:10; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/CsvText.cs:16 |

- Doc note: -

### NFR-098 Windows Package Compatibility

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | MSIX targets Windows.Desktop min 10.0.14393.0 (TargetPlatformMinVersion 10.0.19041.0), bundle x86\|x64\|arm64; MSI MajorUpgrade with same-version upgrades, downgrade refused. |
| Where | [[CMP-04 Desktop\|CMP-04 Desktop]], [[CMP-06 Command Line\|CMP-06 Command Line]]; Windows packages |
| Configurable | build-msix.ps1 -BundlePlatforms |
| Rules | - |
| Source | pkg/Zametek.ProjectPlan.Desktop.WapPackager/Package.appxmanifest:24; pkg/Zametek.ProjectPlan.Desktop.WapPackager/Zametek.ProjectPlan.Desktop.WapPackager.wapproj:55; pkg/Zametek.ProjectPlan.Desktop.WapPackager/Zametek.ProjectPlan.Desktop.WapPackager.wapproj:64; pkg/Zametek.ProjectPlan.MsiPackager/Package.wxs:22 |

- Doc note: -

### NFR-101 Portfolio Extension Reserved But Unused

| Field | Value |
|---|---|
| Quality | compatibility |
| Fact | A portfolio file type `.zppx` is defined only as resource strings (extension, pattern, type name); no code reads or writes it, so no `.zppx` format exists. |
| Where | [[CMP-09 Resource\|CMP-09 Resource]]; UI |
| Configurable | - |
| Rules | - |
| Source | src/Zametek.Resource.ProjectPlan/Filters.resx:240-256:Filter_PortfolioFileExtension |
