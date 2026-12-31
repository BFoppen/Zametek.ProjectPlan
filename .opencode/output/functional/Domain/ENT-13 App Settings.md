---
id: ENT-13
name: App Settings
kind: aggregate-root
representations:
  - file: src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs
    symbol: AppSettingsModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Settings/WindowPlacementModel.cs
    symbol: WindowPlacementModel
    role: domain
  - file: src/Zametek.Data.ProjectPlan/v0_6_1/Settings/AppSettingsModel.cs
    symbol: v0_6_1.AppSettingsModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_1/Settings/WindowPlacementModel.cs
    symbol: v0_6_1.WindowPlacementModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_0/Settings/AppSettingsModel.cs
    symbol: v0_6_0 / v0_4_4 / v0_4_1 / v0_3_0 AppSettingsModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/Versions.cs
    symbol: AppSettingsLatest
    role: domain
  - file: src/Zametek.Contract.ProjectPlan/Miscellaneous/ISettingService.cs
    symbol: ISettingService
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs
    symbol: SettingServiceBase
    role: domain
  - file: src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingService.cs
    symbol: SettingService
    role: domain
  - file: src/Zametek.ProjectPlan.Browser/BrowserSettingService.cs
    symbol: BrowserSettingService
    role: domain
  - file: src/Zametek.Engine.ProjectPlan/Miscellaneous/SettingService.cs
    symbol: SettingService (internal)
    role: api
  - file: src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs
    symbol: MainViewModel / CoreViewModel Default* + SelectedTheme + KeepRecoveryCopy; menu items
    role: ui
  - file: src/Zametek.Engine.ProjectPlan/JobRunner.cs
    symbol: none (CLI/API pass the timeout per job, not via this entity)
    role: api
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-13 App Settings

## Description
Per-user, per-installation preferences of the desktop app: last project folder, defaults for the display settings of a new scenario, theme, recently opened files, compile time budget, recovery-copy switch and main-window placement. Not part of a project file; one instance per user (desktop: `UserSettings.json`). Browser and engine/CLI hosts hold it in memory only.

## Identity
No key. Singleton per user profile / host instance; identified by file path `SettingsFilename` (src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:144). Created in service ctor with `Version = AppSettingsLatest` (SettingServiceBase.cs:31-34).

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| version | string | yes | "0.6.1" (AppSettingsLatest) | selects reader; known: 0.3.0, 0.4.1, 0.4.4, 0.6.0, 0.6.1; unknown/missing -> all defaults | src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs:10; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:68-108 |
| projectDirectory | string (path) | no | "" | getter falls back to MyDocuments when blank or not existing (desktop, engine); set from dir of opened/saved file; browser returns stored value | src/Zametek.Common.ProjectPlan/...AppSettingsModel.cs:12; src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingService.cs:141-158; src/Zametek.ViewModel.ProjectPlan/.../SettingServiceBase.cs:273-276 |
| defaultShowDates | boolean | no | false | default for ShowDates of new scenario | src/Zametek.Common.ProjectPlan/...:14; src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioHelper.cs:547 |
| defaultUseClassicDates | boolean | no | false | menu enabled only when defaultShowDates | src/Zametek.Common.ProjectPlan/...:16; src/Zametek.View.ProjectPlan./MainView.axaml:188-189 |
| defaultNonWorkingDayMode | enum NonWorkingDayMode {None, Weekends, CustomCalendar} | no | None (enum default) | from v0.4.4 `DefaultUseBusinessDays`: true->Weekends, false->None | src/Zametek.Common.ProjectPlan/...:18; src/Zametek.Common.ProjectPlan/Other/NonWorkingDayMode.cs:4-9; src/Zametek.Data.ProjectPlan/VersionMapper.cs:715-716,799 |
| defaultHideCost | boolean | no | false |  | src/Zametek.Common.ProjectPlan/...:20 |
| defaultHideBilling | boolean | no | false |  | src/Zametek.Common.ProjectPlan/...:22 |
| selectedTheme | string | no | "" | UI offers Default, Light, Dark, Aquatic, Desert, Dusk, NightSky (resource names); no validation on load | src/Zametek.Common.ProjectPlan/...:24; src/Zametek.View.ProjectPlan./MainView.axaml:238-268 |
| maxRecentProjectFilePaths | integer | no | 10 | read-only in service (file-edit only); engine returns 0 | src/Zametek.Common.ProjectPlan/...:26; src/Zametek.ProjectPlan.Desktop/.../SettingService.cs:290-296; src/Zametek.Engine.ProjectPlan/Miscellaneous/SettingService.cs:191 |
| recentProjectFilePaths | list of string (paths) | no | [] | newest first, normalised full path, distinct (case-insens. Win/mac, case-sens. Linux), blanks skipped, capped at max; null in file -> [] | src/Zametek.Common.ProjectPlan/...:28; src/Zametek.ViewModel.ProjectPlan/Files/RecentProjectFileHelper.cs:18-91; src/Zametek.ProjectPlan.Desktop/.../SettingService.cs:346-391 |
| compilationTimeoutMilliseconds | integer (ms) | no | 5000 (`DefaultCompilationTimeoutMilliseconds`) | <=0 = no limit; no UI, file-edit only; shared with CLI `--compile-timeout` default | src/Zametek.Common.ProjectPlan/...:8,34; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/CompilationTimeoutHelper.cs:31-36 |
| keepRecoveryCopy | boolean | no | true | missing in older file -> true; only desktop reads it | src/Zametek.Common.ProjectPlan/...:38; src/Zametek.ViewModel.ProjectPlan/.../SettingServiceBase.cs:224-226 |
| mainWindowPlacement | WindowPlacementModel? | no | null | null = window system decides | src/Zametek.Common.ProjectPlan/...:42 |
| mainWindowPlacement.x / .y | number (double, physical px) | yes if placement | 0 | must be finite and round into int range, else ignored | src/Zametek.Common.ProjectPlan/Settings/WindowPlacementModel.cs:15-17; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/MainWindowPlacementRule.cs:98-105,196-199 |
| mainWindowPlacement.width / .height | number (double, DIP, client area) | yes if placement | 0 | finite and >0, else ignored; clamped to screen working area at start | WindowPlacementModel.cs:19-21; MainWindowPlacementRule.cs:146-147 |
| mainWindowPlacement.isMaximized | boolean | no | false |  | WindowPlacementModel.cs:23 |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| default display settings for new scenario | [[ENT-03 Scenario\|ENT-03 Scenario]] | 1 : 0..* | references | src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioHelper.cs:545-552; src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:121-125; src/Zametek.ViewModel.ProjectPlan/Files/MicrosoftProjectFileImporter.cs:256-260 |
| recent project files | [[ENT-01 Project\|ENT-01 Project]] | 1 : 0..10 | references | src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs:26-28 |
| recovery copy switch | [[ENT-14 Recovery Copy\|ENT-14 Recovery Copy]] | 1 : 0..* | references | src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:135 |

## Invariants
- Desktop: every setter replaces the in-memory record (`with`) and rewrites the whole file atomically (temp + replace); `NullValueHandling.Ignore` (null placement omitted). src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingService.cs:92-137
- File always written in latest format v0.6.1 (`Converter.Format`). src/Zametek.ProjectPlan.Desktop/.../SettingService.cs:129
- Unreadable file (bad JSON / wrong types): app starts with defaults, file moved to `UserSettings.json.bad` (overwrite), error logged, warning dialog after start. Empty file -> defaults, no move. src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:39-65,113-126; src/Zametek.ProjectPlan.Desktop/.../SettingService.cs:49-56; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:283-289
- Unknown/missing version -> `new AppSettingsModel()` (all defaults, Version ""). SettingServiceBase.cs:73-74
- Older versions upgraded; fields new in v0.6.1 (max/recent paths, timeout, KeepRecoveryCopy, MainWindowPlacement) take defaults. src/Zametek.Data.ProjectPlan/VersionMapper.cs:785-797
- Recent list: newest first, no duplicates under platform comparer, length <= MaxRecentProjectFilePaths (Max(0,max)). src/Zametek.ViewModel.ProjectPlan/Files/RecentProjectFileHelper.cs:36-64
- CompilationTimeout <= 0 disables watchdog. src/Zametek.ViewModel.ProjectPlan/Miscellaneous/CompilationTimeoutHelper.cs:33-35
- Placement only applied if usable and >= 100 DIP of 30-DIP title strip on one screen; size clamped to working area. src/Zametek.ViewModel.ProjectPlan/Miscellaneous/MainWindowPlacementRule.cs:88-165
- Thread-safe: all writes under lock. src/Zametek.ProjectPlan.Desktop/.../SettingService.cs:18,121
- Browser/engine: nothing persisted; engine recents inert, Max=0. src/Zametek.ProjectPlan.Browser/BrowserSettingService.cs:10-22; src/Zametek.Engine.ProjectPlan/Miscellaneous/SettingService.cs:6,188-205

## Lifecycle
- **projectDirectory, recent (record)**: UC01 Open, UC02 Save (src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:724-725,793-794)
- **recent (remove failed entry / clear)**: UC01 (alt flow / Clear Recent) (src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1463,1485)
- **projectDirectory (from recovery copy)**: UC05 (src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1376)
- **keepRecoveryCopy**: UC05 (ToggleKeepRecoveryCopyCommand) (src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1030-1041; src/Zametek.View.ProjectPlan./MainView.axaml:281-287)
- **default display toggles, default non-working-day mode**: menu commands (no UC: app settings out of scope) (src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:204,497-505; src/Zametek.View.ProjectPlan./MainView.axaml:179-231)
- **selectedTheme**: menu (no UC) (src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:967-977; src/Zametek.View.ProjectPlan./MainView.axaml:238-268)
- **mainWindowPlacement**: window close (no UC) (src/Zametek.ProjectPlan.Desktop/App.axaml.cs:433-445)
- **compilationTimeoutMilliseconds**: hand edit of file only (desktop); job request (engine) (src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs:30-33; src/Zametek.Engine.ProjectPlan/JobRunner.cs:228)

## Used in
| Use Case / Integration | How |
|---|---|
| [[SI03.08.AppSettingsFiles\|SI03.08]] | persisted as UserSettings.json |
| [[UC01 Open Project File\|UC01]] | Recent list source; dir + recent updated |
| [[UC02 Save Project File\|UC02]] | dir + recent updated |
| [[UC03 Import Project Scenario\|UC03]] | MS Project import uses Default* display values (MicrosoftProjectFileImporter.cs:256-260) |
| [[UC05 Recover Unsaved Work\|UC05]] | KeepRecoveryCopy gates copies (ProjectRecovery.cs:135) |
| [[UC13 Maintain Holidays and Working Days\|UC13]] | DefaultNonWorkingDayMode = app-wide default |
| [[UC15 Compile Schedule\|UC15]] | CompilationTimeoutMilliseconds budget (CoreViewModel.cs:2313,2405; Services/GraphCompilationService.cs:66) |
| [[UC25 Organise Scenarios\|UC25]] | new scenario gets Default* display values (ProjectScenarioHelper.cs:545-552) |
| [[UC28 Compile Project from Command Line\|UC28]] | in-memory instance; timeout from job request, default 5000 shared const |
| [[UC33 Submit Compile Job via API\|UC33]] | in-memory instance; timeout from job request, default 5000 shared const |

## Notes
- Implementation: `src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs` `AppSettingsModel`
- Implementation: `src/Zametek.Common.ProjectPlan/Settings/WindowPlacementModel.cs` `WindowPlacementModel`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_1/Settings/AppSettingsModel.cs` `v0_6_1.AppSettingsModel`
- Doc note: .opencode/output/functional/INVENTORY.md:141 app settings out of scope as UCs; code confirms only menu/close triggers for theme, defaults, placement.
- Doc note: docs/COMMAND-LINE.md:128 says desktop reads `CompilationTimeoutMilliseconds` from settings file - matches code.
- Doc note: SI03.08 lists DockLayout/DataGridLayout with this file; code keeps them separate (not in AppSettingsModel).
- Browser: `MaxRecentProjectFilePaths` comes from base model default (10); other values page-lifetime only (src/Zametek.ProjectPlan.Browser/BrowserSettingService.cs:191).
- No TBD: all attributes resolved in code. Theme value set not validated on load (unknown theme string accepted as-is; effect on theme apply not traced).
- CompilationTimeoutMilliseconds is an internal setting, not a user-facing option (evidence: user, Q-04).
