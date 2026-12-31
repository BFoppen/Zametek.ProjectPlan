---
id: CMP-09
name: Resource
kind: resource
path: src/Zametek.Resource.ProjectPlan
---
# CMP-09 Resource

Overview: [[COMPONENTS]].

## Responsibility
Localisable UI and message texts (12 .resx, ~1100 entries) with public strongly typed accessor classes (PublicResXFileCodeGenerator), plus app icon and an image. No culture-specific .resx present (neutral only).

## Parts
| Part | Responsibility | Serves |
|---|---|---|
| *.resx + *.Designer.cs (root) | 12 text tables + generated public accessors | [[SI02.04.OutputOptions\|SI02.04]], [[SI03.03.ExcelScenarioWorkbook\|SI03.03]], [[ENT-01 Project\|ENT-01]], [[ENT-02 Scenario Node\|ENT-02]], [[ENT-03 Scenario\|ENT-03]], BR ids above |
| Icons/ | zpp.ico app icon (embedded, copy always) | - |
| Images/ | project-management.png: not referenced by any build file or code (only credited in README.md:37) | - |

## Dependencies
- Components: -
- External: -

## Public interface
- Messages: error/status texts (295)
- Labels: UI labels (282)
- Menus (115)
- Holidays (86)
- Enums: enum display names (82)
- ToolTips (69)
- Filters: file dialog filters (52)
- Titles (43)
- Reporting: report/xlsx sheet texts (31)
- Suffixes: file suffixes (24)
- Themes (11)
- Symbols (10) - all in namespace Zametek.Resource.ProjectPlan
- Icons/zpp.ico embedded + copied to output

## Serves
- Integrations: [[SI02.04.OutputOptions|SI02.04]], [[SI03.03.ExcelScenarioWorkbook|SI03.03]]
- Entities: [[ENT-01 Project|ENT-01]], [[ENT-02 Scenario Node|ENT-02]], [[ENT-03 Scenario|ENT-03]]
- Rules: [[Derivations#BR-019 Non-Working Day Mode Selects Calendar|BR-019]], [[Derivations#BR-023 Work Starts On Notice|BR-023]], [[Limits#BR-025 Calendar Must Have Working Days|BR-025]], [[Limits#BR-026 Maximum Holiday Count|BR-026]], [[Validations#BR-033 Project Start Required And In Range|BR-033]], [[Limits#BR-034 Dates Within Time Limit Of Start|BR-034]], [[Calculations#BR-036 Constraint Date On Non-Working Day|BR-036]], [[Constraints#BR-057 No Self Dependency|BR-057]], [[Calculations#BR-073 PERT Expected Duration|BR-073]], [[Validations#BR-111 Severity Values Not Negative|BR-111]], [[Limits#BR-125 Simulation Iterations Range|BR-125]], [[State#BR-127 Simulation Needs Compiled Plan With Activities|BR-127]], [[Validations#BR-128 Simulation Thread Count|BR-128]], [[Constraints#BR-135 Simulation Outputs Need A Result|BR-135]], [[Validations#BR-136 Resource Rates Not Negative|BR-136]]

## Tests
- texts asserted from test/Zametek.Engine.ProjectPlan.Tests/JobRunnerSimulationTests.cs:642,693,764,831 and test/Zametek.ProjectPlan.CommandLine.Tests/ProgramCancellationTests.cs:105

## Source
- `src/Zametek.Resource.ProjectPlan/Zametek.Resource.ProjectPlan.csproj:14-18:EmbeddedResource zpp.ico`
- `src/Zametek.Resource.ProjectPlan/Zametek.Resource.ProjectPlan.csproj:83-131:PublicResXFileCodeGenerator`
- `src/Zametek.Resource.ProjectPlan/Messages.Designer.cs:25:Messages`
- `src/Zametek.Resource.ProjectPlan/Labels.Designer.cs:25:Labels`
- `src/Zametek.Resource.ProjectPlan/Tooltips.Designer.cs:25:ToolTips`
- `src/Zametek.Resource.ProjectPlan/Messages.resx:129,138,150`
- `src/Zametek.Resource.ProjectPlan/Labels.resx:819-820:Label_BaseNode`
- `src/Zametek.Resource.ProjectPlan/Suffixes.resx (SI02.04)`
- `src/Zametek.Resource.ProjectPlan/Reporting.resx (SI03.03 sheet names)`

## Notes
- Doc note: .opencode/output/functional/Business_Rules/Calculations.md:123 cites ToolTips.resx ToolTip_ExpectedDuration "(O + 4 ML + P) / 6 rounded to a whole day" (BR-073).
