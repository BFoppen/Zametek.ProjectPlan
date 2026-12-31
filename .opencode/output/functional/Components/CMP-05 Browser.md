---
id: CMP-05
name: Browser
kind: app-browser
path: src/Zametek.ProjectPlan.Browser
---
# CMP-05 Browser

Overview: [[COMPONENTS]].

## Responsibility
Experimental Avalonia WebAssembly head (single-view lifetime mounted into div "out"). Supplies browser stand-ins for the platform services: in-memory settings for the page lifetime, MessageBox.Avalonia popups, and an MS Project importer that throws PlatformNotSupportedException. File open/save dialogs throw NotSupportedException; File | Exit hidden; logs to the browser console.

## Parts
| Part | Responsibility | Serves |
|---|---|---|
| Program.cs, App.axaml(.cs) | WASM entry, rendering modes, service worker, console logging, global handlers, root MainView build, startup failure text | - |
| BrowserPlatformModule.cs | Registers BrowserSettingService, BrowserDialogService, UnavailableMicrosoftProjectFileImporter | [[SI03.02.MicrosoftProjectImport\|SI03.02]] |
| BrowserSettingService.cs | In-memory settings, dock/grid layouts, recent paths (lost on reload) | [[ENT-13 App Settings\|ENT-13]] |
| BrowserDialogService.cs | Message boxes as popups; file dialogs and choice dialog unsupported | - |
| UnavailableMicrosoftProjectFileImporter.cs | MS Project import refused (no IKVM WASM runtime) | [[SI03.02.MicrosoftProjectImport\|SI03.02]], [[Validations#BR-100 Import And Export File Extensions\|BR-100]] |
| wwwroot/ | index.html (div out), main.js (dotnet runtime start) | - |

## Dependencies
- Components: [[CMP-03 Shell|CMP-03 Shell]], [[CMP-10 View|CMP-10 View]], [[CMP-12 ViewModel|CMP-12 ViewModel]]
- External: Autofac 9.3.4; Avalonia 12.1.6; Avalonia.Browser 12.1.6; Avalonia.Fonts.Inter 12.1.6; MessageBox.Avalonia 12.1.0; ReactiveUI.Avalonia 12.1.2; Serilog 4.4.0; Serilog.Sinks.Console 6.1.1; SkiaSharp.NativeAssets.WebAssembly 3.119.4

## Public interface
- BrowserSettingService: in-memory ISettingService (also reused by View tests)
- UnavailableMicrosoftProjectFileImporter: IMicrosoftProjectFileImporter that refuses

## Serves
- Integrations: [[SI03.02.MicrosoftProjectImport|SI03.02]]
- Entities: [[ENT-13 App Settings|ENT-13]]
- Rules: [[Validations#BR-100 Import And Export File Extensions|BR-100]]

## Tests
- no own test project
- test/Zametek.View.ProjectPlan.Tests compiles in BrowserSettingService.cs and UnavailableMicrosoftProjectFileImporter.cs (csproj:34-35) as the headless test platform

## Source
- `src/Zametek.ProjectPlan.Browser/Zametek.ProjectPlan.Browser.csproj:1,4:Microsoft.NET.Sdk.WebAssembly net10.0-browser`
- `src/Zametek.ProjectPlan.Browser/Program.cs:14:Main`
- `src/Zametek.ProjectPlan.Browser/Program.cs:19:CompositionRoot.Configure(new BrowserPlatformModule())`
- `src/Zametek.ProjectPlan.Browser/Program.cs:22:StartBrowserAppAsync("out")`
- `src/Zametek.ProjectPlan.Browser/Program.cs:28-32:RenderingMode WebGL2/WebGL1/Software2D`
- `src/Zametek.ProjectPlan.Browser/Program.cs:44:RegisterAvaloniaServiceWorker`
- `src/Zametek.ProjectPlan.Browser/BrowserPlatformModule.cs:19-31:registrations`
- `src/Zametek.ProjectPlan.Browser/BrowserSettingService.cs:23:BrowserSettingService`
- `src/Zametek.ProjectPlan.Browser/BrowserSettingService.cs:45-46:base(string.Empty) no file system`
- `src/Zametek.ProjectPlan.Browser/BrowserDialogService.cs:26:BrowserDialogService`
- `src/Zametek.ProjectPlan.Browser/BrowserDialogService.cs:62:ShowChoiceAsync throws`
- `src/Zametek.ProjectPlan.Browser/BrowserDialogService.cs:204-213:Open/Save dialogs -> UnsupportedFileDialogAsync`
- `src/Zametek.ProjectPlan.Browser/UnavailableMicrosoftProjectFileImporter.cs:26:ImportMicrosoftProjectFile`
- `src/Zametek.ProjectPlan.Browser/App.axaml.cs:58:ConfigureSerilog`
- `src/Zametek.ProjectPlan.Browser/App.axaml.cs:68:ISingleViewApplicationLifetime`
- `src/Zametek.ProjectPlan.Browser/App.axaml.cs:91:CanExit = false`
- `src/Zametek.ProjectPlan.Browser/wwwroot/index.html:32:div out`
- `src/Zametek.ProjectPlan.Browser/wwwroot/main.js:19:runMain`

## Notes
- Doc note: INVENTORY.md:23 calls the browser head experimental; code confirms open/save are not available (BrowserDialogService.cs:204-213) and settings are not persisted across reloads (BrowserSettingService.cs:16-21).
