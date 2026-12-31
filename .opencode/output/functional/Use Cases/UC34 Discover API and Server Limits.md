---
Created: 2026-12-27
Modified: 2026-12-27
---
# UC34 Discover API and Server Limits

## Description
A calling system reads the server version and limits, the OpenAPI description and the project JSON schema, to size its requests and validate projects before upload.

## Actor
API Client

## Pre-condition
Server running (UC32). The description and schema need no API key; `/v1/info` does when the server has a key.

## Post-condition
Client knows version, culture, time zone, limits, API contract and project schema (cached via ETag).

## Related Business Process
[[BP08 Serve Schedule Jobs over HTTP.bpmn|BP08 Serve Schedule Jobs over HTTP]]

## System Integration
- [[SI01.04.GetInfo|SI01.04 GetInfo]]
- [[SI01.05.GetOpenApi|SI01.05 GetOpenApi]]
- [[SI01.06.GetProjectSchema|SI01.06 GetProjectSchema]]

## Activity Diagram

```plantuml
@startuml
|API Client|
start
:GET /v1/info (SI01.04);
|System|
:Return version, culture, time zone, limits;
|API Client|
:GET /v1/openapi (SI01.05);
|System|
:Return embedded OpenAPI YAML;
|API Client|
:GET /v1/schemas/project (SI01.06);
|System|
:Return embedded project JSON schema;
if (If-None-Match matches ETag?) then (yes)
:304 Not Modified;
else (no)
:200 with ETag and Cache-Control;
endif
|API Client|
:Size requests and validate projects;
stop
@enduml
```

## Notes
- Implementation: `src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs` line 182 `GetInfoAsync`, line 209 `GetDescriptionAsync`, line 230 `GetProjectSchemaAsync`
- Errors: 401 / 403 (info only needs a key), 406 for an unsupported Accept, 405 for other methods.
- Doc note: the OpenAPI file says HEAD only returns 200; the code can also return 304 and 406. `Vary: Accept-Encoding` is not in the spec. `docs/API.md` does not list the schema as cacheable.
- The served description and schema are embedded from `docs/` at build time and match byte for byte (tests compare them), for a server built from the same commit.

## Acceptance

[[AC-34 Discover API and Server Limits]] (9 scenarios, 9 with a test)
