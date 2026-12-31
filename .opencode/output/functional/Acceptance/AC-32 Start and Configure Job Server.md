# AC-32 Start and Configure Job Server

Acceptance criteria of [[UC32 Start and Configure Job Server|UC32]]. Overview: [[ACCEPTANCE]].

## AC-32.01 Default settings

| Field | Value |
|---|---|
| Kind | main |
| Given | zpp serve with no options, no zpp-serve.json, no ZPP_* variables |
| When | settings are resolved |
| Then | listen http://localhost:9770; no key, certificate, culture; MaxJobs = CPU count, MaxQueue = 2 x CPU, MaxConnections = max(100, 4 x CPU + 10), MaxUploadMegabytes 50, MaxChart 5000 x 5000, MaxSimulationIterations 100000, JobTimeoutSeconds 120, MaxCompileTimeoutMilliseconds 60000 |
| Rules | [[Limits#BR-010 Server Limits Defaults And Bounds\|BR-010]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:54:Resolve_Given_Nothing_Then_TheDefaults |
| Channel | server |

## AC-32.02 Serve until stopped

| Field | Value |
|---|---|
| Kind | main |
| Given | zpp serve --listen unix:<socket> (also with a stale socket file left by a killed server) |
| When | server starts, then the stop token fires |
| Then | /health/live answers; stale socket removed; exit 0; no console output |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerTests.cs:172:RunAsync_Given_OptionsItCanRunWith_Then_ServesUntilStopped; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerTests.cs:192:RunAsync_Given_ASocketLeftBehindByAServerThatWasKilled_Then_RemovesItAndServes |
| Channel | server |

## AC-32.03 Ready after warm-up

| Field | Value |
|---|---|
| Kind | main |
| Given | server started with warm-up on the sample plan |
| When | client polls GET /health/ready |
| Then | 503 until warm-up jobs ran, then 200; WarmUpService.IsReady false before, true after |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerTests.cs:579:Health_Given_AServerThatWarmsUp_Then_ReadyOnceItHas; test/Zametek.ProjectPlan.CommandLine.Tests/Server/WarmUpServiceTests.cs:62:ExecuteAsync_Then_ReadyOnceTheJobsHaveRun |
| Channel | server |

## AC-32.04 Warm-up fails, server never ready

| Field | Value |
|---|---|
| Kind | edge |
| Given | warm-up job fails |
| When | client asks /health/ready |
| Then | /health/live 200, /health/ready 503 stays; server keeps serving jobs |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsTests.cs:732:Health_Given_AServerThatDoesNotWarmUp_Then_LiveButNeverReady (server without successful warm-up; a failing warm-up job itself is not tested) |
| Channel | server |

## AC-32.05 Limit precedence file < env < option

| Field | Value |
|---|---|
| Kind | alternative |
| Given | zpp-serve.json {MaxJobs 2, MaxQueue 3, JobTimeoutSeconds 7}; ZPP_MaxJobs=4, ZPP_MAXQUEUE=5, OTHER_MaxUploadMegabytes=1; --max-jobs 6 |
| When | settings are resolved |
| Then | MaxJobs 6, MaxQueue 5, JobTimeoutSeconds 7, MaxUploadMegabytes 50; --max-jobs 3 alone gives MaxQueue 6; MaxConnections default 100 (4 jobs), 146 (34 jobs), 218 (4 jobs + 200 queue) |
| Rules | [[Limits#BR-010 Server Limits Defaults And Bounds\|BR-010]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:169:Resolve_Given_LimitsInEachPlace_Then_OptionsBeatTheEnvironmentWhichBeatsTheFile; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:188:Resolve_Given_MaxJobsAlone_Then_TwiceAsManyMayWait; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:205:Resolve_Given_NoLimitOfTheConnections_Then_100OrMoreThanTheJobsThatRunAndWait |
| Channel | server |

## AC-32.06 Limit out of range

| Field | Value |
|---|---|
| Kind | error |
| Given | MaxJobs 0, MaxQueue -1, any other limit 0; MaxSimulationIterations 1000001; JobTimeoutSeconds > 4294967; MaxConnections 12 with 4 jobs + 8 queue; unknown key in zpp-serve.json |
| When | settings are resolved |
| Then | UsageException (exit 2) Message_ServeLimitTooLow / Message_ServeLimitTooHigh / Message_ServeConnectionsNotAboveJobs naming limit and option |
| Rules | [[Limits#BR-010 Server Limits Defaults And Bounds\|BR-010]], [[Validations#BR-002 Strict CLI Argument Parsing\|BR-002]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:269:Resolve_Given_ALimitTooLow_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:288:Resolve_Given_MoreIterationsThanTheLibraryRuns_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:312:Resolve_Given_ATimeOfAJobLongerThanATimerWaits_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:227:Resolve_Given_ConnectionsNotAboveTheJobsThatRunAndWait_Then_UsageExceptionNamingTheThree; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:338:Resolve_Given_ASettingsFileWithANameThatIsNotALimit_Then_UsageExceptionNamingIt; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerTests.cs:64:RunAsync_Given_ALimitItCannotRunWith_Then_UsageErrorSayingWhy |
| Channel | server |

## AC-32.07 API key required and too short

| Field | Value |
|---|---|
| Kind | error |
| Given | --listen http://0.0.0.0:9770 without key; or key file with 31 characters; or empty key file |
| When | zpp serve starts |
| Then | exit 2; Message_ServeNeedsApiKey (names ZPP_API_KEY, --api-key-file) / Message_ServeApiKeyTooShort (32); nothing listens. Key from env is trimmed; --api-key-file wins over env |
| Rules | [[Security#BR-006 API Key Strength And Requirement\|BR-006]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:486:Resolve_Given_AnAddressOtherMachinesCanReachWithoutAKey_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerStartTests.cs:120:Run_Given_AKeyThatIsTooShort_Then_UsageErrorAndNothingListens; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:536:Resolve_Given_AnEmptyKeyFile_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:499:Resolve_Given_ThatAddressAndAKeyInTheEnvironment_Then_TheKey; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:512:Resolve_Given_AKeyFile_Then_ItsKeyRatherThanTheEnvironments |
| Channel | server |

## AC-32.08 Transport security (plain http, certificate)

| Field | Value |
|---|---|
| Kind | error |
| Given | key set; --listen http://0.0.0.0:<port> (or *, [::], 192.168.1.10) |
| When | zpp serve starts |
| Then | without --behind-tls-proxy exit 2 Message_ServePlainHttpBeyondThisMachine, nothing listens; with it the server listens and logs one WRN "the proxy in front of it must end TLS"; http://127.0.0.1 listens without warning. https without --certificate, --certificate without https, --certificate-key without --certificate -> exit 2 (Message_ServeHttpsNeedsCertificate / Message_ServeCertificateNeedsHttps / Message_OptionRequiredWithOption); https with certificate is served and sends the intermediate |
| Rules | [[Security#BR-009 Transport Security Of Server\|BR-009]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerStartTests.cs:94:Run_Given_PlainHttpThatOtherMachinesCanReachAndNoProxy_Then_UsageErrorAndNothingListens; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerStartTests.cs:144:Run_Given_PlainHttpBehindATlsProxy_Then_ListensAndWarnsOnceThatTheProxyMustEndTls; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerStartTests.cs:171:Run_Given_PlainHttpOnThisMachine_Then_ListensWithoutAWarning; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:611:Resolve_Given_PlainHttpThatOtherMachinesCanReach_Then_UsageExceptionUnlessAProxyEndsTls; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:653:Resolve_Given_BehindATlsProxyAndNothingBeyondThisMachine_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:663:Resolve_Given_PlainHttpBesideHttpsBeyondThisMachine_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:732:Resolve_Given_HttpsWithoutACertificate_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:744:Resolve_Given_ACertificateWithoutHttps_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ServeSettingsHelperTests.cs:753:Resolve_Given_ACertificateKeyWithoutACertificate_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerTests.cs:680:Request_Given_Https_Then_ServedWithTheCertificate; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerCertificateChainTests.cs:29:Request_Given_ACertificateWithAnIntermediate_Then_TheServerSendsTheIntermediate |
| Channel | server |

## AC-32.09 Listener cannot open

| Field | Value |
|---|---|
| Kind | error |
| Given | another server listens on the socket; socket folder missing; a regular file at socket path |
| When | zpp serve --listen unix:<path> |
| Then | in use -> exit 1 Message_ServeUnixSocketInUse, socket kept; folder missing / file there -> exit 2, file left alone |
| Rules | [[Security#BR-009 Transport Security Of Server\|BR-009]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerTests.cs:215:RunAsync_Given_ASocketAServerListensOn_Then_FailureSayingSo; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerTests.cs:240:RunAsync_Given_AFolderForTheSocketThatIsNotThere_Then_UsageErrorSayingSo; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerTests.cs:256:RunAsync_Given_AFileWhereTheSocketIs_Then_UsageErrorSayingSoAndTheFileIsLeftAlone |
| Channel | server |

## AC-32.10 Running jobs finish on shutdown

| Field | Value |
|---|---|
| Kind | edge |
| Given | a job runs when Ctrl+C / SIGTERM arrives |
| When | server stops |
| Then | job may finish within JobTimeoutSeconds, then exit 0 |
| Rules | [[Limits#BR-012 Job Timeout\|BR-012]] |
| Evidence | no test |
| Channel | server |
