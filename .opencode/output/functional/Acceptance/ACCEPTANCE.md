# Acceptance criteria

Given-When-Then scenarios per use case, as the code behaves today. Evidence = an existing test that asserts the outcome; `no test` marks behaviour without a test.

Total: 340 scenarios, 296 with a test.

| Use case | Criteria | Scenarios | main | alternative | error | edge | With test |
|---|---|---|---|---|---|---|---|
| [[UC01 Open Project File\|UC01]] | [[AC-01 Open Project File\|AC-01]] | 9 | 1 | 1 | 3 | 4 | 7 |
| [[UC02 Save Project File\|UC02]] | [[AC-02 Save Project File\|AC-02]] | 9 | 1 | 2 | 1 | 5 | 8 |
| [[UC03 Import Project Scenario\|UC03]] | [[AC-03 Import Project Scenario\|AC-03]] | 11 | 1 | 1 | 6 | 3 | 11 |
| [[UC04 Export Project Scenario to Excel\|UC04]] | [[AC-04 Export Project Scenario to Excel\|AC-04]] | 10 | 1 | 2 | 3 | 4 | 8 |
| [[UC05 Recover Unsaved Work\|UC05]] | [[AC-05 Recover Unsaved Work\|AC-05]] | 10 | 2 | 3 | 1 | 4 | 10 |
| [[UC06 Set Project Start and Today\|UC06]] | [[AC-06 Set Project Start and Today\|AC-06]] | 10 | 3 | 2 | 2 | 3 | 9 |
| [[UC07 Maintain Activities\|UC07]] | [[AC-07 Maintain Activities\|AC-07]] | 10 | 2 | 5 | 2 | 1 | 9 |
| [[UC08 Estimate Activities\|UC08]] | [[AC-08 Estimate Activities\|AC-08]] | 10 | 2 | 2 | 4 | 2 | 10 |
| [[UC09 Define Dependencies and Constraints\|UC09]] | [[AC-09 Define Dependencies and Constraints\|AC-09]] | 10 | 1 | 2 | 5 | 2 | 8 |
| [[UC10 Maintain Resources\|UC10]] | [[AC-10 Maintain Resources\|AC-10]] | 11 | 1 | 4 | 3 | 3 | 7 |
| [[UC11 Maintain Work Streams\|UC11]] | [[AC-11 Maintain Work Streams\|AC-11]] | 9 | 1 | 4 | 2 | 2 | 7 |
| [[UC12 Assign Resources and Work Streams\|UC12]] | [[AC-12 Assign Resources and Work Streams\|AC-12]] | 10 | 1 | 3 | 3 | 3 | 6 |
| [[UC13 Maintain Holidays and Working Days\|UC13]] | [[AC-13 Maintain Holidays and Working Days\|AC-13]] | 11 | 4 | 3 | 2 | 2 | 9 |
| [[UC14 Configure Activity Severities\|UC14]] | [[AC-14 Configure Activity Severities\|AC-14]] | 8 | 2 | 2 | 1 | 3 | 4 |
| [[UC15 Compile Schedule\|UC15]] | [[AC-15 Compile Schedule\|AC-15]] | 10 | 1 | 2 | 4 | 3 | 10 |
| [[UC16 Review Gantt Chart\|UC16]] | [[AC-16 Review Gantt Chart\|AC-16]] | 8 | 2 | 3 | 2 | 1 | 7 |
| [[UC17 Review Resource Chart\|UC17]] | [[AC-17 Review Resource Chart\|AC-17]] | 7 | 1 | 2 | 2 | 2 | 6 |
| [[UC18 Review Earned Value Chart\|UC18]] | [[AC-18 Review Earned Value Chart\|AC-18]] | 8 | 2 | 2 | 1 | 3 | 7 |
| [[UC19 Inspect Arrow and Vertex Graphs\|UC19]] | [[AC-19 Inspect Arrow and Vertex Graphs\|AC-19]] | 9 | 2 | 3 | 2 | 2 | 9 |
| [[UC20 Review Project and Resource Metrics\|UC20]] | [[AC-20 Review Project and Resource Metrics\|AC-20]] | 10 | 4 | 2 | 0 | 4 | 9 |
| [[UC21 Run Monte Carlo Simulation\|UC21]] | [[AC-21 Run Monte Carlo Simulation\|AC-21]] | 13 | 2 | 4 | 3 | 4 | 13 |
| [[UC22 Review and Export Simulation Results\|UC22]] | [[AC-22 Review and Export Simulation Results\|AC-22]] | 13 | 5 | 3 | 3 | 2 | 12 |
| [[UC23 Record Activity Progress\|UC23]] | [[AC-23 Record Activity Progress\|AC-23]] | 10 | 3 | 4 | 0 | 3 | 6 |
| [[UC24 Record Resource Effort\|UC24]] | [[AC-24 Record Resource Effort\|AC-24]] | 10 | 2 | 3 | 2 | 3 | 9 |
| [[UC25 Organise Scenarios\|UC25]] | [[AC-25 Organise Scenarios\|AC-25]] | 10 | 1 | 4 | 2 | 3 | 6 |
| [[UC26 Switch Active Scenario\|UC26]] | [[AC-26 Switch Active Scenario\|AC-26]] | 9 | 1 | 2 | 3 | 3 | 7 |
| [[UC27 Compare Tracked Scenarios\|UC27]] | [[AC-27 Compare Tracked Scenarios\|AC-27]] | 10 | 2 | 2 | 2 | 4 | 8 |
| [[UC28 Compile Project from Command Line\|UC28]] | [[AC-28 Compile Project from Command Line\|AC-28]] | 14 | 1 | 4 | 6 | 3 | 14 |
| [[UC29 Generate Reports from Command Line\|UC29]] | [[AC-29 Generate Reports from Command Line\|AC-29]] | 10 | 2 | 1 | 4 | 3 | 10 |
| [[UC30 Simulate from Command Line\|UC30]] | [[AC-30 Simulate from Command Line\|AC-30]] | 12 | 4 | 1 | 4 | 3 | 12 |
| [[UC31 Run Job on Remote Server\|UC31]] | [[AC-31 Run Job on Remote Server\|AC-31]] | 10 | 1 | 4 | 4 | 1 | 10 |
| [[UC32 Start and Configure Job Server\|UC32]] | [[AC-32 Start and Configure Job Server\|AC-32]] | 10 | 3 | 1 | 4 | 2 | 9 |
| [[UC33 Submit Compile Job via API\|UC33]] | [[AC-33 Submit Compile Job via API\|AC-33]] | 10 | 1 | 3 | 4 | 2 | 10 |
| [[UC34 Discover API and Server Limits\|UC34]] | [[AC-34 Discover API and Server Limits\|AC-34]] | 9 | 3 | 2 | 2 | 2 | 9 |
