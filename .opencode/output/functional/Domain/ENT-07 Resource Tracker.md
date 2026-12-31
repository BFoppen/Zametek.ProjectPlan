---
id: ENT-07
name: Resource Tracker
kind: value-object
representations:
  - file: src/Zametek.Data.ProjectPlan/v0_4_0/Resources/ResourceTrackerModel.cs
    symbol: v0_4_0.ResourceTrackerModel {Time, ResourceId, ActivityTrackers}
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_4_0/Resources/ResourceActivityTrackerModel.cs
    symbol: v0_4_0.ResourceActivityTrackerModel {Time, ResourceId, ActivityId, PercentageWorked} (no ActivityName)
    role: storage
  - file: src/Zametek.Common.ProjectPlan/Resources/ResourceTrackerModel.cs
    symbol: ResourceTrackerModel, ResourceActivityTrackerModel (+ActivityName)
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs
    symbol: ResourceTrackerSetViewModel (per resource, lookup Time->day selector)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceActivitySelectorViewModel.cs
    symbol: "ResourceActivitySelectorViewModel (one day: all activities as targets, booked = selected)"
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/SelectableResourceActivityViewModel.cs
    symbol: SelectableResourceActivityViewModel (Id, Name, PercentageWorked)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/TrackingManagement/TimesheetCellViewModel.cs
    symbol: TimesheetCellViewModel (cell, no own state)
    role: ui
  - file: src/Zametek.View.ProjectPlan/TrackingManagement/DataGridTimesheetDayColumn.cs
    symbol: DataGridTimesheetDayColumn (NumericIntUpDown 0..200)
    role: ui
  - file: src/Zametek.Data.ProjectPlan/VersionMapper.cs
    symbol: VersionMapper
    role: domain
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-07 Resource Tracker

## Description
Timesheet day of one resource: which activities the resource worked on on one project day and what share of the day (% worked) per activity. Header (resource, time) owns a list of resource-activity entries. Drives the earned-value effort series.

## Identity
No own id. Header key (ResourceId, Time), unique per resource (lookup by Time: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs:43-49). Entry key (Time, ResourceId, ActivityId), unique per header in UI (dictionary by ActivityId: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceActivitySelectorViewModel.cs:158; selection set unique by Id :19-33) and in Excel import (TryAdd: src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:556). Not enforced on file load: exporter sums duplicate entries (src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileExporter.cs:658-669); engine adds each (src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:703-720).

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| time | integer day index | yes | 0 | = window offset + TrackerIndex (>=0) | src/Zametek.Common.ProjectPlan/Resources/ResourceTrackerModel.cs:6; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs:66 |
| resourceId | integer | yes | 0 | must equal owning resource Id; others ignored on load and by engine | src/Zametek.Common.ProjectPlan/...ResourceTrackerModel.cs:8; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs:45; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:656 |
| activityTrackers | list of entry | yes | [] | saved only if >=1 booking | src/Zametek.Common.ProjectPlan/...ResourceTrackerModel.cs:10; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs:190 |
| activityTrackers[].time | integer | yes | 0 | = header time | src/Zametek.Common.ProjectPlan/Resources/ResourceActivityTrackerModel.cs:6; src/Zametek.ViewModel.ProjectPlan/.../ResourceTrackerSetViewModel.cs:199 |
| activityTrackers[].resourceId | integer | yes | 0 | = header resourceId; effort points only for matching entries | src/Zametek.Common.ProjectPlan/...ResourceActivityTrackerModel.cs:8; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:756 |
| activityTrackers[].activityId | integer | yes | 0 | refs existing activity; entries for unknown activities get no effort | src/Zametek.Common.ProjectPlan/...ResourceActivityTrackerModel.cs:10; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:705-707 |
| activityTrackers[].activityName | string | no | "" | domain only, not persisted in .zpp (absent in v0_4_0 record and schema); refreshed from activity on revise | src/Zametek.Common.ProjectPlan/...ResourceActivityTrackerModel.cs:12; src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceActivitySelectorViewModel.cs:258-267; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:677-686 |
| activityTrackers[].percentageWorked | integer % of a day | yes | 0 | UI editor 0..200 (src/Zametek.View.ProjectPlan/TrackingManagement/DataGridTimesheetDayColumn.cs:79-80); empty cell removes booking; 0 is a valid booking (src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceActivitySelectorViewModel.cs:337-346); import keeps only >0 (src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:546); upgrade sets 100 (src/Zametek.Data.ProjectPlan/v0_4_0/Converter.cs:114) | src/Zametek.Common.ProjectPlan/...ResourceActivityTrackerModel.cs:14 |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| Resource.Trackers | [[ENT-06 Resource\|ENT-06 Resource]] | 1 : 0..* | owns | src/Zametek.Common.ProjectPlan/Resources/ResourceModel.cs:41 |
| entry.activityId | [[ENT-04 Activity\|ENT-04 Activity]] | 0..* : 1 | references | src/Zametek.Common.ProjectPlan/Resources/ResourceActivityTrackerModel.cs:10 |

## Invariants
- One header per (resource, time); empty headers pruned on RefreshIndex/EndEdit and skipped on save: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs:219-229,190.
- New day header only created while resource is in edit mode: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceTrackerSetViewModel.cs:74-90; cell edit wraps BeginEdit/EndEdit, cancels if activity not bookable: src/Zametek.ViewModel.ProjectPlan/TrackingManagement/TimesheetCellViewModel.cs:78-93.
- Bookings only for activities in the plan: revise rebuilds targets from RawActivities and drops removed activities: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceActivitySelectorViewModel.cs:181-236 (triggered by CoreViewModel.ReviseTrackers counter src/Zametek.ViewModel.ProjectPlan/Core/CoreViewModel.cs:1428-1435).
- Saved headers sorted by time: src/Zametek.ViewModel.ProjectPlan/.../ResourceTrackerSetViewModel.cs:191.
- Effort accumulates (sum over days, no cap): src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:709-731.
- Upgrade 0.3.x→0.4.0: one entry per allocated resource per included old activity tracker, 100% each, dedup on (Time,ResourceId,ActivityId): src/Zametek.Data.ProjectPlan/v0_4_0/Converter.cs:96-165.

## Lifecycle
- Created/changed/removed: UC24 Record Resource Effort (timesheet cell) src/Zametek.ViewModel.ProjectPlan/TrackingManagement/TimesheetCellViewModel.cs:61-98.
- Bulk replaced: UC03 Import Excel "Resource Tracker (id)" sheet per resource src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:514-581.
- Loaded/saved UC01/UC02: src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ManagedResourceViewModel.cs:58-59,342.
- New resource and Duplicate resource start with [] (UC10): src/Zametek.ViewModel.ProjectPlan/ResourceSettingsManagement/ResourceSettingsManagerViewModel.cs:200,271-277.
- ResourceId remapped on resource id change (UC10), ActivityId on activity id change (UC07): src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioHelper.cs:380-401,257-268.
- Entries for deleted activities dropped on next revise (UC07/UC15). Removed with its resource. No states.

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC24 Record Resource Effort\|UC24]] | timesheet editing, 15-day window, find last booking per activity (src/Zametek.ViewModel.ProjectPlan/.../ResourceTrackerSetViewModel.cs:155-169) |
| [[UC18 Review Earned Value Chart\|UC18]] | earned-value effort series (src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:633-780) |
| [[UC15 Compile Schedule\|UC15]] | compile input via resource clone |
| [[UC04 Export Project Scenario to Excel\|UC04]] | Excel export/import resource tracker sheets |
| [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] | Excel export/import resource tracker sheets |
| [[UC10 Maintain Resources\|UC10]] | ids remapped; duplicate clears |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | persisted in .zpp / compile JSON |
| [[SI01.01.CompileProject\|SI01.01]] | persisted in .zpp / compile JSON |

## Notes
- Implementation: `src/Zametek.Data.ProjectPlan/v0_4_0/Resources/ResourceTrackerModel.cs` `v0_4_0.ResourceTrackerModel {Time, ResourceId, ActivityTrackers}`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_4_0/Resources/ResourceActivityTrackerModel.cs` `v0_4_0.ResourceActivityTrackerModel {Time, ResourceId, ActivityId, PercentageWorked} (no ActivityName)`
- Implementation: `src/Zametek.Common.ProjectPlan/Resources/ResourceTrackerModel.cs` `ResourceTrackerModel, ResourceActivityTrackerModel (+ActivityName)`
- Schema no min/max for PercentageWorked (docs/zpp.schema.json:579-581); UI allows up to 200.
- ActivityName exists only in domain; schema/storage omit it, so file reload has empty names until revise (src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:677-680 comment).
