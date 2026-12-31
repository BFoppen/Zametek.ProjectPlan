---
id: ENT-09
name: Holiday
kind: entity
representations:
  - file: src/Zametek.Data.ProjectPlan/v0_6_0/Holidays/HolidayModel.cs
    symbol: HolidayModel
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_0/Settings/HolidaySettingsModel.cs
    symbol: Holidays
    role: storage
  - file: src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectScenarioModel.cs
    symbol: HolidaySettings
    role: storage
  - file: src/Zametek.Common.ProjectPlan/Holidays/HolidayModel.cs
    symbol: HolidayModel
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Settings/HolidaySettingsModel.cs
    symbol: Holidays
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Holidays/UpdateHolidayModel.cs
    symbol: UpdateHolidayModel (Is*Edited flags)
    role: domain
  - file: src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioImportModel.cs
    symbol: ProjectScenarioImportModel.Holidays
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/RecurrencePatternHelper.cs
    symbol: ToRule
    role: domain
  - file: src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/ManagedHolidayViewModel.cs
    symbol: ManagedHolidayViewModel (grid row)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayEditViewModel.cs
    symbol: HolidayEditViewModel (recurrence dialog)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidaySettingsManagerViewModel.cs
    symbol: HolidaySettingsManagerViewModel (dock)
    role: ui
  - file: src/Zametek.View.ProjectPlan/HolidaySettingsManagement/HolidaySettingsManagerView.axaml
    symbol: HolidaySettingsManagerView.axaml (grid cols Id, Name, StartDateTime, RecurrencePatternDisplay, Notes)
    role: ui
  - file: src/Zametek.View.ProjectPlan/HolidaySettingsManagement/HolidayEditView.axaml
    symbol: HolidayEditView.axaml
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/Plottables/HolidayRectangle.cs
    symbol: HolidayRectangle (Gantt non-working shade)
    role: ui
  - file: src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs
    symbol: worksheet Holidays cols Id, Name, StartDateTime, RecurrencePattern, Notes
    role: domain
evidence:
  type: STATIC_CODE
  documents:
    - docs/zpp.schema.json
---
# ENT-09 Holiday

## Description
Named rule for non-working days of one scenario: iCalendar RRULE (RFC 5545) from a start date. Used only when scenario NonWorkingDayMode = CustomCalendar (src/Zametek.ViewModel.ProjectPlan/Miscellaneous/DateTimeCalculator.cs:132-148:AddCustomCalendarDays/CountCustomCalendarDays; src/Zametek.Common.ProjectPlan/Other/NonWorkingDayMode.cs:4). Weekends mode uses fixed built-in rule FREQ=WEEKLY;BYDAY=SA,SU (DateTimeCalculator.cs:25:s_WeekendCalendarEvent, :118,:128).

## Identity
Key `Id` integer (int32), src/Zametek.Common.ProjectPlan/Holidays/HolidayModel.cs:6. Desktop assigns max(existing Id)+1 (0 when empty → 1) on Add and Duplicate: src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidaySettingsManagerViewModel.cs:100-106:GetNextId, :140, :212. Id is read-only in UI (ManagedHolidayViewModel.cs:50:Id get-only). Scope: unique per scenario holiday list. Not enforced on file load (no check found in HolidayRuleCheck.FindProblem / PlanCheck holiday block src/Zametek.Engine.ProjectPlan./Miscellaneous/PlanCheck.cs:238-262). Excel import: required id, duplicate id rows rejected via IsNewId (src/Zametek.ViewModel.ProjectPlan/Xlsx/XlsxScenarioFileImporter.cs:392,420-424). Defaults use Id 1,2,3 (src/Zametek.ViewModel.ProjectPlan/Miscellaneous/SettingServiceBase.cs:348,356,364).

## Attributes
| Attribute | Type | Required | Default | Constraints | Source |
|---|---|---|---|---|---|
| Id | integer (int32) | yes | 0 (record); max+1 on add | read-only in UI; unique per scenario by convention | src/Zametek.Common.ProjectPlan/Holidays/HolidayModel.cs:6; HolidaySettingsManagerViewModel.cs:100 |
| Name | string | no | "" | free text, grid TextBox | src/Zametek.Common.ProjectPlan/Holidays/HolidayModel.cs:8; HolidaySettingsManagerView.axaml:175 |
| Notes | string | no | "" | free text | src/Zametek.Common.ProjectPlan/Holidays/HolidayModel.cs:10; HolidaySettingsManagerView.axaml:279 |
| StartDateTime | date-time (DateTimeOffset?) | no | null → rule starts at ProjectStart (or search start if earlier) | UI date picker, converted to local offset via IDateTimeCalculator.GetLocal | src/Zametek.Common.ProjectPlan/Holidays/HolidayModel.cs:12; ManagedHolidayViewModel.cs:79-89; DateTimeCalculator.cs:339-349 |
| RecurrencePattern | string (RFC 5545 RRULE, no `RRULE:` prefix) | no ("" = no rule) | "" | see invariants: FREQ only DAILY/WEEKLY/MONTHLY/YEARLY, no BYHOUR/BYMINUTE/BYSECOND; must parse by Ical.Net and by desktop reader; INTERVAL>0, COUNT>0, not both COUNT and UNTIL (desktop reader) | src/Zametek.Common.ProjectPlan/Holidays/HolidayModel.cs:14; src/Zametek.ViewModel.ProjectPlan/HolidaySettingsManagement/HolidayRuleCheck.cs:50-114; RecurrencePatternHelper.cs:34-70,264-276 |
| RecurrencePatternDisplay (derived, ui) | string | — | "" | human phrase from parsed rule | ManagedHolidayViewModel.cs:103-113:RecurrenceRuleHelper.ToPhrase |

## Relationships
| Relationship | Target | Cardinality | Ownership | Source |
|---|---|---|---|---|
| scenario holiday list (via HolidaySettings) | [[ENT-03 Scenario\|ENT-03 Scenario]] | 1 : 0..* | owns | src/Zametek.Common.ProjectPlan/Projects/ProjectScenarioModel.cs:22; src/Zametek.Common.ProjectPlan/Settings/HolidaySettingsModel.cs:6 |
| applies only when NonWorkingDayMode=CustomCalendar | [[ENT-03 Scenario\|ENT-03 Scenario]] | — | references | DateTimeCalculator.cs:132-148,569-581 |
| start fallback ProjectStart | [[ENT-03 Scenario\|ENT-03 Scenario]] | n:1 | references | DateTimeCalculator.cs:339 |

## Invariants
- Max 1,000 holidays per scenario (HolidayRuleCheck.MaximumHolidayCount): desktop refuses file/recovery (HolidayRuleCheck.cs:26,180-188 → MainViewModel.cs:716,740-742,1365); zpp/server → P0080 (src/Zametek.Engine.ProjectPlan./Miscellaneous/PlanCheck.cs:497-510).
- Rule frequency ≥ daily, no part-of-day parts (HolidayRuleCheck.cs:31-44,50-83:IsAllowed). Empty rule allowed (:52-55).
- Rule must be readable by Ical.Net RecurrencePattern (HolidayRuleCheck.cs:94-114:FindCalendarProblem) → PlanCheck `notAllowed` at `.../HolidaySettings/Holidays/{i}/RecurrencePattern` (PlanCheck.cs:252-260); Excel import cell issue NotAllowed (XlsxScenarioFileImporter.cs:397-408).
- Desktop only: rule must parse by RecurrencePatternHelper (HolidayRuleCheck.cs:143-154:FindReadProblem; FindImportProblem :224 used MainViewModel.cs:548). Reader: tokens `KEY=VALUE`, no duplicate key, FREQ required if non-empty (RecurrencePatternHelper.cs:40-65).
- Calendar must have a working day within 366 days (DateTimeCalculator.cs:45:MaximumNonWorkingRun) else compile P0080.
- Edit of Start/Rule is via dialog only; manager re-writes each holiday from parsed rule on every save (HolidaySettingsManagerViewModel.cs:269-282,335-349) → rule text normalised by desktop reader.

## Lifecycle
- Created: new scenario gets 3 defaults (SettingServiceBase.cs:340; CoreViewModel.cs:110,1477); UC13 Add (HolidaySettingsManagerViewModel.cs:132) / Duplicate (:195, copy with new Id); UC03 import replaces defaults when import has holidays (ProjectScenarioHelper.cs:561-580; CoreViewModel.cs:1623); UC01/UC05 load from file (CoreViewModel.cs:1751).
- Changed: UC13 inline Name/Notes/StartDateTime (IEditableObject EndEdit → AreSettingsUpdated, ManagedHolidayViewModel.cs:143-154); Edit dialog StartDateTime + RecurrencePattern (HolidaySettingsManagerViewModel.cs:237-285). Push to core → DateTimeCalculator.SetNonWorkingDayCalendarEvents + recalculation (CoreViewModel.cs:1073-1094).
- Removed: UC13 Remove selected (HolidaySettingsManagerViewModel.cs:162-193).
- Persisted: UC02 save (CoreViewModel.cs:1922 clone), UC04 xlsx export.
- No states.

## Used in
| Use Case / Integration | How |
|---|---|
| [[UC13 Maintain Holidays and Working Days\|UC13]] | maintain list, rule dialog |
| [[UC06 Set Project Start and Today\|UC06]] | effective project start skips holidays (docs/PROJECT-FILE.md:114) |
| [[UC15 Compile Schedule\|UC15]] | calendar counts working days; PlanCheck limits/rule checks |
| [[UC28 Compile Project from Command Line\|UC28]] | calendar counts working days; PlanCheck limits/rule checks |
| [[UC31 Run Job on Remote Server\|UC31]] | calendar counts working days; PlanCheck limits/rule checks |
| [[UC33 Submit Compile Job via API\|UC33]] | calendar counts working days; PlanCheck limits/rule checks |
| [[UC16 Review Gantt Chart\|UC16]] | Gantt non-working-day shading (GanttChartManagerViewModel.cs:877-895) |
| [[UC01 Open Project File\|UC01]] | load (pre-check FindProblem)/save |
| [[UC05 Recover Unsaved Work\|UC05]] | load (pre-check FindProblem)/save |
| [[UC02 Save Project File\|UC02]] | load (pre-check FindProblem)/save |
| [[UC03 Import Project Scenario\|UC03]] | Excel Holidays sheet import/export |
| [[UC04 Export Project Scenario to Excel\|UC04]] | Excel Holidays sheet import/export |
| [[SI03.01.ProjectFileZpp\|SI03.01]] | zpp file HolidaySettings.Holidays |
| [[SI03.03.ExcelScenarioWorkbook\|SI03.03]] | Excel workbook Holidays sheet |
| [[SI03.07.RecoveryCopies\|SI03.07]] | recovery copy, same check |
| [[SI01.01.CompileProject\|SI01.01]] | server/CLI compile+import: P0080, notAllowed |
| [[SI02.01.CompileCommand\|SI02.01]] | server/CLI compile+import: P0080, notAllowed |
| [[SI02.02.ImportCommand\|SI02.02]] | server/CLI compile+import: P0080, notAllowed |
| [[UC23 Record Activity Progress\|UC23]] | tracking view re-reads on HolidaySettings change (src/Zametek.ViewModel.ProjectPlan/TrackingManagement/TrackingManagerViewModel.cs:218) |

## Notes
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_0/Holidays/HolidayModel.cs` `HolidayModel`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_0/Settings/HolidaySettingsModel.cs` `Holidays`
- Implementation: `src/Zametek.Data.ProjectPlan/v0_6_2/Projects/ProjectScenarioModel.cs` `HolidaySettings`
- Doc note: docs/PROJECT-FILE.md:176 — CustomCalendar uses only scenario holidays; matches code.
- Doc note: docs/TODO.md:151-153 (T081) — desktop reader may rewrite rules it partly understands (e.g. BYDAY=-1FR→MO) on any holiday edit; code confirms re-write path (HolidaySettingsManagerViewModel.cs:341-348 uses ManagedHolidayViewModel.RecurrencePattern = ToPattern(ToRule(text))).
- Schema (docs/zpp.schema.json:669-687) has no required/limits; limits live in code only.
