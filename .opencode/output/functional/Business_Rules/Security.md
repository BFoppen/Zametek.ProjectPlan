# Security

Business rules of category **security**. Overview: [[RULES]].

## BR-005 API Key Not Over Plain HTTP

| Field | Value |
|---|---|
| Category | security |
| Rule | The client refuses to send an API key over plain http to a non-loopback host unless --allow-key-over-http is given. Sockets and loopback http are allowed. |
| Formula / condition | apiKey && !socket && scheme==http && !IsLoopback && !AllowKeyOverHttp => refuse |
| Enforced in | CLI (client mode) |
| On violation | exit 2, Message_ServerKeyOverPlainHttp ("zpp does not send the API key to {0} over plain http ...") |
| Applies to | [[UC31 Run Job on Remote Server\|UC31]], [[SI02.06.ClientMode\|SI02.06]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Client/ClientSettingsHelper.cs:90-102:Resolve |

## BR-006 API Key Strength And Requirement

| Field | Value |
|---|---|
| Category | security |
| Rule | The server API key comes from --api-key-file (wins) or ZPP_API_KEY, trimmed, and must be at least 32 characters. Any listen address other than localhost/loopback (incl. * / + / a non-loopback IP) needs a key. An empty key file is refused. |
| Formula / condition | key.Length >= 32; exists(listen, !IsLoopback) => key != null |
| Enforced in | CLI (zpp serve start-up) |
| On violation | exit 2, Message_ServeApiKeyTooShort ("The API key must be at least {0} characters ..."), Message_ServeNeedsApiKey ("Other machines can reach {0}, so zpp serve needs an API key ..."), Message_FileIsEmpty |
| Applies to | [[UC32 Start and Configure Job Server\|UC32]], [[SI02.07.ServeCommand\|SI02.07]], [[SI01.08.ServerTransportAndSecurity\|SI01.08]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:29-30:MinimumApiKeyLength; src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:53-71:Resolve; src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:338-355:ResolveApiKey; src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:148-154:IsLoopback |

## BR-007 API Key Check On Requests

| Field | Value |
|---|---|
| Category | security |
| Rule | With a key, every request under /v1 except /v1/openapi and /v1/schemas/project must carry Authorization: Bearer <key> (scheme case-insensitive). Only a SHA-256 hash of the key is kept and compared in constant time. The check runs before the job limiter, so an unauthorized request never takes a job slot. The key is never logged. |
| Formula / condition | path startsWith /v1 && path not in {openapi, schemas/project} => FixedTimeEquals(SHA256(key), hash) |
| Enforced in | API (ApiKeyMiddleware) |
| On violation | 401 problem+json + WWW-Authenticate: Bearer, Message_ServeApiKeyRequired; warning log "refused, no API key \| API key not accepted". Client maps 401 to exit 5 (Message_ServerNeedsApiKey / Message_ServerRefusedApiKey). |
| Applies to | [[UC31 Run Job on Remote Server\|UC31]], [[UC33 Submit Compile Job via API\|UC33]], [[UC34 Discover API and Server Limits\|UC34]], [[SI01.01.CompileProject\|SI01.01]], [[SI01.02.ListScenarios\|SI01.02]], [[SI01.03.GetJob\|SI01.03]], [[SI01.04.GetInfo\|SI01.04]], [[SI01.08.ServerTransportAndSecurity\|SI01.08]], [[SI02.06.ClientMode\|SI02.06]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/ApiKeyMiddleware.cs:43-71:InvokeAsync; src/Zametek.ProjectPlan.CommandLine/Server/ApiKeyMiddleware.cs:75-87:IsAuthorized; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:303-314:Build; src/Zametek.ProjectPlan.CommandLine/Client/JobClient.cs:486-495:PostAsync |

- Doc note: any path outside /v1 (health probes, but also unknown paths) skips the check (see SI01.08 notes; docs/API.md:97 says only probes, description and schema).

## BR-008 Local-Only Access Without Key

| Field | Value |
|---|---|
| Category | security |
| Rule | A server without a key refuses any request with an Origin header and any request whose Host is not localhost, *.localhost, a loopback IP or an --allow-host name. Unix-socket connections and requests with no Host pass. --allow-host is refused when a key is set, and each name must be a valid host name. |
| Formula / condition | LocalIpAddress != null && (Origin present \|\| !IsAllowedHost(Host)) => 403 |
| Enforced in | API (LocalRequestMiddleware); CLI (serve start-up for --allow-host) |
| On violation | 403 problem+json, Message_ServeOriginNotAllowed / Message_ServeHostNotAllowed; start-up exit 2 Message_ServeAllowHostNotValid / Message_ServeAllowHostNeedsNoApiKey |
| Applies to | [[UC32 Start and Configure Job Server\|UC32]], [[UC33 Submit Compile Job via API\|UC33]], [[UC34 Discover API and Server Limits\|UC34]], [[SI01.08.ServerTransportAndSecurity\|SI01.08]], [[SI02.07.ServeCommand\|SI02.07]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/LocalRequestMiddleware.cs:50-92:InvokeAsync; src/Zametek.ProjectPlan.CommandLine/Server/LocalRequestMiddleware.cs:96-116:IsAllowedHost; src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:96-132:ResolveAllowedHosts |

## BR-009 Transport Security Of Server

| Field | Value |
|---|---|
| Category | security |
| Rule | https needs a certificate and a certificate needs an https address; --certificate-key needs --certificate. Plain http reachable from other machines is refused unless --behind-tls-proxy, and then not next to non-loopback https; --behind-tls-proxy without such an address is refused. TLS is limited to 1.2/1.3; no Server header. A Unix socket is restricted to the current user (ACL / mode 0600) right after bind, else the server does not start. |
| Formula / condition | https <=> certificate; plainHttpNonLoopback => behindTlsProxy && !httpsNonLoopback; behindTlsProxy => plainHttpNonLoopback |
| Enforced in | CLI (serve start-up); Kestrel |
| On violation | exit 2 (Message_ServeHttpsNeedsCertificate, Message_ServeCertificateNeedsHttps, Message_OptionRequiredWithOption, Message_ServePlainHttpBeyondThisMachine, Message_ServePlainHttpBesideTls, Message_ServeBehindTlsProxyNeedsHttp, Message_ServeListenAddressNotValid, socket path errors); socket in use or not restricted -> IOException -> exit 1 |
| Applies to | [[UC32 Start and Configure Job Server\|UC32]], [[SI01.08.ServerTransportAndSecurity\|SI01.08]], [[SI02.07.ServeCommand\|SI02.07]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:308-336:ValidatePlainHttp; src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:357-390:ResolveCertificate; src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:165-202:ParseListenAddress; src/Zametek.ProjectPlan.CommandLine/Server/ServeSettingsHelper.cs:275-303:ResolveListen; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:59:TlsProtocols; src/Zametek.ProjectPlan.CommandLine/Server/JobServer.cs:456-466:ConfigureKestrel; src/Zametek.ProjectPlan.CommandLine/Sockets/UnixSocketFileHelper.cs:46-69,126-143:PrepareAsync |
