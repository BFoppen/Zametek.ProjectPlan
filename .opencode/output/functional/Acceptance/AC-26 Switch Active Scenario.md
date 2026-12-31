# AC-26 Switch Active Scenario

Acceptance criteria of [[UC26 Switch Active Scenario|UC26]]. Overview: [[ACCEPTANCE]].

## AC-26.01 Switch to another scenario

| Field | Value |
|---|---|
| Kind | main |
| Given | project with scenarios First (4 activities, loaded) and Second (3 activities) |
| When | Planner selects Second and chooses Select (or double-clicks) |
| Then | current edits saved into tree (BuildProject, src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:954); Second processed and compiled; Second IsLoaded, First not; core has 3 activities; scenario id = Second; project marked updated; title and tracked metrics revised (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:960-986) |
| Rules | [[State#BR-049 Scenario Load Always Compiles\|BR-049]], [[State#BR-048 Unsaved And Stale Flags\|BR-048]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:78:Load_Given_AChangeThatFailsAndThenALoad_Then_TheLoadWorks; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:140:Load_Given_AChangeThatFailsAndAWayBackThatFailsAndThenALoad_Then_TheLoadWorks |
| Channel | UI |

## AC-26.02 Unsaved edits kept without prompt

| Field | Value |
|---|---|
| Kind | alternative |
| Given | First loaded with 1 unsaved added activity (5 activities) |
| When | Planner switches |
| Then | no "unsaved changes" question (commented out, src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:882-893); edits of First written into the tree and kept by a later save |
| Rules | [[State#BR-049 Scenario Load Always Compiles\|BR-049]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:97:Load_Given_EditsThatAreNotSavedAndAFailure_Then_TheEditsAndTheMarkStay |
| Channel | UI |

## AC-26.03 Load fails, previous scenario restored

| Field | Value |
|---|---|
| Kind | error |
| Given | First loaded; Second (or a broken scenario) fails while being processed |
| When | Planner switches to it |
| Then | one error dialog; scenario id, title "First" and 4 activities back; First IsLoaded, target not; not busy; save writes every scenario as it was; with no edits nothing marked updated; with edits the mark stays (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:975-979, RestoreProjectScenario src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:1007) |
| Rules | [[State#BR-049 Scenario Load Always Compiles\|BR-049]], [[State#BR-048 Unsaved And Stale Flags\|BR-048]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:26:Load_Given_AScenarioThatFails_Then_TheCoreHasTheScenarioBeforeAndTheErrorIsShown; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:43:Load_Given_AScenarioThatFails_Then_ASaveWritesEachScenarioAsItWas; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:58:Load_Given_AChangeThatFails_Then_ASaveWritesEachScenarioAsItWas; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:111:Load_Given_NoEditsAndAFailure_Then_NothingIsMarked; test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:200:Load_Given_AScenarioThatFails_Then_TheTitleAndTheTrackedMetricsAreRevised; test/Zametek.View.ProjectPlan.Tests/ProjectScenarioManagement/ScenarioLoadFailureTests.cs:39:Load_Given_AFailure_Then_TheApplicationGoesBackAndASaveWritesBothScenariosWhole |
| Channel | UI |

## AC-26.04 Load fails and restore fails

| Field | Value |
|---|---|
| Kind | error |
| Given | change fails on the way in and on the way back |
| When | Planner switches to Second |
| Then | one error dialog; neither First nor Second loaded; save still writes each scenario as it was; a next load of Second works |
| Rules | [[State#BR-049 Scenario Load Always Compiles\|BR-049]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:122:Load_Given_AChangeThatFailsAndAWayBackThatFails_Then_NoScenarioIsLoadedAndASaveWritesEachAsItWas |
| Channel | UI |

## AC-26.05 Compile timeout on switch

| Field | Value |
|---|---|
| Kind | error |
| Given | compile of Second outlasts watchdog |
| When | Planner switches to Second |
| Then | Second loaded (3 activities, IsLoaded) without new outputs; HasStaleOutputs = true; project marked updated; error dialog after load; Auto Compile off (src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:970-974, 988-991) |
| Rules | [[State#BR-045 Timeout Keeps Previous Results And Turns Auto Compile Off\|BR-045]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:158:Load_Given_ACompilationThatOutlastsTheWatchdog_Then_TheScenarioIsLoadedAndTheErrorIsShown (Auto Compile off: no test here) |
| Channel | UI |

## AC-26.06 Timeout on the way back

| Field | Value |
|---|---|
| Kind | edge |
| Given | First has unsaved edit (5 activities); load of Second fails, restore compile stalls |
| When | Planner switches to Second |
| Then | error shows the load failure message; First back with 5 activities and still marked updated |
| Rules | [[State#BR-045 Timeout Keeps Previous Results And Turns Auto Compile Off\|BR-045]], [[State#BR-049 Scenario Load Always Compiles\|BR-049]] |
| Evidence | test/Zametek.ViewModel.ProjectPlan.Tests/ProjectScenarioManagement/ProjectScenarioManagerLoadFailureTests.cs:177:Load_Given_AFailureAndACompilationThatOutlastsTheWatchdogOnTheWayBack_Then_TheScenarioBeforeIsBack |
| Channel | UI |

## AC-26.07 Folder selected

| Field | Value |
|---|---|
| Kind | edge |
| Given | folder node selected |
| When | Planner looks at Select command |
| Then | Select and double-click load commands disabled (CanExecute = node not null and not folder, src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioManagerViewModel.cs:101-111) |
| Rules | [[Constraints#BR-105 Folders Hold No Scenario\|BR-105]] |
| Evidence | no test |
| Channel | UI |

## AC-26.08 Stored metrics trusted after switch

| Field | Value |
|---|---|
| Kind | edge |
| Given | target scenario file holds metrics block |
| When | switch compiles it |
| Then | stored metrics replace compiled ones; headcount kept compiled if stored Peak null; empty stored resourceMetrics keeps compiled (CoreViewModel.cs:1802-1826) |
| Rules | [[Derivations#BR-050 Stored Metrics Trusted On Load\|BR-050]] |
| Evidence | no test |
| Channel | UI |

## AC-26.09 CLI scenario selection

| Field | Value |
|---|---|
| Kind | alternative |
| Given | plan with Alpha, Beta, folder "Experiments" |
| When | zpp / API job names scenario "beta", an id or id prefix |
| Then | name matched case-insensitively (file nodes only), full id or unique prefix; unknown or folder -> NoMatch; ambiguous -> SeveralMatches; node without file -> NoScenarioData; name beats colliding id prefix (src/Zametek.Engine.ProjectPlan/Miscellaneous/ScenarioSelector.cs:17-66) |
| Rules | [[Validations#BR-107 CLI Scenario Selector Match\|BR-107]], [[Constraints#BR-105 Folders Hold No Scenario\|BR-105]] |
| Evidence | test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/ScenarioSelectorTests.cs:37:ResolveScenarioId_Given_Name_Then_MatchesCaseInsensitively; test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/ScenarioSelectorTests.cs:49:ResolveScenarioId_Given_UnknownName_Then_ThrowsNoMatch; test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/ScenarioSelectorTests.cs:61:ResolveScenarioId_Given_AmbiguousName_Then_ThrowsSeveralMatches; test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/ScenarioSelectorTests.cs:81:ResolveScenarioId_Given_FolderName_Then_ThrowsNoMatch; test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/ScenarioSelectorTests.cs:98:ResolveScenarioId_Given_IdPrefix_Then_Matches; test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/ScenarioSelectorTests.cs:149:ResolveScenarioId_Given_NameCollidingWithIdPrefix_Then_NameWins; test/Zametek.Engine.ProjectPlan.Tests/Miscellaneous/ScenarioSelectorTests.cs:173:ResolveScenarioId_Given_NodeWithoutScenarioFile_Then_ThrowsNoScenarioData |
| Channel | CLI |
