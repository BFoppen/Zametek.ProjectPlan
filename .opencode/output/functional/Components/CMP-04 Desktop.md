---
id: CMP-04
name: Desktop
kind: app-desktop
path: src/Zametek.ProjectPlan.Desktop
---
# CMP-04 Desktop

Overview: [[COMPONENTS]].

## Responsibility
Avalonia classic-desktop head, executable `projectplandotnet`. Supplies the desktop platform services (JSON settings files under the user profile, window-owned dialogs, MS Project import via MPXJ, recovery copies), shows a splash while the container builds, opens a file given as first argument, restores the main window placement, logs to a rolling file and handles unhandled errors (recovery copy before end).

## Parts
| Part | Responsibility | Serves |
|---|---|---|
| Program.cs, App.axaml(.cs) | Entry point, Serilog file sink, global exception handlers, splash + container build, file argument, recovery start/offer, main window placement, close check | [[UC01 Open Project File\|UC01]], [[UC05 Recover Unsaved Work\|UC05]], [[ENT-13 App Settings\|ENT-13]], [[ENT-14 Recovery Copy\|ENT-14]], [[State#BR-108 Recovery Copy Lifecycle\|BR-108]] |
| DesktopPlatformModule.cs | Registers SettingService, DialogService, MicrosoftProjectFileImporter, RecoveryStore, ProjectRecovery | [[SI03.02.MicrosoftProjectImport\|SI03.02]], [[SI03.07.RecoveryCopies\|SI03.07]] |
| Miscellaneous/ | SettingFileHelper (paths under user profile), SettingService (UserSettings.json, DockLayout.json, DataGridLayout.json, recent files) | [[SI03.08.AppSettingsFiles\|SI03.08]], [[ENT-13 App Settings\|ENT-13]], [[Constraints#BR-101 Atomic File Write\|BR-101]], [[Validations#BR-109 Unreadable Settings Use Defaults\|BR-109]], [[Limits#BR-110 Settings Defaults And Limits\|BR-110]] |
| ViewModels/ | SplashViewModel (cancellation of start) | - |
| Views/ | MainWindow, SplashView, StartupFailureWindow (fatal start message) | - |

## Dependencies
- Components: [[CMP-03 Shell|CMP-03 Shell]], [[CMP-10 View|CMP-10 View]], [[CMP-12 ViewModel|CMP-12 ViewModel]]
- External: Avalonia 12.1.6; Avalonia.Desktop 12.1.6; Avalonia.Fonts.Inter 12.1.6; AvaloniaUI.DiagnosticsSupport 2.2.3 (Debug only); ReactiveUI.Avalonia 12.1.2; Serilog 4.4.0; Serilog.Sinks.File 7.0.0

## Public interface
- SettingService: ISettingService on files
- SettingFileHelper: settings/dock/grid/recovery paths

## Serves
- Use cases: [[UC01 Open Project File|UC01]], [[UC05 Recover Unsaved Work|UC05]]
- Integrations: [[SI03.07.RecoveryCopies|SI03.07]], [[SI03.08.AppSettingsFiles|SI03.08]]
- Entities: [[ENT-13 App Settings|ENT-13]], [[ENT-14 Recovery Copy|ENT-14]]
- Rules: [[Limits#BR-044 Compile Timeout|BR-044]], [[Constraints#BR-101 Atomic File Write|BR-101]], [[State#BR-108 Recovery Copy Lifecycle|BR-108]], [[Validations#BR-109 Unreadable Settings Use Defaults|BR-109]], [[Limits#BR-110 Settings Defaults And Limits|BR-110]]

## Tests
- no own test project
- test/Zametek.ViewModel.ProjectPlan.Tests/DesktopManagerStartTests.cs covers the start of managers the desktop builds (view-model side)

## Source
- `src/Zametek.ProjectPlan.Desktop/Zametek.ProjectPlan.Desktop.csproj:3,11:WinExe projectplandotnet`
- `src/Zametek.ProjectPlan.Desktop/Program.cs:20:Main`
- `src/Zametek.ProjectPlan.Desktop/Program.cs:24:CompositionRoot.Configure(new DesktopPlatformModule())`
- `src/Zametek.ProjectPlan.Desktop/Program.cs:27:StartWithClassicDesktopLifetime`
- `src/Zametek.ProjectPlan.Desktop/DesktopPlatformModule.cs:15:DesktopPlatformModule`
- `src/Zametek.ProjectPlan.Desktop/DesktopPlatformModule.cs:28:SettingService`
- `src/Zametek.ProjectPlan.Desktop/DesktopPlatformModule.cs:34:DialogService`
- `src/Zametek.ProjectPlan.Desktop/DesktopPlatformModule.cs:39:MicrosoftProjectFileImporter`
- `src/Zametek.ProjectPlan.Desktop/DesktopPlatformModule.cs:44:RecoveryStore`
- `src/Zametek.ProjectPlan.Desktop/DesktopPlatformModule.cs:47:ProjectRecovery`
- `src/Zametek.ProjectPlan.Desktop/App.axaml.cs:39-44:ConfigureSerilog (logs/app-.log, daily, 7 files)`
- `src/Zametek.ProjectPlan.Desktop/App.axaml.cs:99:UnhandledException`
- `src/Zametek.ProjectPlan.Desktop/App.axaml.cs:131:OnFrameworkInitializationCompleted`
- `src/Zametek.ProjectPlan.Desktop/App.axaml.cs:149:SplashView`
- `src/Zametek.ProjectPlan.Desktop/App.axaml.cs:162:input = Args.FirstOrDefault`
- `src/Zametek.ProjectPlan.Desktop/App.axaml.cs:167:CompositionRoot.Build`
- `src/Zametek.ProjectPlan.Desktop/App.axaml.cs:271:projectRecovery.Start`
- `src/Zametek.ProjectPlan.Desktop/App.axaml.cs:275:OpenProjectFileAsync(input)`
- `src/Zametek.ProjectPlan.Desktop/App.axaml.cs:282-289:Message_UserSettingsNotReadable`
- `src/Zametek.ProjectPlan.Desktop/App.axaml.cs:294:OfferLeftCopiesAsync`
- `src/Zametek.ProjectPlan.Desktop/App.axaml.cs:262:MainWindowPlacementRule.Decide`
- `src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingFileHelper.cs:8-16:constants (APPDATA/HOME, Zametek/.zametek, projectplan.net, UserSettings.json, DockLayout.json, DataGridLayout.json, recovery)`
- `src/Zametek.ProjectPlan.Desktop/Miscellaneous/SettingService.cs:13:SettingService`
