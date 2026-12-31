---
id: ENT-05
name: Activity Tracker
kind: value-object
representations:
  - file: src/Zametek.Data.ProjectPlan/v0_4_0/Activities/ActivityTrackerModel.cs
    symbol: ActivityTrackerModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_3_0/Activities/TrackerModel.cs
    symbol: TrackerModel
    role: storage
  - file: src/Zametek.Common.ProjectPlan/Activities/ActivityTrackerModel.cs
    symbol: ActivityTrackerModel
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs
    symbol: ActivityTrackerSetViewModel (per activity, lookup Time->tracker)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerDayViewModel.cs
    symbol: ActivityTrackerDayViewModel (one grid cell, no own state)
    role: ui
  - file: src/Zametek.View.ProjectPlan/TrackingManagement/DataGridProgressTrackingColumn.cs
    symbol: DataGridProgressTrackingColumn (NumericIntUpDown 0..100)
    role: ui
  - file: src/Zametek.Data.ProjectPlan/VersionMapper.cs
    symbol: VersionMapper FromV0_4_0ToCurrent / FromV0_3_0ToV0_4_0
    role: domain
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-05 Activity Tracker

## Description
Progress snapshot: the % complete an activity has reached on one project day (time index). Sparse: only days with a value >0 exist. Drives the earned-value progress series and the Gantt progress bar.

## Identity
No own id (value object). Natural key = (ActivityId, Time); unique per activity: set VM keys dictionary by Time (src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:45, :82-93). Engine also keys by Time, last wins (src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:533-538).

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| time | integer (int) day index from project start | yes | 0 | >=0 in UI (TrackerIndex>=0: src/Zametek.ViewModel.ProjectPlan/TrackingManagement/TrackingManagerViewModel.cs:186-193); = window offset + TrackerIndex | src/Zametek.Common.ProjectPlan/Activities/ActivityTrackerModel.cs:6:Time; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:80 |
| activityId | integer (int) | yes | 0 | must equal owning activity Id; others ignored on load and by engine | src/Zametek.Common.ProjectPlan/...ActivityTrackerModel.cs:8; src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:43; src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:535 |
| percentageComplete | integer (int) % | yes | 0 | UI editor 0..100 (src/Zametek.View.ProjectPlan/TrackingManagement/DataGridProgressTrackingColumn.cs:75-76); null or 0 removes the tracker (src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:82-93); Excel import keeps only >0, no upper check (src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:499-508) | src/Zametek.Common.ProjectPlan/...ActivityTrackerModel.cs:10:PercentageComplete |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| Activity.Trackers | [[ENT-04 Activity\|ENT-04 Activity]] | 1 : 0..* | owns | src/Zametek.Common.ProjectPlan/Activities/ActivityModel.cs:78:Trackers |
| activityId | [[ENT-04 Activity\|ENT-04 Activity]] | 0..* : 1 | owns | src/Zametek.Common.ProjectPlan/Activities/ActivityTrackerModel.cs:8 |

## Invariants
- At most one tracker per (activity, time): src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:45,82-93.
- Stored trackers have percentageComplete > 0: src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:84-85; import src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:501; upgrade src/Zametek.Data.ProjectPlan/v0_4_0/Converter.cs:173.
- Saved list sorted by time: src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:184-191:CloneTrackers.
- Progress is monotone in engine: running value = max(seen so far); a lower later value does not reduce progress: src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:553-568.
- "Last tracker" = highest Time (UI: src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerSetViewModel.cs:108; Gantt uses LastOrDefault of sorted list: src/Zametek.ViewModel.ProjectPlan/GanttChartManagement/GanttChartManagerViewModel.cs:1267).
- Upgrade 0.3.x→0.4.0: all activities must have the same tracker count else load fails (Message_NumberOfTrackersAcrossAllActivitiesNotIdentical); Time reset to list index; zeros removed; consecutive duplicate values (same ActivityId+% ignoring time) dropped: src/Zametek.Data.ProjectPlan/v0_4_0/Converter.cs:59-87,167-184.

## Lifecycle
- Created / changed / removed: UC23 Record Activity Progress (cell edit, LostFocus; empty/0 removes) src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivityTrackerDayViewModel.cs:38-46.
- Bulk replaced: UC03 Import (Excel "Activity Tracker" sheet clears and re-adds per activity) src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:477-512.
- Loaded/saved: UC01/UC02 via ManagedActivityViewModel ctor/CloneTrackers src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:126-127,1337.
- ActivityId remapped on activity id change: UC07 via src/Zametek.ViewModel.ProjectPlan/ProjectScenarioManagement/ProjectScenarioHelper.cs:209-215:UpdateActivityIds.
- Not copied on Duplicate activity (UC07): src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ActivitiesManagerViewModel.cs:222-228.
- Removed with its activity (owned). No states.

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC23 Record Activity Progress\|UC23]] | edit % complete per day in 15-day window (TrackingHelper.DayCount=15, src/Zametek.ViewModel.ProjectPlan/TrackingManagement/TrackingHelper.cs:17) |
| [[UC15 Compile Schedule\|UC15]] | compile copies trackers into engine input (src/Zametek.ViewModel.ProjectPlan/ActivityManagement/ManagedActivityViewModel.cs:1363-1374) |
| [[UC18 Review Earned Value Chart\|UC18]] | earned-value progress series (src/Zametek.ViewModel.ProjectPlan/Services/ResourceSchedulingService.cs:525-629) |
| [[UC16 Review Gantt Chart\|UC16]] | Gantt progress bar from last tracker (src/Zametek.ViewModel.ProjectPlan/GanttChartManagement/GanttChartManagerViewModel.cs:1264-1282) |
| [[UC07 Maintain Activities\|UC07]] | Activities grid column "% completed" = LastTrackerValue (src/Zametek.View.ProjectPlan/ActivityManagement/ActivitiesManagerView.axaml.cs:58) |
| [[UC04 Export Project Scenario to Excel\|UC04]] | Excel export/import "Activity Tracker" sheet (src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileExporter.cs:575-605; importer :477) |
| [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] | Excel export/import "Activity Tracker" sheet (src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileExporter.cs:575-605; importer :477) |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | persisted in .zpp / compile request JSON |
| [[SI01.01.CompileProject\|SI01.01]] | persisted in .zpp / compile request JSON |
| [[UC27 Compare Tracked Scenarios\|UC27]] | tracked scenario comparison uses tracking series (indirect) |

## Notes
- Implementation: `src/Zametek.Data.ProjectPlan/v0_4_0/Activities/ActivityTrackerModel.cs` `ActivityTrackerModel`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_3_0/Activities/TrackerModel.cs` `TrackerModel`
- Implementation: `src/Zametek.Common.ProjectPlan/Activities/ActivityTrackerModel.cs` `ActivityTrackerModel`
- Schema has no min/max on PercentageComplete (docs/zpp.schema.json:302-304); code limits only in UI editor (0..100).
