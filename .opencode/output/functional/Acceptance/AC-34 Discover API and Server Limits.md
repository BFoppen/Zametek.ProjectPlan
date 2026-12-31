# AC-34 Discover API and Server Limits

Acceptance criteria of [[UC34 Discover API and Server Limits|UC34]]. Overview: [[ACCEPTANCE]].

## AC-34.01 Read server info and limits

| Field | Value |
|---|---|
| Kind | main |
| Given | server running with default limits |
| When | GET /v1/info |
| Then | 200 application/json with members version, culture, timeZone (IANA id of local zone), limits {maxJobs, maxQueue, maxUploadMegabytes, maxChartWidth, maxChartHeight, maxSimulationIterations, jobTimeout "PT2M", maxCompileTimeout "PT1M", maxConnections} |
| Rules | [[Limits#BR-010 Server Limits Defaults And Bounds\|BR-010]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:213:Info_Given_AGet_Then_TheServersFactsWithItsLimitsAsISO8601DurationsAndAnIanaZone; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectEndpointsTests.cs:719:GetInfo_Then_SaysWhatTheServerIs; test/Zametek.ProjectPlan.CommandLine.Tests/Responses/LimitsResponseTests.cs:32:Serialize_Given_TheDefaultLimits_Then_TheNamesAndDurationsTheContractHas |
| Channel | server |

## AC-34.02 Info caching with ETag

| Field | Value |
|---|---|
| Kind | alternative |
| Given | earlier GET /v1/info returned strong ETag "<32 hex>" |
| When | GET /v1/info with If-None-Match = that tag, W/tag, *, or a list containing it |
| Then | 304 empty body, same ETag, Cache-Control private max-age 60; other tag -> 200; server with MaxJobs 5 has another ETag; HEAD gives GET headers and no body |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:234:Info_Given_AGet_Then_AStrongETagAndAShortPrivateLifeInACache; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:275:Info_Given_IfNoneMatch_Then_NotModifiedWhenItHasTheETag; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:257:Info_Given_ServersWithOtherLimits_Then_OtherETags; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:297:Info_Given_AHead_Then_TheHeadersOfAGetAndNoBody |
| Channel | server |

## AC-34.03 Read OpenAPI description

| Field | Value |
|---|---|
| Kind | main |
| Given | server running |
| When | GET /v1/openapi |
| Then | 200 application/openapi+yaml, body byte-equal to docs openapi.yaml, nosniff; strong ETag, Cache-Control public max-age 3600; If-None-Match -> 304 with Vary Accept; HEAD -> headers only |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:322:Description_Given_AGet_Then_TheFileThatWasEmbeddedAsADescriptionOfOpenApiInYaml; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:374:Description_Given_AGet_Then_AStrongETagAndAPublicLifeOfAnHourInACache; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:396:Description_Given_IfNoneMatch_Then_NotModifiedWhenItHasTheETag; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:418:Description_Given_AHead_Then_TheHeadersOfAGetAndNoBody |
| Channel | server |

## AC-34.04 Read project JSON schema

| Field | Value |
|---|---|
| Kind | main |
| Given | server running |
| When | GET /v1/schemas/project |
| Then | 200 with embedded project schema; If-None-Match with its ETag -> 304 empty; HEAD -> headers only; Accept picks application/schema+json or application/json |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:447:ProjectSchema_Given_AGet_Then_TheSchemaOfTheProjectFileThatWasEmbedded; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:495:ProjectSchema_Given_TheETagOfTheSchema_Then_NotModified; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:509:ProjectSchema_Given_AHead_Then_TheHeadersOfAGetAndNoBody; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:467:ProjectSchema_Given_AnAccept_Then_TheOfferedTypeItPrefers |
| Channel | server |

## AC-34.05 Key needed only for info

| Field | Value |
|---|---|
| Kind | alternative |
| Given | server with API key 0123456789abcdef0123456789abcdef; client sends no key |
| When | GET/HEAD/OPTIONS /v1/openapi, GET /v1/schemas/project, GET or OPTIONS /v1/info |
| Then | openapi GET 200, HEAD 200, OPTIONS 204; schema 200; /v1/info 401 |
| Rules | [[Security#BR-007 API Key Check On Requests\|BR-007]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:431:Description_Given_AServerThatHasAKey_Then_NeedsNoneForIt_AsTheRestOfTheApiDoes; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:521:ProjectSchema_Given_AServerThatHasAKey_Then_NeedsNoneForIt_AsTheDescriptionNeedsNone; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:203:Options_Given_AServerThatHasAKey_Then_AsksForItAsAnythingElseOfTheApiDoes; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ApiKeyMiddlewareTests.cs:200:InvokeAsync_Given_APathThatOnlyLooksLikeTheDescription_Then_TurnsItAwayWithoutAKey |
| Channel | server |

## AC-34.06 Unsupported Accept

| Field | Value |
|---|---|
| Kind | error |
| Given | Accept text/html (or application/zip for info) |
| When | GET /v1/info, /v1/openapi or /v1/schemas/project |
| Then | 406 problem Message_ServeNotAcceptable listing application/json; application/openapi+yaml, application/yaml; application/schema+json, application/json |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:312:Info_Given_AnAcceptItCannotMeet_Then_NotAcceptable; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:364:Description_Given_AnAcceptItCannotMeet_Then_NotAcceptableSayingWhatItCanBe; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:485:ProjectSchema_Given_AnAcceptItCannotMeet_Then_NotAcceptableSayingWhatItCanBe |
| Channel | server |

## AC-34.07 Not local without key

| Field | Value |
|---|---|
| Kind | error |
| Given | server without key; request with Origin header or Host not this computer |
| When | GET /v1/info |
| Then | 403 problem; Host of this computer or an --allow-host name -> answer |
| Rules | [[Security#BR-008 Local-Only Access Without Key\|BR-008]] |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:91:Request_Given_NoKeyAndAnOriginHeader_Then_ForbiddenAsAProblem; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:117:Request_Given_NoKeyAndAHostThatIsNotThisComputer_Then_ForbiddenAsAProblem; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:138:Request_Given_NoKeyAndAHostThatTheServerWasToldToTake_Then_TheAnswer |
| Channel | server |

## AC-34.08 Other method or path

| Field | Value |
|---|---|
| Kind | edge |
| Given | server running |
| When | GET /v1/projects/compile; GET /v1/nothing |
| Then | 405 problem with Allow POST, OPTIONS; 404 problem Not Found |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:1081:Get_Given_AMethodThePathDoesNotTake_Then_MethodNotAllowedWithWhatItTakes; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectProblemsTests.cs:1069:Get_Given_APathThatIsNotOne_Then_NotFoundAsAProblem |
| Channel | server |

## AC-34.09 Compressed description and schema

| Field | Value |
|---|---|
| Kind | edge |
| Given | Accept-Encoding gzip/br |
| When | GET /v1/openapi or /v1/schemas/project |
| Then | compressed body, Vary Accept-Encoding and Accept; each encoding has its own strong ETag; 304 only for request that gets that form |
| Rules | - |
| Evidence | test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:538:Compression_Given_TheDescription_Then_CompressedLikeJsonAndVariesWithTheEncodingAndTheType; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:595:ETag_Given_EachEncoding_Then_EachFormHasItsOwnStrongETag; test/Zametek.ProjectPlan.CommandLine.Tests/Server/ProjectTransportTests.cs:623:ETag_Given_TheETagOfOneForm_Then_NotModifiedOnlyForARequestThatGetsThatForm |
| Channel | server |
