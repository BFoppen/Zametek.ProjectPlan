# AC-25 Organise Scenarios

Acceptance criteria of [[UC25 Organise Scenarios|UC25]]. Overview: [[ACCEPTANCE]].

## AC-25.01 Create scenario in selected folder

| Field | Value |
|---|---|
| Kind | main |
| Given | project open; folder node selected (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1045-1052) |
| When | Planner chooses New scenario and confirms name "Alpha" |
| Then | File node "Alpha" with new id, CreatedOn = ModifiedOn = now, IsTracked = false, under the folder (selected scenario -> its parent; none -> root); empty scenario stored; project marked updated (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1099-1123) |
| Rules | [[Validations#BR-103 Node Name And Tag Unique\|BR-103]] |
| Evidence | no test |
| Channel | UI |

## AC-25.02 Name empty or already used

| Field | Value |
|---|---|
| Kind | error |
| Given | sibling "Alpha" exists under target parent |
| When | Planner enters "" or "Alpha" in the New / Rename dialog |
| Then | field error "Name cannot be empty" / "Name already exists"; dialog result ignored, node not created or renamed (NodeNameViewModel.cs:38-54; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1068-1074, 1242-1248) |
| Rules | [[Validations#BR-103 Node Name And Tag Unique\|BR-103]] |
| Evidence | no test |
| Channel | UI |

## AC-25.03 Rename loaded scenario

| Field | Value |
|---|---|
| Kind | alternative |
| Given | loaded scenario "Base" selected |
| When | Planner renames it to "Plan B" |
| Then | node name "Plan B"; scenario title setting set to "Plan B"; project marked updated (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1250-1259) |
| Rules | [[Validations#BR-103 Node Name And Tag Unique\|BR-103]] |
| Evidence | no test |
| Channel | UI |

## AC-25.04 Copy then paste with name clash

| Field | Value |
|---|---|
| Kind | alternative |
| Given | scenario "Alpha" (tracked) at root, "Alpha" already exists at destination |
| When | Planner copies and pastes (or Duplicate = copy + paste, src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1482-1486) |
| Then | clone named "Alpha-1" (next "Alpha-2"), new id, IsTracked kept, CreatedOn = paste time, ModifiedOn = source ModifiedOn, scenario and tags deep-cloned (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1573-1582) |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:309:CloneSubtrees_Given_NameClash_Then_TopLevelNameSuffixed; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:230:CloneSubtrees_Given_Copy_Then_CreatedOnResetAndModifiedOnPreserved; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:108:SuggestNodeName_Given_RepeatedClashes_Then_IncrementingSuffix; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:354:CloneSubtrees_Given_Scenario_Then_ScenarioContentDeepCloned; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:381:CloneSubtrees_Given_TaggedNode_Then_TagsCopiedToCloneId |
| Channel | UI |

## AC-25.05 Cut and paste keeps timestamps, reloads moved current scenario

| Field | Value |
|---|---|
| Kind | alternative |
| Given | loaded scenario cut (current edits first saved to tree via BuildProject, src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1406) |
| When | Planner pastes into another folder |
| Then | clone keeps CreatedOn and ModifiedOn; if loaded scenario was moved its clone is loaded; sources removed (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1596-1611); if that load fails, original stays loaded and whole, error shown |
| Rules | [[Constraints#BR-104 Cut Paste Not Into Own Subtree\|BR-104]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:263:CloneSubtrees_Given_Cut_Then_BothTimestampsPreserved; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:286:CloneSubtrees_Given_CutFolder_Then_NestedTimestampsPreserved; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:213:Paste_Given_TheCutOfTheScenarioThatIsLoadedAndALoadThatFails_Then_TheScenarioStaysLoadedAndWhole |
| Channel | UI |

## AC-25.06 Paste cut folder into own subtree

| Field | Value |
|---|---|
| Kind | error |
| Given | folder F1 (contains F3) cut |
| When | Planner pastes with F1 or F3 selected |
| Then | error dialog "Cut nodes cannot be pasted into themselves or their own subfolders"; tree unchanged (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1552-1556) |
| Rules | [[Constraints#BR-104 Cut Paste Not Into Own Subtree\|BR-104]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:194:IsWithinSubtree_Given_RootItself_Then_True; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:201:IsWithinSubtree_Given_DeepDescendant_Then_True; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:222:IsWithinSubtree_Given_VirtualRootDestination_Then_False |
| Channel | UI |

## AC-25.07 Multi-select acts on top-most nodes

| Field | Value |
|---|---|
| Kind | edge |
| Given | folder F1 and its child both selected |
| When | Planner cuts, copies, duplicates or removes |
| Then | only F1 (with subtree) is acted on; duplicates / unknown ids dropped (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1418, 1459, 1537) |
| Rules | [[Constraints#BR-104 Cut Paste Not Into Own Subtree\|BR-104]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:128:SelectTopMostNodes_Given_FolderAndChild_Then_ChildDropped; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:135:SelectTopMostNodes_Given_FolderAndDeepDescendant_Then_DescendantDropped; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeHelperTests.cs:144:SelectTopMostNodes_Given_DuplicateIds_Then_Deduplicated |
| Channel | UI |

## AC-25.08 Remove loaded scenario

| Field | Value |
|---|---|
| Kind | edge |
| Given | 3 scenarios, loaded one selected |
| When | Planner removes it and confirms "Do you wish to delete the 1 selected node(s)?" |
| Then | node gone; most recently modified remaining scenario loaded; other scenarios saved as they were; when none remains a File node "Base" is made at root and loaded (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1333-1383) |
| Rules | [[Constraints#BR-091 Project Always Has A Scenario\|BR-091]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:232:Remove_Given_TheScenarioThatIsLoadedAndALoadThatFails_Then_ASaveWritesTheOthersAsTheyWere ("Base" branch: no test) |
| Channel | UI |

## AC-25.09 Tag add and remove

| Field | Value |
|---|---|
| Kind | alternative |
| Given | one node selected |
| When | Planner adds tag "v1" (empty or existing -> "Tag cannot be empty" / "Tag already exists"), or removes a tag |
| Then | node labels updated; project marked updated (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1700-1703, 1769-1772; AddNodeTagViewModel.cs:28-44) |
| Rules | [[Validations#BR-103 Node Name And Tag Unique\|BR-103]] |
| Evidence | no test |
| Channel | UI |

## AC-25.10 Sort mode and direction

| Field | Value |
|---|---|
| Kind | edge |
| Given | siblings "Alpha" (older), "Alpha" (newer), "Bravo" |
| When | Planner sets sort Name ascending (or CreatedOn / ModifiedOn) |
| Then | order Alpha(older), Alpha(newer), Bravo; Name ties by CreatedOn, time ties by Name in same direction; setting stored in display settings (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1782-1839, 2049-2070) |
| Rules | - |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeSortComparerTests.cs:136:BuildSortComparer_Given_NameAscendingWithDuplicateNames_Then_TiesOrderedByCreatedOnAscending; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeSortComparerTests.cs:83:BuildSortComparer_Given_CreatedOnAscendingWithTiedTimestamps_Then_TiesOrderedByNameAscending; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioNodeSortComparerTests.cs:100:BuildSortComparer_Given_CreatedOnDescendingWithTiedTimestamps_Then_TiesOrderedByNameDescending; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/NodeSortPipelineTests.cs:71:Sort_Given_LateAdds_Then_PlacedAtSortedPosition |
| Channel | UI |
