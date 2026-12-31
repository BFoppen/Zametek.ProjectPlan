---
id: ENT-06
name: Resource
kind: entity
representations:
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Resources/ResourceModel.cs
    symbol: ResourceModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Settings/ResourceSettingsModel.cs
    symbol: ResourceSettingsModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/VersionMapper.cs
    symbol: VersionMapper FromCurrentToV0_6_2 / FromV0_6_2ToCurrent
    role: storage
  - file: src/Zametek.Common.ProjectPlan/Resources/ResourceModel.cs
    symbol: ResourceModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Settings/ResourceSettingsModel.cs
    symbol: ResourceSettingsModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Resources/UpdateResourceModel.cs
    symbol: UpdateResourceModel (value + IsXxxEdited flags)
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Resources/TargetResourceModel.cs
    symbol: TargetResourceModel (Id, Name)
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/ProjectPlanMapper.cs
    symbol: ToResource
    role: api
  - file: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs
    symbol: ManagedResourceViewModel (row) / IManagedResourceViewModel
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs
    symbol: ResourceSettingsManagerViewModel (grid, commands)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceEditViewModel.cs
    symbol: ResourceEditViewModel (bulk edit dialog)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ResourceSelectorViewModel.cs
    symbol: ResourceSelectorViewModel / SelectableResourceViewModel (activity target picker)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs
    symbol: Resources worksheet import/export
    role: domain
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-06 Resource

## Description
A person or team that performs activities. Has cost/billing rates, allocation classification for metrics, scheduling flags (explicit target, inactive, allocation order) and its own effort timesheet (trackers, ENT-07). Lives in a scenario's resource settings, together with scenario-level defaults (default unit cost/billing, disable-all switch).

## Identity
-

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| id | integer | yes | next id | unique in scenario | CR:8 |
| name | text | no | "" (storage nullable string?) | free text; empty -> charts show "Resource {id}" | CR:12; src/Zametek.Data.ProjectPlan/v0_6_2/Resources/ResourceModel.cs:12; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:85-92 |
| notes | text | no | "" | free text | CR:14 |
| isExplicitTarget | boolean | no | false | true = resource only takes activities that name it (Lib IResource.IsExplicitTarget doc) | CR:16; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:193 |
| isInactive | boolean | no | false | true = filtered out before scheduling; not counted for resource limit | CR:18; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:194; src/Zametek.Engine.ProjectPlan/Miscellaneous/PlanCheck.cs:500-502 |
| isHiddenFromCharts | boolean | no | false | Gantt + resource chart hide it; no compile, no metric change (since v0.6.2) | CR:20-21; CoreViewModel.cs:714:SetResourceChartVisibility |
| activityAllocationType | enum Direct(0) / Indirect(1) / Other(2) | no | Direct (0) | classifies cost/billing/effort of activity days in metrics | src/Zametek.Common.ProjectPlan/Other/ActivityAllocationType.cs:3; src/Zametek.ViewModel.ProjectPlan/MetricManagement/MetricsHelper.cs:291-304 |
| interActivityAllocationType | enum None(0) / Direct(1) / Indirect(2) (Lib enum) | no | None (0) | None/Direct: allocated only on scheduled activities; Indirect: allocated across span incl. gaps; also classifies idle-day cost | CR:25; docs/zpp.schema.json:503-511; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:59-60,135-136; MetricsHelper.cs:269-282 |
| interActivityPhases | list of work stream ids ([[ENT-08 Work Stream\|ENT-08 Work Stream]]) | no | [] | only phase work streams selectable (selector phaseOnly); editable only when interActivityAllocationType = Indirect and scenario has phases; ids pruned when work stream no longer phase/exists | CR:37; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:53-54,61-65,108-122; src/Zametek.View.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerView.axaml:561-582; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/WorkStreamSelectorViewModel.cs:139-140 |
| unitCost | decimal (double) | no | settings.defaultUnitCost | >= 0 (DataValidationException Message_UnitCostMustBeZeroOrGreater); UI Minimum 0 | CR:27; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:221-233; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:195 |
| unitBilling | decimal (double) | no | settings.defaultUnitBilling | >= 0 (Message_UnitBillingMustBeZeroOrGreater) | CR:29; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:235-247; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:196 |
| fixedCost | decimal (double) | no | 0.0 | >= 0 (Message_FixedCostMustBeZeroOrGreater) | CR:31; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:249-261; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:197 |
| fixedBilling | decimal (double) | no | 0.0 | >= 0 (Message_FixedBillingMustBeZeroOrGreater) | CR:33; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:263-275; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:198 |
| allocationOrder | integer | no | 0 | lower = offered work first (Lib doc); UI editor Minimum 0 (no VM check) | CR:35; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:277-282; ResourceSettingsManagerView.axaml:432-438 |
| displayOrder | integer | no | -1 on add, then recalculated | grid position, reverse of list (count-i-1); set by system | CR:10; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:192, src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:492-502:UpdateDisplayOrders |
| colorFormat.a/r/g/b | integer x4 (ARGB) | no | random colour on add (ColorHelper.Random); Excel import: None | chart colour | CR:39; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:199; XlsxScenarioFileImporter.cs:301 |
| trackers | list of ResourceTracker ([[ENT-07 Resource Tracker\|ENT-07 Resource Tracker]]) | no | [] | owned; cleared on duplicate | CR:41; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:200, src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:271-277 |
| Name | Type | Default | Constraints | Source | Source |
| resources | list [[ENT-06 Resource\|ENT-06 Resource]] | [] | ids unique | :6 | :6 |
| defaultUnitCost | decimal | 1.0 (new scenario) | >= 0 | :8; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:330-336; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:603-619 | :8; src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:330-336; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:603-619 |
| defaultUnitBilling | decimal | 1.0 | >= 0 | :10; SettingServiceBase.cs:334; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:622-638 | :10; SettingServiceBase.cs:334; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:622-638 |
| areDisabled | boolean | false | true = no resources sent to compiler (unlimited resources), add/edit/remove disabled | :12; CoreViewModel.cs:445-450; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:62-89 | :12; CoreViewModel.cs:445-450; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:62-89 |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| resource settings of | [[ENT-03 Scenario\|ENT-03 Scenario]] | 1 : 0..* | owns | src/Zametek.Common.ProjectPlan/Settings/ResourceSettingsModel.cs:6 |
| trackers | [[ENT-07 Resource Tracker\|ENT-07 Resource Tracker]] | 1 : 0..* | owns | CR:41 |
| interActivityPhases | [[ENT-08 Work Stream\|ENT-08 Work Stream]] | 0..* : 0..* | references | CR:37; ProjectScenarioHelper.cs:479-490 |
| targeted by (TargetResources) | [[ENT-04 Activity\|ENT-04 Activity]] | 0..* : 0..* | references | src/Zametek.Common.ProjectPlan/Activities/ActivityModel.cs:18 |
| allocated to (AllocatedToResources, compile output) | [[ENT-04 Activity\|ENT-04 Activity]] | 0..* : 0..* | references | ProjectScenarioHelper.cs:355-359 |
| shown in earned value chart | [[ENT-01 Project\|ENT-01 Project]] | 0..* | references | ProjectScenarioHelper.cs:396-399 |
| metrics per resource | [[ENT-12 Metrics\|ENT-12 Metrics]] | 1 : 0..1 | references | src/Zametek.Data.ProjectPlan/v0_6_1/Metrics/ResourceMetricsModel.cs:4 |

## Invariants
- Id unique within scenario (file check: duplicateId problem; Excel: duplicate row skipped) - PlanCheck.cs:227-231; XlsxScenarioFileImporter.cs:154-166
- unitCost, unitBilling, fixedCost, fixedBilling, defaultUnitCost, defaultUnitBilling >= 0 (UI only) - src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:227-271; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:608-629
- interActivityPhases only reference existing phase work streams after any work stream change (UI reconciles) - src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:315-320:SetWorkStreamSettings; src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:421
- Unknown interActivityPhases id in file = warning `notFound` (load continues) - PlanCheck.cs:316-324
- Unknown TargetResources id on activity = warning; load drops it - PlanCheck.cs:273-276,299
- Removed resource: activities silently drop it from targets (selector removes ids no longer present) then recompile - ResourceSelectorViewModel.cs:142-148; ManagedActivityViewModel.cs:485-498; CoreViewModel.cs:1036
- areDisabled = true -> 0 resources to compiler; limit count = 0 - CoreViewModel.cs:445-450; PlanCheck.cs:500-502
- Active resource count <= GraphLimits.MaximumResourceCount (limit violation) - PlanCheck.cs:505
- Change of isHiddenFromCharts only: no compile, scenario marked changed, outputs not stale - src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:183-202; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:333-341; CoreViewModel.cs:714-739,766-771
- Any other change: settings to core -> pushed into every activity -> RequestCompilation - src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:469-490; CoreViewModel.cs:1016-1046

## Lifecycle
- **Created: add (next id, default rates, random colour)**: UC10 (src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:178-215)
- **Created: duplicate (copy without trackers, new id)**: UC10 (src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:252-296)
- **Created: open/import file, MS Project import (IsExplicitTarget=true), Excel import**: UC01, UC03 (MicrosoftProjectFileImporter.cs:175-182; XlsxScenarioFileImporter.cs:283-302)
- **Changed: inline grid edit or bulk edit dialog (only fields with active checkbox; name not bulk-editable)**: UC10 (src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:298-350,393-467; ResourceEditViewModel.cs:270-311)
- **Changed: renumber ids**: UC10 (src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:370-391)
- **Changed: phases reconciled on work stream change**: UC11 (src/Zametek.ViewModel.ProjectPlan/WorkStreamSettingsManagement/WorkStreamSettingsManagerViewModel.cs:421)
- **Changed: trackers (effort timesheet)**: UC24 (src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:58-59 (TrackerSet))
- **Removed: remove selected (no confirm)**: UC10 (src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:217-250)
- **Default for new scenario: no resources, default rates 1.0**: UC25 (new scenario) (SettingServiceBase.cs:330-336; ProjectScenarioHelper.cs:540)

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC10 Maintain Resources\|UC10]] | CRUD, renumber, defaults, disable |
| [[UC12 Assign Resources and Work Streams\|UC12]] | activity TargetResources, resource InterActivityPhases |
| [[UC15 Compile Schedule\|UC15]] | mapped to Lib Resource, scheduled |
| [[UC16 Review Gantt Chart\|UC16]] | series per resource, colour, hidden flag |
| [[UC17 Review Resource Chart\|UC17]] | series per resource, colour, hidden flag |
| [[UC18 Review Earned Value Chart\|UC18]] | EarnedValueShowResources |
| [[UC20 Review Project and Resource Metrics\|UC20]] | cost/billing/effort by allocation types |
| [[UC24 Record Resource Effort\|UC24]] | owns trackers |
| [[UC01 Open Project File\|UC01]] | stored in ResourceSettings |
| [[UC02 Save Project File\|UC02]] | stored in ResourceSettings |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | stored in ResourceSettings |
| [[UC03 Import Project Scenario\|UC03]] | import/export Resources sheet |
| [[SI03.02.MicrosoftProjectImport\|SI03.02]] | import/export Resources sheet |
| [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] | import/export Resources sheet |
| [[UC28 Compile Project from Command Line\|UC28]] | same model read from .zpp by engine; PlanCheck duplicates/limits |
| [[UC33 Submit Compile Job via API\|UC33]] | same model read from .zpp by engine; PlanCheck duplicates/limits |
| [[SI01.01.CompileProject\|SI01.01]] | same model read from .zpp by engine; PlanCheck duplicates/limits |
| [[SI02.01.CompileCommand\|SI02.01]] | same model read from .zpp by engine; PlanCheck duplicates/limits |

## Notes
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Resources/ResourceModel.cs` `ResourceModel`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Settings/ResourceSettingsModel.cs` `ResourceSettingsModel`
- Implementation: `src/Zametek.Data.ProjectPlan/VersionMapper.cs` `VersionMapper FromCurrentToV0_6_2 / FromV0_6_2ToCurrent`
- Doc note: docs/zpp.schema.json:466-602 allows negative UnitCost/UnitBilling/FixedCost/FixedBilling and AllocationOrder; UI rejects negative (src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:227-271, axaml Minimum=0).
- Doc note: docs/zpp.schema.json:472 Name is `string|null` in storage; domain default "" (CR:12).
- Doc note: schema has no description for IsExplicitTarget, IsInactive, AllocationOrder, AreDisabled; meaning from Lib xml doc (IResource.IsExplicitTarget "opt-in only", IsInactive "filtered out before scheduling", AllocationOrder "lower values are filled first").
- AllocationOrder edited with NumericDoubleUpDown bound to int (ResourceSettingsManagerView.axaml:432) - no VM range check.
- Tooltip_IsInactive text is "Disabled" (VM resx Tooltips) - business term "inactive" = disabled resource; distinct from settings AreDisabled.
