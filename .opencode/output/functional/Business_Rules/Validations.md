# Validations

Business rules of category **validation**. Overview: [[RULES]].

## BR-002 Strict CLI Argument Parsing

| Field | Value |
|---|---|
| Category | validation |
| Rule | An argument that is neither an option nor an option's value, an option missing its value, a value given to a switch, a list over its maximum count, or a non-repeatable option given twice is refused before parsing. Only unbounded lists (e.g. --listen, --allow-host) and flag counters may be repeated. |
| Formula / condition | refuse if word not option/value; value missing; switch=value; values > Max; option repeated && !(FlagCounter \|\| (IsList && Max<0)) |
| Enforced in | CLI (zpp and zpp serve) |
| On violation | exit 2, Message_ArgumentNotOptionOrValue / Message_OptionNeedsValue / Message_OptionTakesNoValue / Message_OptionTakesAtMostValues / Message_OptionGivenMoreThanOnce |
| Applies to | [[UC28 Compile Project from Command Line\|UC28]], [[UC29 Generate Reports from Command Line\|UC29]], [[UC30 Simulate from Command Line\|UC30]], [[UC32 Start and Configure Job Server\|UC32]], [[SI02.01.CompileCommand\|SI02.01]], [[SI02.02.ImportCommand\|SI02.02]], [[SI02.03.ListScenariosCommand\|SI02.03]], [[SI02.04.OutputOptions\|SI02.04]], [[SI02.05.SimulateCommand\|SI02.05]], [[SI02.06.ClientMode\|SI02.06]], [[SI02.07.ServeCommand\|SI02.07]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Options/ArgumentsHelper.cs:30-187:Check; src/Zametek.ProjectPlan.CommandLine/Options/ArgumentsHelper.cs:221-232:Give; src/Zametek.ProjectPlan.CommandLine/Options/ArgumentsHelper.cs:261-267:MayBeGivenAgain; src/Zametek.ProjectPlan.CommandLine/Options/ArgumentsHelper.cs:271-293:AddValues; src/Zametek.ProjectPlan.CommandLine/Program.cs:62:Main |

## BR-014 Compile Request Validation

| Field | Value |
|---|---|
| Category | validation |
| Rule | Request must be multipart/form-data (checked before body read); Accept must allow json or zip; include may only be console. Exactly one of project/import, sent as a file with a name; known parts only, each once. import must have .xlsx extension. Options: unknown members refused at any level; scenario not allowed with import; chart width/height required, whole numbers 1..MaxChart; compileTimeout ISO duration 1 ms..MaxCompileTimeout (default min(5 s, max)); now date-time with offset; enums from fixed lists. All problems are collected and returned together. |
| Formula / condition | - |
| Enforced in | API |
| On violation | 415 (not multipart, import not .xlsx: Message_ServeCannotImport), 406 (Message_ServeNotAcceptable), 400 malformed-request (bad JSON/multipart/query), 422 validation-failed with errors[] (required, notAllowed, unknownProperty, wrongType, outOfRange, invalidFormat, notAllowedWithImport); simulation iterations over max -> 422 validation-failed |
| Applies to | [[UC33 Submit Compile Job via API\|UC33]], [[SI01.01.CompileProject\|SI01.01]], [[SI01.02.ListScenarios\|SI01.02]] |
| Source | src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:446-530:CompileAnswerAsync; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:706-766:ReadFormAsync; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:771-800:ReadParts; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:866-882:Invalid; src/Zametek.ProjectPlan.CommandLine/Server/ProjectEndpoints.cs:1005-1009:FailedAsync; src/Zametek.ProjectPlan.CommandLine/Options/CompileOptionsHelper.cs:94-131:ToJobRequest; src/Zametek.ProjectPlan.CommandLine/Options/CompileOptionsHelper.cs:585-605:ReadPixels; src/Zametek.ProjectPlan.CommandLine/Options/CompileOptionsHelper.cs:686-695:ReadDuration; src/Zametek.ProjectPlan.CommandLine/Options/CompileOptionsHelper.cs:703-718:ReadNow |

- Doc note: openapi says 415 for a file that "is not an Excel workbook"; code checks only the .xlsx extension (SI01.01 note).

## BR-027 Holiday Rule Frequency At Least Daily

| Field | Value |
|---|---|
| Category | validation |
| Rule | A holiday RecurrencePattern must repeat each day or less often: FREQ only DAILY, WEEKLY, MONTHLY or YEARLY (case-insensitive), and no BYHOUR, BYMINUTE or BYSECOND part. An empty rule is allowed. Checked in every NonWorkingDayMode. |
| Formula / condition | rule blank OR (FREQ in {DAILY,WEEKLY,MONTHLY,YEARLY} AND no key in {BYHOUR,BYMINUTE,BYSECOND}) |
| Enforced in | file load (desktop); zpp/serve load; xlsx import (desktop and zpp) |
| On violation | desktop open: "The file cannot be opened. The holiday "{h}" of the scenario "{s}" has the rule "{r}". A rule must repeat each day or less often ..."; zpp/serve: notAllowed at .../HolidaySettings/Holidays/{i}/RecurrencePattern "must repeat each day or less often (FREQ=DAILY, WEEKLY, MONTHLY or YEARLY), with no BYHOUR, BYMINUTE or BYSECOND"; xlsx: cell issue NotAllowed |
| Applies to | [[ENT-09 Holiday\|ENT-09]], [[UC01 Open Project File\|UC01]], [[UC03 Import Project Scenario\|UC03]], [[UC05 Recover Unsaved Work\|UC05]], [[UC13 Maintain Holidays and Working Days\|UC13]], [[SI01.01.CompileProject\|SI01.01]], [[SI02.01.CompileCommand\|SI02.01]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:31-83:IsAllowed; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:190-198:FindProblem; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:238-263:FindScenarioProblems; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:395-402:ImportWorksheetHolidays; src/Zametek.Resource.ProjectPlan/Messages.resx:249:Message_PlanHolidayRuleNotAllowed; src/Zametek.Resource.ProjectPlan/Messages.resx:966-967:Message_ProjectHolidayRuleNotAllowed |

- Doc note: docs/PROJECT-FILE.md:180 matches.

## BR-028 Holiday Rule Readable By Calendar

| Field | Value |
|---|---|
| Category | validation |
| Rule |  Also:  |
| Formula / condition | new Ical.Net.RecurrencePattern(rule) does not throw ArgumentException/FormatException/OverflowException |
| Enforced in | file load (desktop); zpp/serve load; xlsx import; desktop open (all scenarios in file); desktop import (read problem only); Excel import cell; CLI/API pre-load check (loaded scenario), limit count |
| On violation | desktop open: "The file cannot be opened. The holiday "{h}" of the scenario "{s}" has the rule "{r}", which the application cannot read: {cause}"; zpp/serve: notAllowed "is not a rule that the calendar can read: {cause}"; xlsx: cell issue NotAllowed (HolidayRuleUnreadable); desktop open: InvalidDataException "The file cannot be opened. ..." (Message_ProjectTooManyHolidays / Message_ProjectHolidayRuleNotAllowed / ..NotReadable); desktop import: "The file cannot be imported. ..." nothing changed; engine: notAllowed at RecurrencePattern; count -> P0080; Excel: notAllowed at cell |
| Applies to | [[ENT-09 Holiday\|ENT-09]], [[UC01 Open Project File\|UC01]], [[UC03 Import Project Scenario\|UC03]], [[UC05 Recover Unsaved Work\|UC05]], [[SI01.01.CompileProject\|SI01.01]], [[SI02.01.CompileCommand\|SI02.01]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]]; [[ENT-01 Project\|ENT-01]], [[UC01 Open Project File\|UC01]], [[UC03 Import Project Scenario\|UC03]], [[SI03.01.ProjectFileZpp\|SI03.01]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:94-135:FindCalendarProblem/WithoutParameterName; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:200-212:FindProblem; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:258-261; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:403-408; src/Zametek.Resource.ProjectPlan/Messages.resx:252:Message_PlanHolidayRuleUnreadable; src/Zametek.Resource.ProjectPlan/Messages.resx:975-976:Message_ProjectHolidayRuleNotReadable; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:26:MaximumHolidayCount; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:50-83:IsAllowed; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:164-217:FindProblem; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:224-240:FindImportProblem; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:740-746:ThrowIfHolidaysNotAllowed; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:548-551:ProjectScenarioImport; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:241-263; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:401,407; src/Zametek.Resource.ProjectPlan/Messages.resx:966,969,978 |

- Doc note: docs/PROJECT-FILE.md:182-184 matches.; ENT-01 Invariants say "Desktop load does NOT run PlanCheck" - true, but desktop open does run the holiday check on every scenario (MainViewModel.cs:716).

## BR-029 Holiday Rule Readable By Desktop Reader

| Field | Value |
|---|---|
| Category | validation |
| Rule | Desktop only: a rule must also parse with the app's own reader: each part KEY=VALUE with non-empty key and value, no duplicate key, FREQ present when the text is not blank, INTERVAL > 0, COUNT > 0, not both COUNT and UNTIL. zpp/serve skip this check. |
| Formula / condition | RecurrencePatternHelper.ToRule(rule) does not throw FormatException/InvalidOperationException |
| Enforced in | file load (desktop open + recovery); import (desktop, xlsx and MS Project) |
| On violation | open: Message_ProjectHolidayRuleNotReadable; import: "The file cannot be imported. The holiday "{h}" has the rule "{r}", which the application cannot read: {cause}" - import refused before any change. Causes: "Invalid RRULE part: '{t}'", "Duplicate RRULE part: '{k}'", "RRule must contain 'FREQ'", "{k} must be greater than zero ({v})", "COUNT and UNTIL cannot both be set" |
| Applies to | [[ENT-09 Holiday\|ENT-09]], [[UC01 Open Project File\|UC01]], [[UC03 Import Project Scenario\|UC03]], [[UC05 Recover Unsaved Work\|UC05]], [[UC13 Maintain Holidays and Working Days\|UC13]] |
| Source | src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/RecurrencePatternHelper.cs:34-81:ToRule; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/RecurrencePatternHelper.cs:260-278:ValidateModel; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:143-154:FindReadProblem; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:224-243:FindImportProblem; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:545-551:ProjectScenarioImport; src/Zametek.Resource.ProjectPlan/Messages.resx:408-432; src/Zametek.Resource.ProjectPlan/Messages.resx:978-979:Message_ImportHolidayRuleNotReadable |

- Doc note: docs/PROJECT-FILE.md:186 matches. docs/TODO.md:151-153 (T081): any add/remove/edit in the dock rewrites all rules via this reader, so partly-understood rules may change silently.

## BR-033 Project Start Required And In Range

| Field | Value |
|---|---|
| Category | validation |
| Rule |  Also:  |
| Formula / condition | ProjectStart != default AND 1900-01-01 <= ProjectStart.Date <= 2999-12-31 |
| Enforced in | zpp/serve file load; xlsx import (desktop and zpp); CLI/API pre-load check (loaded scenario and each tracked scenario); Excel import (UI, CLI, API) |
| On violation | zpp/serve: required "...Required" at <root>/ProjectStart; outOfRange "must be from 1900-01-01 to 2999-12-31" -> ProjectNotReadable (exit 1 / 422); xlsx: cell issue OutOfRange (ProjectStartOutOfRange), constraint dates then not checked against it; engine: required "...required" / outOfRange "must be from {0} to {1}"; import: outOfRange at the General!ProjectStart cell (Message_ImportProjectStartOutOfRange), import stops |
| Applies to | [[ENT-03 Scenario\|ENT-03]], [[UC06 Set Project Start and Today\|UC06]], [[UC03 Import Project Scenario\|UC03]], [[UC28 Compile Project from Command Line\|UC28]], [[SI01.01.CompileProject\|SI01.01]], [[SI02.01.CompileCommand\|SI02.01]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]]; [[ENT-01 Project\|ENT-01]], [[UC01 Open Project File\|UC01]], [[UC03 Import Project Scenario\|UC03]], [[SI03.01.ProjectFileZpp\|SI03.01]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/PlanDateCheck.cs:17-29:FirstProjectStart/LastProjectStart/IsProjectStartInRange; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:168-186:FindScenarioProblems; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:606-621,665:ImportScenario; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:101-104:ctor (default today); src/Zametek.Resource.ProjectPlan/Messages.resx:786:Message_ServeErrorDurationOutOfRange; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/PlanDateCheck.cs:17-29:IsProjectStartInRange; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:606-620; src/Zametek.Resource.ProjectPlan/Messages.resx:786,981 |

## BR-056 Dependency Text Format

| Field | Value |
|---|---|
| Category | validation |
| Rule | Dependencies and planning dependencies are typed as activity ids separated by commas. Whitespace is stripped; only digits and commas are accepted; each id must fit a 32-bit int. Empty text means no dependencies. |
| Formula / condition | StripWhitespace(text) matches ^[0-9]*(,[0-9]+)*$ AND every part int.TryParse(NumberStyles.None) |
| Enforced in | UI (activity grid dependency / planning dependency cells); Excel import (per-cell id parse) |
| On violation | UI: text ignored silently, previous dependencies kept (error Label_InvalidFormat "Invalid format" computed but not shown - SetError is commented out). Excel import: each non-integer part reported as issue NotAWholeNumber, other ids kept. |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]], [[UC03 Import Project Scenario\|UC03]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/DependenciesStringValidationRule.cs:14:s_StrippedMatch; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/DependenciesStringValidationRule.cs:28-43:Parse; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/DependenciesStringValidationRule.cs:45-70:Validate; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:615-639:DependenciesString; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:641-663:PlanningDependenciesString; src/Zametek.ViewModel.ProjectPlan/Xlsx/ImportRow.cs:543-559:Ids |

- Doc note: UC09 Notes already say bad text is ignored silently (confirmed).

## BR-068 Constraints Met After Compile

| Field | Value |
|---|---|
| Category | validation |
| Rule | After scheduling, each activity's computed times must respect its constraints and be ordered and non-negative. |
| Formula / condition | EST ≥ MES; LFT ≤ MLF; FreeSlack ≥ MFS; EST, EFT, LST, LFT ≥ 0; LST ≥ EST; LFT ≥ EFT |
| Enforced in | compile (post-compilation) |
| On violation | compile error C0010 "Invalid activity constraints:" + "<id> -> EarliestStartTime cannot be less than MinimumEarliestStartTime" / "LatestFinishTime cannot be more than MaximumLatestFinishTime" / "FreeSlack cannot be less than MinimumFreeSlack" / ...; schedule still published with error flag |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC15 Compile Schedule\|UC15]] |
| Source | G Extensions/ConstraintChecker.cs:43-175:FindInvalidPostCompilationConstraints; G Builders/VertexGraphBuilder.cs:1613-1624:AddPostCompilationErrors; G Compilers/VertexGraphCompiler.cs:339; G Properties/Resources.resx:306-313; test/Zametek.ProjectPlan.CommandLine.Tests/ProgramExitCodeTests.cs:720 |

## BR-072 Self Dependency Refused By Graph Builder

| Field | Value |
|---|---|
| Category | validation |
| Rule | An activity that lists its own id as a dependency is not added to the plan graph: the vertex and arrow graph builders refuse it (AddActivity returns false). The desktop grid already drops the own id from the dependency text. |
| Formula / condition | dependencies contains activity.Id -> AddActivity returns false |
| Enforced in | compile (graph builder, for .zpp, Excel import and API input); UI (dependency text) |
| On violation | activity not added to the graph (no error code from the builder); UI drops the own id without message |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC09 Define Dependencies and Constraints\|UC09]], [[SI03.01.ProjectFileZpp\|SI03.01]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]], [[SI01.01.CompileProject\|SI01.01]] |
| Source | Zametek.Maths.Graphs 4.2.0 Zametek.Maths.Graphs.Compilers/Builders/VertexGraphBuilder.cs:416:AddActivity; Zametek.Maths.Graphs 4.2.0 Zametek.Maths.Graphs.Compilers/Builders/ArrowGraphBuilder.cs:454:AddActivity |

## BR-076 Out Of Range Estimate Error

| Field | Value |
|---|---|
| Category | validation |
| Rule | When the Planner types an optimistic value outside 0..ML or a pessimistic value below ML, the grid stores the clamped value and shows an error on that cell. When ML = 0 the error says O and P must be 0. |
| Formula / condition | O: value != clamp(value, 0, ML); P: value != (ML == 0 ? 0 : max(value, ML)) |
| Enforced in | UI (grid cells Optimistic / Pessimistic, commit on LostFocus) |
| On violation | Label_OptimisticMustBeBetweenZeroAndMostLikely "Optimistic must be between 0 and Most Likely"; Label_PessimisticMustBeGreaterThanOrEqualToMostLikely "Pessimistic must be >= Most Likely"; ML=0: Label_OptimisticAndPessimisticMustBeZeroWhenMostLikelyIsZero "Optimistic and Pessimistic must be 0 when Most Likely is 0". Value still stored (clamped). |
| Applies to | [[ENT-04 Activity\|ENT-04]], [[UC08 Estimate Activities\|UC08]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:875-895:OptimisticDuration; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:897-917:PessimisticDuration; src/Zametek.Resource.ProjectPlan/Labels.Designer.cs:1343-1365,1478-1482; src/Zametek.View.ProjectPlan/ActivityManagement/ActivitiesManagerView.axaml:363,402; test/Zametek.ViewModel.ProjectPlan.Tests/ActivityManagement/ActivityEstimatesTests.cs:598,617,636 |

## BR-088 Known Project File Version

| Field | Value |
|---|---|
| Category | validation |
| Rule | A project file opens only when its `Version` is one of the 16 known versions (0.1.0 without "v", v0.1.0 .. v0.6.2). Older versions are upgraded step by step to the current model on read; the file is always saved as v0.6.2. |
| Formula / condition | Version in Versions.* ; save Version = Versions.ProjectLatest (v0.6.2) |
| Enforced in | file load (desktop, CLI, API, recovery copy); file save |
| On violation | InvalidDataException "Unable to open file: unknown version '{0}'" (Message_UnknownProjectFileVersion); malformed JSON gives raw JsonReaderException |
| Applies to | [[ENT-01 Project\|ENT-01]], [[UC01 Open Project File\|UC01]], [[UC05 Recover Unsaved Work\|UC05]], [[SI03.01.ProjectFileZpp\|SI03.01]], [[SI03.07.RecoveryCopies\|SI03.07]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileOpen.cs:44-46:OpenProjectFileAsync; src/Zametek.ViewModel.ProjectPlan/Files/ProjectFileOpen.cs:53-166; src/Zametek.Data.ProjectPlan/Versions.cs:5-22:Versions; src/Zametek.Resource.ProjectPlan/Messages.resx:504; src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectModel.cs:6 |

## BR-093 Node Ids Unique And Tree Acyclic

| Field | Value |
|---|---|
| Category | validation |
| Rule | Node ids must be unique and the ParentId chain must not loop back to the node. The engine refuses such files; the desktop repairs them: every node in a cycle and every orphan (parent not a node) goes to the top level. |
| Formula / condition | no two Nodes with same Id; walk ParentId -> never returns to start |
| Enforced in | CLI/API pre-load check (also for scenario list); desktop load repairs |
| On violation | engine: duplicateId at /Nodes/i/Id "is also the Id of item {0} of this list"; notAllowed at /Nodes/i/ParentId "makes the node a parent of itself"; desktop: silent re-parent to root |
| Applies to | [[ENT-02 Scenario Node\|ENT-02]], [[UC01 Open Project File\|UC01]], [[UC25 Organise Scenarios\|UC25]], [[SI03.01.ProjectFileZpp\|SI03.01]] |
| Source | src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:95-150:FindNodeProblems; src/Zametek.Engine.ProjectPlan/JobRunner.cs:77; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:759-784:AddManagedNodes; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:797-810:IsInCycle; src/Zametek.Resource.ProjectPlan/Messages.resx:243,258 |

- Doc note: docs/PROJECT-FILE.md:154 says the app puts "the first node of the cycle" at the top; code puts every node whose walk returns to itself at the top (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:762-765).

## BR-094 Choice Values Must Be Defined

| Field | Value |
|---|---|
| Category | validation |
| Rule | Every enum value anywhere in nodes, tags, display settings and the loaded scenario must be a defined value (flags enums: only defined bits). Search depth max 32. |
| Formula / condition | Enum.IsDefined(type, v) or (bits(v) & ~allBits) == 0 |
| Enforced in | CLI/API pre-load check (desktop: none) |
| On violation | notAllowed "must be one of: {0}" listing `n (Name)` values |
| Applies to | [[ENT-01 Project\|ENT-01]], [[ENT-02 Scenario Node\|ENT-02]], [[SI03.01.ProjectFileZpp\|SI03.01]] |
| Source | src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:73-75; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:266; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:529-601:FindChoices/IsChoice; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:33:c_MaximumDepth; src/Zametek.Resource.ProjectPlan/Messages.resx:777 |

## BR-095 Scenario Ids Unique

| Field | Value |
|---|---|
| Category | validation |
| Rule | In a scenario, activity ids, resource ids and work stream ids must each be unique; an activity item must exist (not null). |
| Formula / condition | no duplicate Id per list |
| Enforced in | CLI/API pre-load check; Excel import (Activities sheet duplicateId) |
| On violation | duplicateId "is also the Id of item {0} of this list"; required for null activity; import: duplicateId at the cell (Message_ImportDuplicateId) |
| Applies to | [[ENT-01 Project\|ENT-01]], [[UC03 Import Project Scenario\|UC03]], [[SI03.01.ProjectFileZpp\|SI03.01]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] |
| Source | src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:189-236:FindScenarioProblems; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:395-433:AddIfDuplicate/AddDuplicates; src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:162 |

## BR-097 Unknown Ids And Early Dates Are Warnings

| Field | Value |
|---|---|
| Category | validation |
| Rule | Target resources, target work streams and resource phases that match no id, and constraint/target dates before ProjectStart, do not stop the load; they are reported as warnings. The load drops unknown ids and treats an early date as day 0. |
| Formula / condition | id not in known ids -> notFound; date.Date < ProjectStart.Date -> outOfRange (warning) |
| Enforced in | CLI/API pre-load (loaded scenario) |
| On violation | warning notFound "is not the Id of a resource of the scenario" / work stream; outOfRange "is {0}, before ProjectStart ({1}), and so the schedule uses day 0 for activity {2}" / target "...the target of the simulation is day 0" |
| Applies to | [[ENT-01 Project\|ENT-01]], [[SI03.01.ProjectFileZpp\|SI03.01]] |
| Source | src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:277-327:FindScenarioWarnings; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:472-491:AddIfBeforeStart; src/Zametek.Engine.ProjectPlan/JobRunner.cs:285; src/Zametek.Resource.ProjectPlan/Messages.resx:237,270,918 |

## BR-099 Workbook Import All Or Nothing

| Field | Value |
|---|---|
| Category | validation |
| Rule | Excel import collects every structure, content and cell problem (no known sheet, missing header/column, duplicate column, missing value, duplicate id, unknown activity, wrong cell type, cell dates outside 0001-01-02..9999-12-30) and imports nothing if any problem exists. The UI offers a CSV report only for more than 10 problems. |
| Formula / condition | issues.Count > 0 -> throw; report offered if Issues.Count > SummaryLimit (10) |
| Enforced in | Excel import |
| On violation | ScenarioImportException with ordered problem list; UI dialog "Import Problems"; no auto-compile |
| Applies to | [[UC03 Import Project Scenario\|UC03]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:687-692:ImportProjectScenarioXlsxFile; src/Zametek.ViewModel.ProjectPlan/Xlsx/ImportIssueCollector.cs:40-46:ThrowIfAny; src/Zametek.ViewModel.ProjectPlan/Xlsx/ImportRow.cs:381-437:FirstDay/LastDay/IsInRange; src/Zametek.ViewModel.ProjectPlan/Xlsx/ImportProblemsPresenter.cs:50; src/Zametek.Resource.ProjectPlan/Messages.resx:987 |

## BR-100 Import And Export File Extensions

| Field | Value |
|---|---|
| Category | validation |
| Rule | Import accepts only .mpp, .xml (Microsoft Project) and .xlsx; export only .xlsx. Extension is compared case-insensitively. MS Project import is not available in the Browser host. |
| Formula / condition | lower(ext) in {.mpp,.xml,.xlsx} (import); {.xlsx} (export) |
| Enforced in | UI import/export; CLI |
| On violation | ArgumentOutOfRangeException "Unable to import file: {name}" / "Unable to export file:"; Browser: PlatformNotSupportedException |
| Applies to | [[UC03 Import Project Scenario\|UC03]], [[UC04 Export Project Scenario to Excel\|UC04]], [[SI03.02.MicrosoftProjectImport\|SI03.02]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Files/FileFormatHelper.cs:23-49:GetProjectScenarioImportFormat/GetProjectScenarioExportFormat; src/Zametek.ViewModel.ProjectPlan/Files/FileFormatHelper.cs:72:Extension; src/Zametek.Resource.ProjectPlan/Messages.resx:207; src/Zametek.ProjectPlan.Browser/UnavailableMicrosoftProjectFileImporter.cs:26 |

## BR-103 Node Name And Tag Unique

| Field | Value |
|---|---|
| Category | validation |
| Rule | A new or renamed node name must be non-empty and unique among its siblings; a node tag must be non-empty and unique on that node. Not checked on file load. |
| Formula / condition | !IsNullOrWhiteSpace(name) && name not in siblingNames (case-sensitive) |
| Enforced in | UI (node name / tag dialogs) |
| On violation | field error "Name cannot be empty" / "Name already exists" / "Tag cannot be empty" / "Tag already exists" |
| Applies to | [[ENT-02 Scenario Node\|ENT-02]], [[UC25 Organise Scenarios\|UC25]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/NodeNameViewModel.cs:38-54:ValidateName; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/AddNodeTagViewModel.cs:28-44:ValidateTag; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:622-640:ExistingNodeNames; src/Zametek.Resource.ProjectPlan/Messages.resx:366-375 |

## BR-107 CLI Scenario Selector Match

| Field | Value |
|---|---|
| Category | validation |
| Rule | A CLI/API scenario selector matches a full GUID exactly, else an exact case-insensitive name (file nodes only), else an id prefix. It must match exactly one scenario that has data. |
| Formula / condition | GUID -> id ==; else name (OrdinalIgnoreCase) ; else id "N"-prefix; matches == 1 && Files has NodeId |
| Enforced in | CLI; API |
| On violation | ScenarioSelectionException NoMatch / SeveralMatches / NoScenarioData |
| Applies to | [[ENT-02 Scenario Node\|ENT-02]], [[UC26 Switch Active Scenario\|UC26]] |
| Source | src/Zametek.Engine.ProjectPlan/Miscellaneous/ScenarioSelector.cs:17-66:ResolveScenarioId; src/Zametek.Engine.ProjectPlan/Miscellaneous/ScenarioSelector.cs:125 |

## BR-109 Unreadable Settings Use Defaults

| Field | Value |
|---|---|
| Category | validation |
| Rule | An app settings file that is not valid JSON or has wrong value types is moved to `UserSettings.json.bad` and the app starts with defaults (warning after start). An empty file or unknown version gives defaults. Settings are always written in v0.6.1. |
| Formula / condition | parse fails -> defaults + SetAside(.bad); version unknown -> new AppSettingsModel() |
| Enforced in | desktop start |
| On violation | Log.Error + warning dialog |
| Applies to | [[ENT-13 App Settings\|ENT-13]], [[SI03.08.AppSettingsFiles\|SI03.08]] |
| Source | src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:39-53; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:58-74:ReadSettings; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:111-126:SetAside; src/Zametek.Data.ProjectPlan/Versions.cs:22:AppSettingsLatest |

## BR-111 Severity Values Not Negative

| Field | Value |
|---|---|
| Category | validation |
| Rule | Slack limit, criticality weight and Fibonacci weight of an activity severity must be 0 or more. Checked only when edited in the grid; values from a file or Excel import are not checked. |
| Formula / condition | SlackLimit >= 0; CriticalityWeight >= 0; FibonacciWeight >= 0 |
| Enforced in | UI (severity grid setters) |
| On violation | DataValidationException, cell keeps old value: "Slack Limit must be equal or greater than 0" / "Criticality Weight must be equal or greater than 0" / "Fibonacci Weight must be equal or greater than 0"; import/file load: silent, value accepted |
| Applies to | [[ENT-10 Activity Severity\|ENT-10]], [[UC14 Configure Activity Severities\|UC14]], [[UC03 Import Project Scenario\|UC03]] |
| Source | src/Zametek.ViewModel.ProjectPlan/GraphSettingsManagement/ManagedActivitySeverityViewModel.cs:43-54:SlackLimit; :57-68:CriticalityWeight; :71-82:FibonacciWeight; src/Zametek.Resource.ProjectPlan/Messages.resx:180,189,195 |

- Doc note: docs/zpp.schema.json:357-366 gives no minimum.

## BR-126 Modified Beta Shape Positive

| Field | Value |
|---|---|
| Category | validation |
| Rule | With the Modified Beta-PERT distribution the shape value must be a finite number above 0 (default 4.0). With other distributions the shape is ignored and the run uses 4.0; the summary then stores no shape. |
| Formula / condition | Distribution = ModifiedBetaPert -> IsFinite(shape) && shape > 0 |
| Enforced in | UI (run); CLI / API job |
| On violation | "The shape value must be a number above 0." (src/Zametek.Resource.ProjectPlan/Messages.resx:153); job: SimulationException InvalidSettings |
| Applies to | [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC21 Run Monte Carlo Simulation\|UC21]], [[UC30 Simulate from Command Line\|UC30]], [[UC31 Run Job on Remote Server\|UC31]] |
| Source | src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:310-314,1054-1056; src/Zametek.Engine.ProjectPlan/JobRunner.cs:794-798; src/Zametek.ViewModel.ProjectPlan/Simulation/SimulationAnalyzer.cs:93; LIB Zametek.Maths.Graphs.Compilers/Engines/DurationSampler.cs:14 |

## BR-128 Simulation Thread Count

| Field | Value |
|---|---|
| Category | validation |
| Rule | The job request thread count must be -1 (all processors) or 1 or more. The desktop has no control; it uses -1. |
| Formula / condition | threads = -1 \|\| threads >= 1 |
| Enforced in | CLI / API job |
| On violation | SimulationException InvalidSettings "The number of threads must be -1 (all the processors), or 1 or more." (src/Zametek.Resource.ProjectPlan/Messages.resx:870) |
| Applies to | [[ENT-11 Simulation Settings and Result\|ENT-11]], [[UC30 Simulate from Command Line\|UC30]], [[UC31 Run Job on Remote Server\|UC31]] |
| Source | src/Zametek.Engine.ProjectPlan/JobRunner.cs:800-804; src/Zametek.ViewModel.ProjectPlan/SimulationChartManagement/SimulationChartManagerViewModel.cs:910:MaxDegreeOfParallelism |

## BR-136 Resource Rates Not Negative

| Field | Value |
|---|---|
| Category | validation |
| Rule | Unit cost, unit billing, fixed cost and fixed billing of a resource, and the scenario default unit cost and default unit billing, must be 0 or more. |
| Formula / condition | value >= 0 |
| Enforced in | UI (resource grid, settings fields); not on file load, import or engine |
| On violation | UI: DataValidationException "Unit Cost must be equal to or greater than 0" (same for Unit Billing, Fixed Cost, Fixed Billing); value kept. File / Excel / API: accepted as is. |
| Applies to | [[ENT-06 Resource\|ENT-06]], [[UC10 Maintain Resources\|UC10]] |
| Source | src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:221-275:UnitCost/UnitBilling/FixedCost/FixedBilling; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:602-638:DefaultUnitCost/DefaultUnitBilling; src/Zametek.Resource.ProjectPlan/Messages.resx:219-223 |

- Doc note: docs/zpp.schema.json:466-602 allows negative values.

## BR-168 Tracker Upgrade From 0.3

| Field | Value |
|---|---|
| Category | validation |
| Rule | Loading a 0.3.x file requires every activity to have the same number of trackers. Tracker times are reset to list index, zero % values removed, repeated same-% values kept once (first). Each included old tracker becomes a 100 % booking for each allocated resource, deduplicated per (time, resource, activity). |
| Formula / condition | distinct(trackerCount) <= 1 |
| Enforced in | file load |
| On violation | InvalidOperationException Message_NumberOfTrackersAcrossAllActivitiesNotIdentical, load fails |
| Applies to | [[ENT-05 Activity Tracker\|ENT-05]], [[ENT-07 Resource Tracker\|ENT-07]], [[SI03.01.ProjectFileZpp\|SI03.01]].ProjectFileZpp |
| Source | src/Zametek.Data.ProjectPlan/v0_4_0/Converter.cs:7-20:s_ActivityTrackerEqualityComparer; src/Zametek.Data.ProjectPlan/v0_4_0/Converter.cs:59-87; src/Zametek.Data.ProjectPlan/v0_4_0/Converter.cs:96-165; src/Zametek.Data.ProjectPlan/v0_4_0/Converter.cs:167-184 |
