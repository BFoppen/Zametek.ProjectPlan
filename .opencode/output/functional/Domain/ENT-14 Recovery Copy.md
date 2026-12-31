---
id: ENT-14
name: Recovery Copy
kind: entity
representations:
  - file: src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs
    symbol: RecoveryCopyModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs
    symbol: RecoveryCopyReasons
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs
    symbol: WriteCopyAsync
    role: storage
  - file: src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs
    symbol: "`<sessionId>.json` = info file (ProjectFile, Title, WrittenAt, Reason), unversioned JSON, indented"
    role: storage
  - file: src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs
    symbol: "`<sessionId>.lock` = session lock, opened `FileShare.None`, `DeleteOnClose`"
    role: storage
  - file: src/Zametek.ViewModel.ProjectPlan/Files/FileStreamHelper.cs
    symbol: TemporaryExtension
    role: storage
  - file: src/Zametek.Contract.ProjectPlan/Miscellaneous/IRecoveryStore.cs
    symbol: "`IRecoveryStore` (file store), `IProjectRecovery` (policy)"
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs
    symbol: "`RecoveryStore` (files), `ProjectRecovery` (timer, offer, end)"
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs
    symbol: Choice dialog title `Title_RecoveryCopy`, text `Message_RecoveryCopyFound`, buttons Open / Not Now / Delete; menu Settings > `Menu_KeepRecoveryCopy`
    role: ui
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-14 Recovery Copy

## Description
A recovery copy is a project file (`.zpp`) the desktop app keeps apart from user files, so unsaved work survives a run that ends before a save (crash, kill, unhandled error). Each run (session) has at most one copy; it records which project it is of, when and why it was written. Desktop only; `zpp` CLI, server and Browser keep none. (src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs:3-6; src/Zametek.Contract.ProjectPlan/Miscellaneous/IRecoveryStore.cs:5-8; docs/ARCHITECTURE.md:649)

## Identity
-

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| filename | text (path) | yes | `""` | Set by store to `<folder>/<sessionId>.zpp`; on read = enumerated `*.zpp` path; `Remove` only deletes in store folder by base name | src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs:11; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:83; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:130; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:139-143 |
| projectFile | text (path) | no | `""` | Empty when title blank or not bound to filename; else `ProjectDirectory/<title>.zpp` | src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs:14; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:377-386:ProjectFile |
| title | text | no | `""` | = `ISettingService.ProjectTitle` at write | src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs:17; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:337 |
| writtenAt | date-time with offset (DateTimeOffset) | yes | default(DateTimeOffset) | Written as local now; stored ISO 8601 round-trip `"o"`; on read missing/unparseable -> last write time UTC of `.zpp` | src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs:19; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:342; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:211; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:226, 246-248 |
| reason | text (enum-like) | yes on write | `""` | One of `interval`, `error`, `opened` (never translated); `WriteCopyAsync` rejects null/blank; read missing -> `""` | src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs:21-41; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:157; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:245 |
| content | project ([[ENT-01 Project\|ENT-01 Project]] project file, v0.6.2) | yes | - | Built via `BuildProjectCopyAsync` (no save side effects: no busy state, scenario time / display orders only in copy); whole file buffered before write | src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:346-350; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:76-78; docs/ARCHITECTURE.md:653; PRT:146, 164, 182 |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| copy of | [[ENT-01 Project\|ENT-01 Project]] | 0..1 copy per run : 1 open project (copy holds full project snapshot) | owns | src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:338-350; src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs:14; src/Zametek.Contract.ProjectPlan/Miscellaneous/IRecoveryStore.cs:6 |
| controlled by | [[ENT-13 App Settings\|ENT-13 App Settings]] | 1 : 1 | references | `src/Zametek.Common.ProjectPlan/Settings/AppSettingsModel.cs:38`; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:135; `src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingService.cs:314-324` |
| contains | [[ENT-02 Scenario Node\|ENT-02 Scenario Node]] | as in project file | owns | src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:347-349 |

## Invariants
- At most one copy per session; new write replaces old atomically (temp + swap); failed write keeps previous copy - src/Zametek.Contract.ProjectPlan/Miscellaneous/IRecoveryStore.cs:6, 24; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:76-91; src/Zametek.ViewModel.ProjectPlan/Files/FileStreamHelper.cs:64-70; test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:72, 87
- Write order: `.zpp` first, then `.json`; delete order: `.zpp` first, `.json` last -> never an info file without copy - src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:85-88; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:103-105
- Copy of an alive session (lock held) or own session is never a "left copy" - src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:124-128; test/Zametek.ViewModel.ProjectPlan.Tests/Recovery/ProjectRecoveryTests.cs:145, 162
- Copy exists only while plan has changes: `ProjectHasChanges` -> false deletes copy at once (save, close project, accepted close) - src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:390-397:OnMainPropertyChanged; docs/ARCHITECTURE.md:655; PRT:263
- Interval copy only if `KeepRecoveryCopy` && `ProjectHasChanges` && revisions (scenario, project) differ from last copy - src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:134-140; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:330-331; PRT:30, 75, 89, 111
- Interval copy written but plan lost changes during write -> copy removed; `error`/`opened` copies kept regardless - src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:363-370; PRT:295
- Explicit `WriteCopyAsync(reason)` ignores setting and revisions - src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:155-181; PRT:235
- One write at a time (gate); interval skipped if a write runs - src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:42, 126-130
- After `End`: no new copy; `End(keepCopy:false)` waits <= 5 s (`EndWait`) for running write then deletes; late write deletes its own copy - src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:84, 242-284, 352-358; PRT:589, 636, 668
- Copy is not a save: project change marks stay; user file untouched until user saves; opened copy has title NOT bound to filename so Save asks where - docs/ARCHITECTURE.md:651; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1370-1386; PRT:357, 422
- Reason values never translated - src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs:25-27
- Write/IO errors logged, never thrown to user (interval, explicit, delete, find) - src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:105-109, 144-148, 172-176, 191-195, 406-409, 437-440

## Lifecycle
- **App start**: `Start`: lock file, 5-min timer (`Interval`) UC05 (src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:25, 88-117; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:272)
- **Every 5 min with unsaved changes**: Write copy reason `interval` UC05 (any editing UC07-UC14, UC23-UC25 triggers changes) (src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:116, 119-153)
- **Unhandled UI exception**: Write copy reason `error` (wait <= 15 s), error dialog, exit code 1, copy kept UC05 (src/Zametek.ProjectPlan.Desktop/App.axaml.cs:225-241; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:187; oq-2-answers.md (UnhandledErrorHandler:23, 150-173))
- **Non-UI terminating exception**: `s_KeepCopyBeforeTheEnd` writes `error` copy (<= 15 s), no message UC05 (src/Zametek.ProjectPlan.Desktop/App.axaml.cs:99-107; src/Zametek.ProjectPlan.Desktop/App.axaml.cs:234-241)
- **Save / close project / accepted app close**: `ProjectHasChanges` false -> copy deleted UC02, UC05 (src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:390-397; MVM save path (uc01-02.md))
- **App exit normal**: `End(keepCopy:false)` deletes copy, releases lock UC05 (src/Zametek.ProjectPlan.Desktop/App.axaml.cs:185-187; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:262-283)
- **App exit after error**: `End(keepCopy:true)`: copy stays; lock released -> copy becomes "left" UC05 (src/Zametek.ProjectPlan.Desktop/App.axaml.cs:187; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:283; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:261-269)
- **Next start: left copies found**: `FindLeftCopies` (removes dead `.tmp`), newest first; ask per copy UC05 (src/Zametek.ProjectPlan.Desktop/App.axaml.cs:296; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:183-240; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:110-134)
- **Choice Open**: `OpenRecoveryCopyAsync` loads copy (upgrade + holiday check, process project), sets path unbound, marks updated; write own copy reason `opened`, then remove left copy; stop asking UC05 (src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:215-226; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1353-1388)
- **Open fails**: Error dialog, project reset, copy stays; next copy asked UC05 (src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1390-1399; PRT:518)
- **Choice Delete**: Remove `.zpp` + `.json` of that copy UC05 (src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:229-232; src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:136-144)
- **Not Now / dialog closed**: Copy stays, asked at next start UC05 (src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:233-235; PRT:451)
- **Toggle Settings > Keep Recovery Copy**: Interval copies on/off (error/opened unaffected) UC05 (src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:218, 522, 1030-1041; src/Zametek.ViewModel.ProjectPlan/Recovery/ProjectRecovery.cs:135)

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC05 Recover Unsaved Work\|UC05]] | Whole lifecycle: write, offer, open/keep/delete, toggle setting |
| [[UC02 Save Project File\|UC02]] | Save clears change marks -> copy deleted; opened copy forces Save As dialog |
| [[UC01 Open Project File\|UC01]] | Copy read with same open pipeline (`m_ProjectFileOpen.OpenProjectFileAsync`, src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1362) |
| [[SI03.07.RecoveryCopies\|SI03.07]] | The three files per session in recovery folder |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | Copy content format (zpp v0.6.2) |

## Notes
- Implementation: `src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs` `RecoveryCopyModel`
- Implementation: `src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs` `RecoveryCopyReasons`
- Implementation: `src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs` `WriteCopyAsync`
- Doc note: domain-src-3.md:40 says recovery copies are "same entity, no own noun" (`ent:project-file`). Code has own record `RecoveryCopyModel` with own attributes (src/Zametek.Common.ProjectPlan/Projects/RecoveryCopyModel.cs:8) and an own info file; content is [[ENT-01 Project|ENT-01 Project]] project file.
- Doc note: none in `docs/zpp.schema.json` (no recovery terms; info `.json` has no schema, unversioned, src/Zametek.ViewModel.ProjectPlan/Recovery/RecoveryStore.cs:205-217).
- Note: `KeepRecoveryCopy` absent in v0_6_0 settings: `FromV0_6_0ToCurrent` ignores it (`src/Zametek.Data.ProjectPlan/VersionMapper.cs:795-797`) -> default `true` after upgrade from v0_6_0 (see [[ENT-13 App Settings|ENT-13 App Settings]]).
- Note: Open of a left copy has no `ProjectHasChanges` prompt; command-line file opened before the offer can be replaced (src/Zametek.ProjectPlan.Desktop/App.axaml.cs:274-296; src/Zametek.ViewModel.ProjectPlan/MainViewModel.cs:1353-1389) - from bp01.md.
- Note: docs/ARCHITECTURE.md:671 says exception in `DispatcherTimer.Tick` does not reach the handler -> no `error` copy in that case (TODO.md).
- TBD: none.
