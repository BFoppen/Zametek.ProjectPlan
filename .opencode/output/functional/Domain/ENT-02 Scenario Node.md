---
id: ENT-02
name: Scenario Node
kind: entity
representations:
  - file: src/Zametek.Data.ProjectPlan/v0_6_0/Projects/ProjectScenarioNodeModel.cs
    symbol: v0_6_0.ProjectScenarioNodeModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_0/Projects/ProjectScenarioTagModel.cs
    symbol: v0_6_0.ProjectScenarioTagModel
    role: storage
  - file: src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioNodeModel.cs
    symbol: ProjectScenarioNodeModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioNodeType.cs
    symbol: ProjectScenarioNodeType {File=0, Folder=1}
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioTagModel.cs
    symbol: ProjectScenarioTagModel {NodeId, Label}
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioFileModel.cs
    symbol: ProjectScenarioFileModel {NodeId, Scenario}
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ManagedNodeViewModel.cs
    symbol: ManagedNodeViewModel / IManagedNodeViewModel
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/NodeNameViewModel.cs
    symbol: NodeNameViewModel (name), AddNodeTagViewModel, RemoveNodeTagViewModel
    role: ui
  - file: src/Zametek.View.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerView.axaml
    symbol: tree + context menu + track toggle
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioNodeHelper.cs
    symbol: ProjectScenarioNodeHelper (sort, names, subtree, clone)
    role: domain
  - file: src/Zametek.Engine.ProjectPlan/Models/ScenarioSummary.cs
    symbol: ScenarioSummary(Path, Id, IsTracked, IsCurrent) - File nodes only
    role: api
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-02 Scenario Node

## Description
An item in the project's scenario tree: either a folder (groups items) or a scenario entry (points to one scenario's data). Holds name, timestamps and the "tracked" flag that puts the scenario on the scenario comparison chart. Labels (tags) are attached per node.

## Identity
Key `Id` GUID (src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioNodeModel.cs:6). Unique within project: PlanCheck duplicateId (PlanCheck.cs:103-119); desktop lookup by id keeps first (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:726 `ContainsKey` skip). Assigned `Guid.NewGuid()` on create file/folder (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1104, 1195) and on every paste clone (copy AND cut) (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1580 idFactory; ProjectScenarioNodeHelper.cs:289). Base scenario node gets `SettingService.ScenarioId` (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1360, 2334, 2403). Scenario data borrows node id: Files[].NodeId = node Id (ProjectScenarioFileModel.cs:6; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1113-1117). CLI/API selector: exact GUID, else case-insensitive exact Name, else hex id prefix >= 4 chars (hyphens ignored); 0 or >1 match -> error (ScenarioSelector.cs:10,17-70,108-126).

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| id | GUID | yes (schema) | new GUID | unique in project | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioNodeModel.cs:6; schema:33-36,67-71 |
| parentId | GUID (folder node id or Project.root) | yes (schema) | Root (top level) | must not form cycle; unknown parent or cycle -> re-parented to Root on desktop load (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:759-784); cut into own subtree blocked (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1552-1556, src/Zametek.Resource.ProjectPlan/Messages.resx:360) | src/Zametek.Common.ProjectPlan/...NodeModel.cs:8; schema:37-41 |
| nodeType | enum {File=0, Folder=1} | yes (schema) | File (0) | value must be 0/1 (PlanCheck FindChoices); fixed after creation (init only, no setter in VM) | src/Zametek.Common.ProjectPlan/...NodeModel.cs:10; src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioNodeType.cs:4; schema:42-49 |
| name | string | no (schema) | "" ; UI suggests "Empty" / "Base" | UI: not empty/whitespace, unique among siblings (same parentId) (NodeNameViewModel.cs:38-54; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:622-640); suggestion adds "-1","-2"... (ProjectScenarioNodeHelper.cs:79-96); paste renames top-level clones only (:341) | src/Zametek.Common.ProjectPlan/...NodeModel.cs:12; src/Zametek.Resource.ProjectPlan/Labels.resx:819,828 |
| createdOn | date-time (DateTimeOffset) | no | local now at create | copy-paste: paste time; cut-paste: source value (ProjectScenarioNodeHelper.cs:300) | src/Zametek.Common.ProjectPlan/...NodeModel.cs:14; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1108 |
| modifiedOn | date-time (DateTimeOffset) | no | local now at create | set to now when node's scenario written back (BuildProject src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2560); clones keep source value | src/Zametek.Common.ProjectPlan/...NodeModel.cs:16; ManagedNodeViewModel.cs:169-177 |
| isTracked | bool | no | false | only File nodes; folder getter returns false, setter throws (Message_CannotTrackProjectScenarioFileFromFolderNode src/Zametek.Resource.ProjectPlan/Messages.resx:354); toggle marks project updated | src/Zametek.Common.ProjectPlan/...NodeModel.cs:18; ManagedNodeViewModel.cs:220-240; schema:57-60 |
| tags[] (label) | list of string, stored in Project.tags as {nodeId,label} | no | none | UI add: not empty/whitespace, unique per node (AddNodeTagViewModel.cs:28-44; src/Zametek.Resource.ProjectPlan/Messages.resx:372,375); display "(a, b)" (ManagedNodeViewModel.cs:287-297) | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioTagModel.cs:6,8; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:517-540 |
| (runtime) isLoaded | bool, not stored | - | false | exactly one node true after load (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:859-876) | ManagedNodeViewModel.cs:254-263 |
| (runtime) isUpdated | bool, not stored | - | false | latched "*" marker on active scenario node; cleared on save (ResetManagedNodes src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2288-2307) | ManagedNodeViewModel.cs:242-252, :430-460 |
| (runtime) scenario | [[ENT-03 Scenario\|ENT-03 Scenario]] or null | - | - | folder cannot hold scenario (throws) | ManagedNodeViewModel.cs:182-196 |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| owner | [[ENT-01 Project\|ENT-01 Project]] | 0..* : 1 | owns | src/Zametek.Common.ProjectPlan/ProjectModel.cs:14 |
| parent | [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] | 0..* : 1 | references | src/Zametek.Common.ProjectPlan/...NodeModel.cs:8; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:768-784 |
| children | [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] | Folder 1 : 0..*; File: none created under it (create/paste on File goes to its parent, PSM:1045-1053,1495-1503) | owns | ProjectScenarioNodeHelper.cs:156-195,325-331 |
| scenario data | [[ENT-03 Scenario\|ENT-03 Scenario]] | File 1 : 0..1 (file), Folder 1 : 0 | owns | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioFileModel.cs:6; schema:48,1561; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1315 |
| tracked metrics | [[ENT-12 Metrics\|ENT-12 Metrics]] | 1 : 0..1 when tracked File with scenario | references | src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1891-1929 |
| current | [[ENT-01 Project\|ENT-01 Project]] | 0..1 node | references | src/Zametek.Common.ProjectPlan/ProjectModel.cs:12 |

## Invariants
- Id unique; ParentId chain ends at Root without cycle (PlanCheck.cs:95-150; desktop repairs src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:759-784).
- Folder has no Files item, no scenario, never tracked (schema:48,1561; ManagedNodeViewModel.cs:190-193,204-207,224-235; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1315 only non-folders removed from Files; ProjectScenarioNodeHelper.cs:315).
- Sibling names unique (UI only, not checked on load) (NodeNameViewModel.cs:49; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:622-640).
- Tag label unique per node, non-empty (UI only) (AddNodeTagViewModel.cs:33-43).
- Paste of cut nodes into own subtree forbidden (ProjectScenarioNodeHelper.cs:203-232; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1552-1556).
- Root is not a node: not in lookup, not in Nodes, its tags not saved (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:389, 2627-2635; schema:21).
- Selection of multi-nodes reduced to top-most so subtree is processed once (ProjectScenarioNodeHelper.cs:104-149).

## Lifecycle
- **create scenario**: dialog name (default "Empty"), parent = selected folder or selected node's parent or Root; new empty scenario (CreateEmptyProjectScenario) + Files item UC25 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1038-1130)
- **create folder**: same dialog, NodeType Folder, no Files item UC25 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1132-1213)
- **create Base**: new project / empty Nodes on load / last scenario deleted / upgrade <=v0.5.0 UC01, UC25 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2332-2351, 2401-2420, 1358-1379; src/Zametek.Data.ProjectPlan/v0_6_0/Converter.cs:26-35)
- **rename**: dialog, sibling-unique; updates scenario title if loaded UC25 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1215-1268)
- **tag add / remove**: dialogs; project marked updated UC25 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1642-1780)
- **track / untrack**: toggle in tree (File only) -> scenario chart, tracked metrics rebuilt UC27 (View axaml:224-225; ManagedNodeViewModel.cs:230-239; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1891-1929)
- **load (switch)**: write current scenario back, then load node's scenario; mark IsLoaded; failure restores previous UC26 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:940-1036)
- **copy / duplicate / paste**: deep clone subtree with new ids, tags, scenario CloneObject; CreatedOn = now; ModifiedOn kept UC25 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1441-1486, 1523-1640; ProjectScenarioNodeHelper.cs:250-347)
- **cut + paste (move)**: clone as copy but keep CreatedOn, then delete sources; loaded scenario re-loaded from its clone (new id) UC25 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1596-1611)
- **delete**: confirm; removes subtree, Files, tags; if loaded scenario removed -> load most recently modified remaining scenario, else new Base UC25 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1270-1390)
- **modified**: ModifiedOn = now when loaded scenario written back (save, switch, cut/copy, import) UC02, UC26 (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2555-2570)
- **sort**: display: Name / CreatedOn / ModifiedOn, asc/desc, ties broken by CreatedOn (Name mode) or Name UC25 (ProjectScenarioNodeHelper.cs:49-73; axaml:151-180)

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC25 Organise Scenarios\|UC25]] | create, rename, delete, cut/copy/paste/duplicate, tags, sort |
| [[UC26 Switch Active Scenario\|UC26]] | load node, sets Project.current |
| [[UC27 Compare Tracked Scenarios\|UC27]] | isTracked selects nodes for TrackedMetricsSet (path "A > B") |
| [[UC01 Open Project File\|UC01]] | nodes read/written in project file |
| [[UC02 Save Project File\|UC02]] | nodes read/written in project file |
| [[UC03 Import Project Scenario\|UC03]] | import replaces scenario of current node, same id and title (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2460-2492) |
| [[UC28 Compile Project from Command Line\|UC28]] | `--scenario` selector by id/name/prefix; tracked scenarios compiled for chart (src/Zametek.Engine.ProjectPlan/JobRunner.cs:273-279,300-310) |
| [[UC31 Run Job on Remote Server\|UC31]] | `--scenario` selector by id/name/prefix; tracked scenarios compiled for chart (src/Zametek.Engine.ProjectPlan/JobRunner.cs:273-279,300-310) |
| [[UC33 Submit Compile Job via API\|UC33]] | `--scenario` selector by id/name/prefix; tracked scenarios compiled for chart (src/Zametek.Engine.ProjectPlan/JobRunner.cs:273-279,300-310) |
| [[SI01.02.ListScenarios\|SI01.02]] | ScenarioSummary(Path with folder names joined by Symbol_PathSeparator, Id, IsTracked, IsCurrent) for File nodes (ScenarioSelector.cs:72-106) |
| [[SI02.03.ListScenariosCommand\|SI02.03]] | ScenarioSummary(Path with folder names joined by Symbol_PathSeparator, Id, IsTracked, IsCurrent) for File nodes (ScenarioSelector.cs:72-106) |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | Nodes / Tags arrays |

## Notes
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_0/Projects/ProjectScenarioNodeModel.cs` `v0_6_0.ProjectScenarioNodeModel`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_0/Projects/ProjectScenarioTagModel.cs` `v0_6_0.ProjectScenarioTagModel`
- Implementation: `src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioNodeModel.cs` `ProjectScenarioNodeModel`
- Doc note: schema:48 "(0: File, 1: Folder)" and PROJECT-FILE.md:56 match code enum (ProjectScenarioNodeType.cs:6-7).
- Doc note: PROJECT-FILE.md:136 "times of the nodes are moments, and the schedule does not use them" - code: used only for sort/tie-break, "most recently modified" choice after delete (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1334-1337), and save order (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:2576). Consistent.
- Two path separators: CLI listing uses `Symbol_PathSeparator` (ScenarioSelector.cs:105); tracked metrics path uses literal " > " (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1948). Value of Symbol_PathSeparator not read.
- Sibling-name uniqueness and tag uniqueness are UI-only; a file can hold duplicates (no check in PlanCheck.cs).
- CLI name selector is case-insensitive and ignores folders (File nodes only), so two scenarios with same name in different folders -> "several match" error (ScenarioSelector.cs:21,33,49-56).
