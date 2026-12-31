# AC-33 Submit Compile Job via API

Acceptance criteria of [[UC33 Submit Compile Job via API|UC33]]. Overview: [[ACCEPTANCE]].

## AC-33.01 Compile with no options

| Field | Value |
|---|---|
| Kind | main |
| Given | server running; multipart with project part two-scenarios.zpp, no options |
| When | POST /v1/projects/compile |
| Then | 200 application/json; outputs empty, console null; metrics networkDuration 5, projectStartDate 2024-01-01, projectFinishDays 5, projectFinishDate 2024-01-06 |
| Rules | [[Validations#BR-014 Compile Request Validation\|BR-014]], [[Derivations#BR-124 API Metric Non-Finite Values Null\|BR-124]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsTests.cs:331:Compile_Given_NoOptions_Then_AnswersWithTheMetricsAndNoOutputs; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsTests.cs:384:Compile_Given_ThatMetricsHaveNoValue_Then_WritesThemAsNull |
| Channel | server |

## AC-33.02 Zip answer

| Field | Value |
|---|---|
| Kind | alternative |
| Given | options project + ganttChart svg 800x600; Accept application/zip; ?include=console |
| When | POST /v1/projects/compile |
| Then | 200 application/zip, file name two-scenarios.zip, entries two-scenarios.zpp, two-scenarios-gantt.svg, result.json; zip accepted but not preferred -> JSON |
| Rules | [[Validations#BR-014 Compile Request Validation\|BR-014]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsTests.cs:607:Compile_Given_AZipIsAccepted_Then_AnswersWithTheOutputsAndTheRestInResultJson; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsTests.cs:668:Compile_Given_ThatAZipIsAcceptedButNotAsked_Then_AnswersWithJson |
| Channel | server |

## AC-33.03 List scenarios

| Field | Value |
|---|---|
| Kind | alternative |
| Given | project part two-scenarios.zpp |
| When | POST /v1/projects/scenarios |
| Then | 200 {scenarios:[{path,id,isTracked,isCurrent}]}: Alpha tracked+current, Beta not; Accept application/zip -> 406 |
| Rules | [[Validations#BR-014 Compile Request Validation\|BR-014]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsTests.cs:687:ListScenarios_Given_AProject_Then_ListsThem; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:735:ListScenarios_Given_ThatAZipIsAskedFor_Then_NotAcceptable |
| Channel | server |

## AC-33.04 Poll job status

| Field | Value |
|---|---|
| Kind | alternative |
| Given | compile with traceparent id and 1000000 iterations running |
| When | GET /v1/jobs/{id} |
| Then | 404 while not yet registered, then 200 with Retry-After, no-store, state running, progress total 1000000, done 1..1000000; after job ends 404 Message_ServeJobNotRunning; id not a trace id -> 400; Accept not json -> 406 |
| Rules | [[Limits#BR-011 Job Concurrency And Busy Rejection\|BR-011]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsJobStatusTests.cs:103:GetJob_Given_AJobThatRuns_Then_AnswersWithItsStatusAndHowFarItHasGot; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsJobStatusTests.cs:164:GetJob_Given_AnIdNoJobHas_Then_404WithAProblem; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsJobStatusTests.cs:180:GetJob_Given_AnIdThatIsNotATraceId_Then_400WithTheParameterNamed; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsJobStatusTests.cs:250:GetJob_Given_AServerWhoseJobsAllRun_Then_StillAnswers |
| Channel | server |

## AC-33.05 Unauthorized, not local or busy

| Field | Value |
|---|---|
| Kind | error |
| Given | server with key, request without or with wrong key (also while full); or server without key and an Origin header / Host rebound.example.com; or MaxJobs 1, MaxQueue 0 with one job running (MaxQueue 1: one running + one waiting) |
| When | POST /v1/projects/compile |
| Then | 401 problem, WWW-Authenticate Bearer, Message_ServeApiKeyRequired, no job slot taken; Origin or foreign Host -> 403; full -> 503, Retry-After 5 s, Message_ServeBusy, waiting job runs when slot frees |
| Rules | [[Security#BR-007 API Key Check On Requests\|BR-007]], [[Security#BR-008 Local-Only Access Without Key\|BR-008]], [[Limits#BR-011 Job Concurrency And Busy Rejection\|BR-011]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:1053:Post_Given_NoKey_Then_UnauthorizedAsAProblem; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerTests.cs:407:RunJob_Given_NoKeyWhileTheServerIsFull_Then_UnauthorizedRatherThanBusy; test/Zametek.ProjectPlan.CommandLine.Tests/Server/LocalRequestMiddlewareTests.cs:64:InvokeAsync_Given_ARequestWithAnOrigin_Then_TurnsItAway; test/Zametek.ProjectPlan.CommandLine.Tests/Server/LocalRequestMiddlewareTests.cs:79:InvokeAsync_Given_ARequestForAnotherName_Then_TurnsItAway; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerTests.cs:336:RunJob_Given_AsManyJobsAsTheLimitsAllow_Then_TurnsTheNextAwayUntilOneFinishes; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerTests.cs:359:RunJob_Given_AJobRunningAndOneWaiting_Then_TurnsTheNextAwayAndRunsTheOneWaiting |
| Channel | server |

## AC-33.06 Malformed request (415 / 406 / 400)

| Field | Value |
|---|---|
| Kind | error |
| Given | body application/json or x-www-form-urlencoded; Accept text/html; options "{", "" or "not json"; ?include=metrics or Console; unknown query parameter ?limit=5; import part plan.mpp / plan.xml / plan.csv |
| When | POST /v1/projects/compile or /scenarios |
| Then | 415 Message_ServeRequestNotMultipartCompile (before body read); 406 "The server can answer as application/json..."; 400 malformed-request with #/options invalidFormat or parameter include notAllowed; import not .xlsx -> 415 Message_ServeCannotImport naming file only, #/import unsupportedFormat (plan.XLSX any case imported) |
| Rules | [[Validations#BR-014 Compile Request Validation\|BR-014]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:628:Compile_Given_ABodyThatIsNotMultipart_Then_UnsupportedMediaType; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:684:Post_Given_AFormThatIsNotMultipartAndABodyThatDoesNotArrive_Then_UnsupportedMediaTypeAtOnce; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:721:Post_Given_AnAcceptThatNothingOfferedMeets_Then_NotAcceptable; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:953:Compile_Given_OptionsThatAreNotJson_Then_BadRequest; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:980:Compile_Given_ThatAnIncludeIsNotOneTheAnswerHas_Then_BadRequestNamingTheParameter; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:1016:Compile_Given_AParameterTheEndpointDoesNotTake_Then_BadRequestSoThatAMisspeltOneIsNotIgnored; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:903:Compile_Given_AnImportThatIsNotAWorkbook_Then_UnsupportedMediaType; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:915:Compile_Given_AnImportWithAPathThatIsNotAWorkbook_Then_TheDetailNamesTheFileAlone; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsTests.cs:595:Compile_Given_AWorkbookWhateverTheCaseOfItsExtension_Then_ImportsIt |
| Channel | server |

## AC-33.07 Validation failed (422) lists all problems

| Field | Value |
|---|---|
| Kind | error |
| Given | options compileTimeout PT0S, ganttChart width 99999, unknown ev and colour; or no project; project and import; project as field; unknown part; scenario with import; file named ".zpp" |
| When | POST /v1/projects/compile |
| Then | 422 validation-failed, Message_ServeRequestHasProblems 4 with #/options/compileTimeout outOfRange, #/options/outputs/ganttChart/width outOfRange, #/options/outputs/ev unknownProperty, #/options/colour unknownProperty; others #/project required, #/import notAllowed, #/project wrongType, #/colour unknownProperty, #/options/scenario notAllowedWithImport |
| Rules | [[Validations#BR-014 Compile Request Validation\|BR-014]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:926:Compile_Given_ASeveralProblemsInTheOptions_Then_UnprocessableListingEveryOne; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:812:Compile_Given_NoProject_Then_UnprocessableNamingThePartThatIsRequired; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:829:Compile_Given_BothAProjectAndAnImport_Then_Unprocessable; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:841:Compile_Given_AProjectThatIsAFieldAndNotAFile_Then_Unprocessable; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:852:Compile_Given_APartTheEndpointDoesNotTake_Then_Unprocessable; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:966:Compile_Given_AScenarioAndAnImport_Then_UnprocessableBecauseOnlyAProjectHasScenarios; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:889:Compile_Given_APlanWithoutAName_Then_UnprocessableBecauseItsOutputsAreNamedAfterIt |
| Channel | server |

## AC-33.08 Size and iteration limits

| Field | Value |
|---|---|
| Kind | edge |
| Given | MaxUploadMegabytes 1 and 2 MiB body; options of 65536 bytes vs 65537 bytes; project with more iterations than MaxSimulationIterations |
| When | POST /v1/projects/compile |
| Then | 2 MiB -> 413 Message_ServeRequestTooLarge(1); options at 65536 accepted (job then 422 scenario-not-selectable), 65537 -> 413 #/options tooLarge; iterations over limit with runSimulation -> 422 naming the limit, without run not limited |
| Rules | [[Limits#BR-013 Upload And Options Size Limits\|BR-013]], [[Limits#BR-125 Simulation Iterations Range\|BR-125]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:747:Compile_Given_ARequestLargerThanTheLimit_Then_PayloadTooLarge; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:780:Compile_Given_OptionsOfExactlyTheLargestSize_Then_ReadThemAndOneByteMoreIsTooLarge; test/Zametek.ProjectPlan.CommandLine.Tests/Server/JobServerTests.cs:448:RunJob_Given_ARequestInChunksLargerThanTheLimit_Then_PayloadTooLarge; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsSimulationTests.cs:312:Compile_Given_AProjectWithMoreIterationsThanTheLimitAndARun_Then_422WithTheLimitNamed; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsSimulationTests.cs:334:Compile_Given_AProjectWithMoreIterationsThanTheLimitAndNoRun_Then_TheAnswerIsNotLimited |
| Channel | server |

## AC-33.09 Job fails (422 / 500)

| Field | Value |
|---|---|
| Kind | error |
| Given | broken-dependency.zpp; scenario Gamma / ambiguous Alpha / Beta without data; compile timeout; Gantt chart cannot be drawn; unexpected engine failure; workbook with 150 cell problems |
| When | POST /v1/projects/compile |
| Then | 422 compilation-failed #/project P0010; 422 scenario-not-selectable #/options/scenario notFound/ambiguous/hasNoData, console exit 1; 422 compilation-timed-out console exit 4; 500 output-failed with other outputs and metrics; 500 unexpected-error without internal detail; workbook -> 422 with first 100 errors (Activities!C2..C101), detail says total, console ends "And 50 more." |
| Rules | [[Validations#BR-014 Compile Request Validation\|BR-014]], [[Limits#BR-018 Import Problems Capped In API\|BR-018]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:119:Compile_Given_APlanThatDoesNotCompile_Then_UnprocessableListingTheCompilersErrors; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:311:Compile_Given_AScenarioThatCannotBeSelected_Then_UnprocessableSayingWhy; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:338:Compile_Given_ACompilationThatRunsOutOfTime_Then_UnprocessableWithExitCode4; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:358:Compile_Given_AnOutputThatCannotBeProduced_Then_ServerErrorWithTheOthersAndTheMetrics; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:432:Compile_Given_AFailureNobodyExpected_Then_ServerErrorThatSaysNothingOfIt; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectImportProblemsTests.cs:155:Compile_Given_ManyProblems_Then_TheErrorsAreTheFirstHundredAndTheDetailSaysSo |
| Channel | server |

## AC-33.10 Job timeout (503)

| Field | Value |
|---|---|
| Kind | edge |
| Given | JobTimeoutSeconds 0 (or a simulation / calendar load that passes the limit) |
| When | POST /v1/projects/compile or /scenarios |
| Then | 503 job-timeout, Retry-After, Message_ServeUploadTimedOut(0), Connection: close; slot freed |
| Rules | [[Limits#BR-012 Job Timeout\|BR-012]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:471:Compile_Given_AJobThatRunsOutOfTime_Then_ServiceUnavailableAndToldToWait; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:504:Compile_Given_ALoadThatRunsOutOfTime_Then_ServiceUnavailableInTheTimeOfTheJob; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:573:Post_Given_ABodyThatDoesNotArrive_Then_TheTimeLimitOfAJobStopsTheRequestAndItsPlaceIsFree; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsSimulationTests.cs:396:Compile_Given_ASimulationThatTheTimeOfTheJobStops_Then_503JobTimeoutAndNotTheAnswerOfARunToItsEnd |
| Channel | server |
