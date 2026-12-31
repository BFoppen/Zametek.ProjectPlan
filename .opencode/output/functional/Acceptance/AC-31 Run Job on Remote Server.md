# AC-31 Run Job on Remote Server

Acceptance criteria of [[UC31 Run Job on Remote Server|UC31]]. Overview: [[ACCEPTANCE]].

## AC-31.01 Remote job gives same files as local run

| Field | Value |
|---|---|
| Kind | main |
| Given | zpp serve running; plan sample.zpp; options -o, -x, --metrics-format json, all chart directories/formats/sizes |
| When | zpp runs the same command with --server <address> |
| Then | console output, exit code and every output file match a local run byte for byte |
| Rules | [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientParityTests.cs:106:Run_Given_EveryOutputInRasterFormats_Then_DoesWhatZppDoesHere; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientParityTests.cs:125:Run_Given_EveryOutputInVectorAndDataFormats_Then_DoesWhatZppDoesHere; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientParityTests.cs:142:Run_Given_ARunOfTheSimulationAndAllItsOutputs_Then_DoesWhatZppDoesHere |
| Channel | CLI |

## AC-31.02 Server channel selection

| Field | Value |
|---|---|
| Kind | alternative |
| Given | ZPP_SERVER=<address> and no --server; or --server unix:<path>; or --local with ZPP_SERVER set (nothing listens there); or blank ZPP_SERVER |
| When | zpp -i plan runs |
| Then | ZPP_SERVER / socket -> job runs there, same result as local; --server beats ZPP_SERVER; --local or blank ZPP_SERVER -> runs locally, exit 0 |
| Rules | [[Constraints#BR-004 Client Mode Option Rules\|BR-004]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientParityTests.cs:442:Run_Given_TheServerInTheEnvironment_Then_DoesWhatZppDoesHere; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientParityTests.cs:423:Run_Given_AServerOnAUnixDomainSocket_Then_DoesWhatZppDoesHere; test/Zametek.ProjectPlan.CommandLine.Tests/Client/ClientSettingsHelperTests.cs:48:Resolve_Given_AServerAndOneInTheEnvironment_Then_TheOptionsServer; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:1035:Run_Given_LocalAndTheServerInTheEnvironment_Then_RunsHere; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:1047:Run_Given_ABlankServerInTheEnvironment_Then_RunsHere |
| Channel | CLI |

## AC-31.03 Invalid client settings refused before sending

| Field | Value |
|---|---|
| Kind | error |
| Given | --server with --local; --api-key-file / --allow-key-over-http / --server-timeout without server; --server-timeout -1; empty key file; server not http(s)/unix:; or ZPP_API_KEY with --server http://zpp.example.com:9770 (also 10.0.0.5, [2001:db8::1]) |
| When | zpp runs |
| Then | usage error, exit 2, nothing sent; key over plain http gives Message_ServerKeyOverPlainHttp naming --allow-key-over-http; with that option, localhost, https or unix: the key is used |
| Rules | [[Validations#BR-002 Strict CLI Argument Parsing\|BR-002]], [[Constraints#BR-004 Client Mode Option Rules\|BR-004]], [[Security#BR-005 API Key Not Over Plain HTTP\|BR-005]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:1066:Run_Given_ServerAndLocal_Then_UsageError; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:1075:Run_Given_AnApiKeyFileAndNoServer_Then_UsageError; test/Zametek.ProjectPlan.CommandLine.Tests/Client/ClientSettingsHelperTests.cs:224:Resolve_Given_ANegativeServerTimeout_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Client/ClientSettingsHelperTests.cs:240:Resolve_Given_AnEmptyKeyFile_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:1094:Run_Given_AServerThatIsNotOne_Then_UsageErrorNamingIt; test/Zametek.ProjectPlan.CommandLine.Tests/Client/ClientSettingsHelperTests.cs:155:Resolve_Given_AKeyAndPlainHttpToAnotherComputer_Then_UsageException; test/Zametek.ProjectPlan.CommandLine.Tests/Client/ClientSettingsHelperTests.cs:167:Resolve_Given_AKeyAndThisComputerOrHttpsOrASocket_Then_TheKey; test/Zametek.ProjectPlan.CommandLine.Tests/Client/ClientSettingsHelperTests.cs:174:Resolve_Given_AKeyAndPlainHttpToAnotherComputerAndTheOptionThatAllowsIt_Then_TheKey |
| Channel | CLI |

## AC-31.04 MS Project import cannot go to server

| Field | Value |
|---|---|
| Kind | error |
| Given | -m plan.mpp or plan.xml with --server, or with ZPP_SERVER set |
| When | zpp runs |
| Then | exit 2; Message_ServerCannotImport (names --server) or Message_ServerFromEnvironmentCannotImport (names ZPP_SERVER and --local); a .xlsx import is allowed |
| Rules | [[Constraints#BR-004 Client Mode Option Rules\|BR-004]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:1011:Run_Given_AnMsProjectImportAndAServer_Then_UsageErrorSayingToRunItHere; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:1020:Run_Given_AnMsProjectImportAndTheServerInTheEnvironment_Then_UsageErrorSayingToUseLocal; test/Zametek.ProjectPlan.CommandLine.Tests/Client/ClientSettingsHelperTests.cs:281:Resolve_Given_AWorkbookImportAndAServer_Then_RunsThere |
| Channel | CLI |

## AC-31.05 Server refuses request

| Field | Value |
|---|---|
| Kind | error |
| Given | server needs key and client sends none or "not-the-key"; or server MaxChartWidth 300 with --gantt-size 800:600; MaxUploadMegabytes 1 with 2 MiB plan; MaxSimulationIterations 100 with 101 iterations |
| When | zpp -i plan --server <address> |
| Then | exit 5; Message_ServerNeedsApiKey (names ZPP_API_KEY, --api-key-file) / Message_ServerRefusedApiKey; 401 on v1/info adds no extra warning; limit errors name #/options/outputs/ganttChart/width, Message_ServeRequestTooLarge or #/options/runSimulation; no file written. Held result with 101 iterations still draws (exit 0) |
| Rules | [[Security#BR-007 API Key Check On Requests\|BR-007]], [[Limits#BR-013 Upload And Options Size Limits\|BR-013]], [[Validations#BR-014 Compile Request Validation\|BR-014]], [[Limits#BR-125 Simulation Iterations Range\|BR-125]], [[Derivations#BR-017 Server Problem Kind To Exit Code\|BR-017]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:259:Run_Given_AServerThatNeedsAKeyAndNone_Then_ServerFailureSayingWhereItGoes; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:275:Run_Given_AServerThatNeedsAKeyAndTheWrongOne_Then_ServerFailureSayingSo; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:653:Run_Given_AServerThatWantsItsKeyForItsLimits_Then_OnlyTheRefusalOfTheJobIsSaid; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:312:Run_Given_AChartBeyondTheServersLimits_Then_ServerFailureWithTheServersReasonAndWhereItIs; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:328:Run_Given_APlanLargerThanTheServerTakes_Then_ServerFailureWithTheServersReason; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientParityTests.cs:282:Run_Given_MoreIterationsThanTheServerRuns_Then_ServerFailureWithTheReason |
| Channel | CLI |

## AC-31.06 Busy server: retry, then give up

| Field | Value |
|---|---|
| Kind | alternative |
| Given | server answers 503 Retry-After 1 twice then 200; or stays busy (MaxJobs 1, MaxQueue 0, slot held) with client wait limit 1 s (2 min in production) |
| When | zpp runs the job |
| Then | retry case: 3 identical requests in one trace, waits ~1 s then ~2 s (total > 2.9 s), exit 0. Back-off min 1 s, 5 s when absent, doubled, ceiling max(30 s, server value), +<=25 % jitter. Stays-busy case: Message_ServerStayedBusy, gives up at once when the next wait passes the limit, exit 5 |
| Rules | [[Constraints#BR-015 Client Busy Retry With Back-Off\|BR-015]], [[Limits#BR-011 Job Concurrency And Busy Rejection\|BR-011]], [[Derivations#BR-017 Server Problem Kind To Exit Code\|BR-017]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:425:Run_Given_AServerThatIsBusyMoreThanOnce_Then_WaitsLongerEachTimeAndSendsTheSameRequestUnderOneTrace; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:408:Run_Given_ABusyServerThatSaysWhenToTryAgain_Then_TriesAgainThenAndRunsTheJob; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientBackOffTests.cs:29:GetBackOff_Given_NoJitter_Then_WhatTheServerSaysDoubledEachTryUpToThirtySeconds; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientBackOffTests.cs:68:GetBackOff_Given_Jitter_Then_UpToAQuarterMore; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:358:Run_Given_ABusyServerThatStaysBusy_Then_ServerFailureOnceItHasWaitedAsLongAsItMay; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:446:Run_Given_ABusyServerWithoutAProblemAndWithoutSayingWhen_Then_StillBusyAndNotRetriedBeyondTheLimit |
| Channel | CLI |

## AC-31.07 Job problem maps to local exit code

| Field | Value |
|---|---|
| Kind | alternative |
| Given | server answers a problem with console whose exit code matches its kind; or output-failed with project output [1,2,3] and error "The gantt chart could not be produced." |
| When | zpp -i plan --server <address> (or --list-scenarios) |
| Then | server console replayed on stderr; exit compilation-failed 3, compilation-timed-out 4, project-not-readable / scenario-not-selectable / simulation-not-possible / output-failed / unexpected-error 1; on output-failed saved.zpp written with [1,2,3], no chart file |
| Rules | [[Derivations#BR-017 Server Problem Kind To Exit Code\|BR-017]], [[State#BR-001 CLI Exit Code Contract\|BR-001]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:769:Run_Given_AProblemOfAJobThatRanAndFailed_Then_PrintsItsConsoleAndEndsAsTheJobEnded; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:782:ListScenarios_Given_AProblemOfAJobThatRanAndFailed_Then_PrintsItsConsoleAndEndsAsTheJobEnded; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientParityTests.cs:355:Run_Given_APlanThatDoesNotCompile_Then_DoesWhatZppDoesHere; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:913:Run_Given_AnOutputThatCouldNotBeProduced_Then_WritesTheOthersPrintsTheConsoleAndFails |
| Channel | CLI |

## AC-31.08 Server failure (exit 5)

| Field | Value |
|---|---|
| Kind | error |
| Given | nothing listens / socket missing; untrusted certificate; 301/302/307/308 answer; JobTimeoutSeconds 0; answer not JSON; JSON without console/transcript, unknown output index, output not asked for, no content, exit code not matching problem kind; answer > 1 GiB |
| When | zpp runs the job |
| Then | exit 5 with Message_ServerUnreachable / Message_ServerRedirected (nothing sent to Location) / Message_ServeUploadTimedOut (job-timeout not retried: 2 requests) / Message_ServerAnswerNotValid / Message_ServerAnswerDoesNotMatchJob / Message_ServerAnswerTooLarge; no file written, nothing printed |
| Rules | [[Derivations#BR-017 Server Problem Kind To Exit Code\|BR-017]], [[Constraints#BR-015 Client Busy Retry With Back-Off\|BR-015]], [[Limits#BR-012 Job Timeout\|BR-012]], [[Derivations#BR-016 Client Request Timeout Derivation\|BR-016]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:210:Run_Given_AServerThatIsNotThere_Then_ServerFailureSayingSo; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:222:Run_Given_ASocketThatIsNotThere_Then_ServerFailureSayingSo; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:237:Run_Given_AServerWhoseCertificateThisMachineDoesNotTrust_Then_ServerFailureSayingWhyWithoutSendingTheJob; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:491:Run_Given_AnAnswerThatSendsItElsewhere_Then_ServerFailureAndNothingIsSentThere; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:341:Run_Given_AJobThatRunsOutOfTimeOnTheServer_Then_ServerFailureWithTheServersReasonAndNoSecondTry; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:683:Run_Given_AnAnswerThatIsNotJson_Then_ServerFailureSayingSo; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:703:Run_Given_AnAnswerThatDoesNotMatchTheJob_Then_ServerFailureWithoutWritingAnything; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:800:Run_Given_AProblemWhoseConsoleDoesNotEndAsItsKindDoes_Then_ServerFailureWithoutPrintingAnything; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:389:Run_Given_AnAnswerLargerThanZppReads_Then_ServerFailureThatSaysSo |
| Channel | CLI |

## AC-31.09 Request timeout from server limits

| Field | Value |
|---|---|
| Kind | edge |
| Given | no --server-timeout; server limits 4 jobs, 8 queue, job 2 min, compile 1 min |
| When | zpp -i plan --server <address> -v |
| Then | GET /v1/info (with key, same trace) before job; timeout 594000 ms logged. --server-timeout 0 or 120000 -> no /v1/info call; 500 ms with silent server -> exit 5 Message_ServerTimedOut; bad/absent limits -> job runs, one WRN line naming --server-timeout |
| Rules | [[Derivations#BR-016 Client Request Timeout Derivation\|BR-016]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:564:Run_Given_NoServerTimeout_Then_AsksForTheLimitsOneTimeBeforeTheJob; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:670:Run_Given_VerboseAndNoServerTimeout_Then_SaysTheTimeLimitThatTheLimitsGive; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:600:Run_Given_AServerTimeout_Then_DoesNotAskForTheLimits; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:511:Run_Given_AServerThatDoesNotAnswerAndAServerTimeout_Then_ServerFailureAfterThatTime; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientTests.cs:633:Run_Given_AServerThatDoesNotGiveItsLimits_Then_TheJobRunsAndTheLogWarns; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientRequestTimeoutTests.cs:37:GetRequestTimeout_Given_TheLimitsOfAServer_Then_TheTimeOfTheQueueAndTheJobAndAMargin |
| Channel | CLI |

## AC-31.10 Verbose polls job progress

| Field | Value |
|---|---|
| Kind | alternative |
| Given | log level Information; simulation of 1000000 iterations on server |
| When | zpp runs with --run-simulation --server |
| Then | log lines say "of 1000000 iterations" and name the server; at Warning level no progress is asked (2 API requests only) |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientProgressTests.cs:98:Run_Given_AJobThatTakesLongerThanTheFirstQuestion_Then_TheLogSaysHowFarTheSimulationHasGot; test/Zametek.ProjectPlan.CommandLine.Tests/Client/JobClientProgressTests.cs:127:Run_Given_ALogThatDoesNotShowInformation_Then_NothingIsAskedAboutTheProgress |
| Channel | CLI |
