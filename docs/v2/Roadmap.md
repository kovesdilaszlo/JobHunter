# JobHunter Roadmap

Last updated: 2026-12-05

## Scope and milestone policy

JobHunter evolves from a local Jooble-based job aggregator into a personal career management system. Preserve the existing six-project Clean Architecture, ASP.NET Core API, Blazor UI and EF Core persistence. Each milestone includes applicable UI, API, persistence and regression checks. Avoid structural refactoring merely for naming consistency. Prioritize user-visible outcomes; no fixed delivery dates.

Status: [x] completed or reported completed; [ ] planned or not yet verified. Completion is based on observed results and developer reports, not an independent repository audit. A version tag is created only after its release checks pass.

## Release overview

| Version | Milestone | Status |
|---|---|---|
| v1.0.0 | Core Application | Completed |
| v1.1.0 | Import Quality | Completed, reported |
| v1.2.0 | Application Tracker | Closed by developer; 529 passing tests reported before v1.3 |
| v1.3.0 | Professional Profile | Implementation prepared; local build, migration and acceptance pending |
| v1.4.0 | CV Generator | Planned |
| v1.5.0 | Multi-source Search | Planned |
| v1.6.0 | Automatic Search | Planned |
| v1.7.0 | Advanced Integrations | Planned |
| v1.8.0 | Analytics and Productivity | Planned |
| v2.0.0 | Full Release | Planned |

## v1.0.0 – Core Application (FR-01–03)

- [x] A – Six-project architecture, EF Core, local SQL Server and repositories.
- [x] B – Search profiles, Jooble provider, import pipeline and duplicate detection.
- [x] C – REST API, initial Dashboard, Jobs, Search Profiles and Search History.
- [x] D – Daily quota tracking and search execution logging.
- [x] E – Real Jooble import verified: 14 inserted of 20; repeat recognized 14 duplicates; six missing-company failures identified.

Acceptance: working local search, persistence, duplicate detection and quota reporting.

## v1.1.0 – Import Quality (FR-04)

- [x] A – Nullable company/location and strict title/URL validation.
- [x] B – Missing metadata excluded from metadata-based duplicate matching; confirmed identity matching preserved.
- [x] C – Unknown company/location display, null-safe search, Razor date formatting and partial-success warning presentation.
- [x] D – Detailed import error summaries, regression tests and nullable-field migration.
- [x] E – Version completion reported by developer; retain existing records and source identities.

Acceptance: valid jobs are not rejected solely for missing employer/location. Safe error categorization remains a cross-cutting hardening check.

## v1.2.0 – Application Tracker (FR-05–07, FR-14)

### 1.2.A – Job Interaction Tracking [Completed]

- [x] A1 – Viewed/unread, first and last viewing timestamps.
- [x] A2 – Independent saved, ignored and archived flags.
- [x] A3 – Interaction service, PATCH endpoints and UI actions.
- [x] A4 – Record original-link clicks; allow marking unread without deleting viewing timestamps.
- [x] A5 – Basic viewing, saved-only, ignored and archived filters.
- [x] A6 – Legacy bookmark migration and persistence/regression coverage.

Acceptance: interaction flags survive reload and repeat import without altering application stage.

### 1.2.B – Application Lifecycle [Completed]

- [x] B1 – Separate JobApplication stage and ApplicationStatusHistory.
- [x] B2 – Detailed stages including screening, interview, assessment, rejection before/after interview, offers, withdrawal and no response.
- [x] B3 – Legacy status mapping, including unspecified historical interview/rejection states; no invented historical dates.
- [x] B4 – Application dates, notes, next action and contact fields.
- [x] B5 – Repository, service, REST endpoints and application tracking page with history.
- [x] B6 – Job list displays detailed application stage and Manage Application navigation.
- [x] B7 – Regression result observed: 411 passed, 0 failed. Startup DI issue identified and subsequent milestone completion reported by developer.

Acceptance: record and correct stages, preserve transition history and distinguish rejection before and after interview. Final release checks still include DI startup coverage and legacy write-path consistency.

### 1.2.C – Job Details and Manual Entry [Next]

- [ ] C1 – Dedicated job details route and API-backed data loading; not-found and loading states.
- [ ] C2 – Show full description, company, location, work arrangement, discovery date and all source links. Render imported content safely.
- [ ] C3 – Record opening the internal details page as viewed; retain manual unread control.
- [ ] C4 – Edit title, company, location, description and work arrangement; retain source identity and existing application history.
- [ ] C5 – Manual job creation with an HTTP(S) URL and user-provided metadata; nullable company/location; confirmed duplicates handled by existing pipeline. Automatic URL extraction is deferred to v1.5.0.
- [ ] C6 – Detail-page actions for bookmark, ignore, archive/restore and application tracking.
- [ ] C7 – Unit/integration and UI acceptance tests for edit, manual import, invalid URLs, duplicates and persistent flags.

Acceptance: add or edit a job without losing its sources, interaction flags or application history.

### 1.2.D – Applications Dashboard and List Filtering [Planned]

- [ ] D1 – Add Applications to sidebar; synchronize Dashboard and job list with the authoritative application stage and independent interaction flags.
- [ ] D2 – Application table and Kanban overview with stage grouping; include archived or ignored jobs with active application records when appropriate.
- [ ] D3 – Add column-specific filtering to Job Postings; equivalent relevant filters on Applications.
- [ ] D4 – Add sortable column headers with ascending/descending direction and visible active sort indicator; stable secondary order.
- [ ] D5 – Extend existing Saved only filter to a three-state Saved status filter: All / Saved / Not saved, independent of application stage and other filters.
- [ ] D6 – Combined filters, filtered result count, Reset filters and clear empty state; retain filter state when refreshing or updating a row within the page.
- [ ] D7 – Quick application management actions and dashboard counters for unread, saved, applied, interview, rejected and offer stages.
- [ ] D8 – Regression and UI tests for filtering, sorting, null handling, combined criteria and saved status changes.

#### Job Postings column behavior

| Column | Filter | Sort |
|---|---|---|
| Position | Case-insensitive text | A–Z / Z–A |
| Company | Case-insensitive text, Unknown company | A–Z / Z–A |
| Location | Case-insensitive text, Unknown location | A–Z / Z–A |
| Work arrangement | All / Unknown / On-site / Hybrid / Remote | By label |
| Source | All or source type; match any linked source | Optional, not required for multi-source cells |
| Viewing status | All / Unread / Viewed | By state |
| Saved status | All / Saved / Not saved | By state |
| Application stage | All or exact ApplicationStage | By stage |
| Discovered | From/to date (inclusive local calendar dates) | Oldest / newest |
| Last viewed | From/to date or never viewed | Oldest / newest |
| Ignored / Archived | Independent inclusion controls | Not required |
| Actions | None | None |

#### Applications column behavior

| Column | Filter | Sort |
|---|---|---|
| Position / Company | Independent case-insensitive text filters | A–Z / Z–A |
| Stage | All or exact stage | By stage |
| Saved status | All / Saved / Not saved (from linked job) | By state |
| Applied At / Interview date | Date range or unknown | Oldest / newest |
| Next Action | Text, optionally empty | Optional |

Filtering rules:

- Global search remains available; non-empty column filters combine using AND. Source filter matches any linked source.
- Saved status uses JobPosting.IsSaved, never legacy ApplicationStatus.Saved or the application stage.
- Missing company/location/date values are handled explicitly without null-reference errors. Unknown values sort last in both directions.
- Existing default order remains unread first, then newest discovered; explicit column sorting overrides this order, with stable tie-breaking by ID.
- Default ignored/archived visibility remains unchanged in Job Postings. Applications must not silently lose tracked records because their job is archived or ignored.
- Initial implementation uses the existing in-memory Presentation list (Blazor Interactive Server); server-side filtering and pagination become necessary only when measured data volume justifies them.

- Reject inverted date ranges with a clear validation message. Unknown dates do not match bounded date ranges. Applications default to most recently updated, then ID.

Acceptance: independently filter Company and Location, combine these with application stage and Saved/Not saved, sort a filtered column, refresh without losing current selections, and reset to the default view. Results remain correct for null metadata and after saving/unsaving a row.

### 1.2.E – Release and Consistency [Planned]

- [ ] E1 – Run full regression suite; add API startup/DI smoke test to detect missing registrations.
- [ ] E2 – Keep repository registration in one composition location; remove temporary DI diagnostics when resolved.
- [ ] E3 – Remove or route legacy internal status-write paths through lifecycle service; preserve exact stage and history.
- [ ] E4 – Check migration/backfill, existing notes/dates, unique application constraint and bookmark preservation on SQL Server.
- [ ] E5 – Address concurrent application creation and conflicting stage updates; consistent conflict handling and atomic first-stage creation.
- [ ] E6 – End-to-end checks for all v1.2 actions, filters, sorting, reloads and repeat import.
- [ ] E7 – Update documentation, commit, push and tag v1.2.0 after checks pass.

## v1.3.0 – Professional Profile (FR-10)

- [ ] A – Profile identity/contact fields and privacy-aware data model.
- [ ] B – Skill categories, proficiency, evidence and links to portfolio projects or experience.
- [ ] C – Work experience, education, projects, languages and certifications CRUD.
- [ ] D – Profile API and Blazor editing/validation, including deletion and export controls.
- [ ] E – Persistence, tests and release.

Acceptance: one editable professional profile containing verified skills, experience and supporting evidence.

v1.3 implementation package: all A–E code prepared together (profile aggregate, six entry kinds, evidence links, API, bilingual editor, JSON export, delete, additive EF migration and tests). Checkboxes remain open until the local acceptance run succeeds. Skill verification is a user attestation backed by supplied evidence, not independent validation. See [ProfessionalProfile.md](ProfessionalProfile.md).

## v1.4.0 – CV Generator (FR-11–12)

- [ ] A – Role templates and posting-specific requirements; Hungarian/English language selection.
- [ ] B – Deterministic skill matching, aliases, required/preferred weights and missing skill report; unknown requirements remain unscored.
- [ ] C – Select and order truthful profile content for the selected role; preview and editable draft.
- [ ] D – Immutable approved CV version snapshots and application-to-submitted-version link.
- [ ] E – Select appropriately licensed PDF/DOCX rendering libraries; ATS-friendly exports and local storage.
- [ ] F – Test distinct CVs from the same profile, truthfulness, version integrity and export fidelity; release.

Acceptance: generate different truthful CVs from one profile and link the selected version to an application. No invented skills, experience, employers, dates or metrics; no automatic submission. Default generation is offline and deterministic.

## v1.5.0 – Multi-source Search (FR-08)

- [ ] A – Source instance configuration, profile-source selection and Sources Manager.
- [ ] B – Adapt provider dispatch to source instances; namespace external IDs by source identity; preserve source provenance and independent failures.
- [ ] C – First additional authorized ATS provider (Greenhouse or Lever, subject to access verification).
- [ ] D – RSS and JSON-LD extraction; configured CSS selectors for permitted HTML sources.
- [ ] E – Custom URL configuration, preview and explicit approval; SSRF protection, safe redirect validation, size/time limits and HTML sanitization.
- [ ] F – Source-specific quotas, logs, cancellation and cross-source duplicate tests; release.

Acceptance: aggregate two authorized sources with provenance and no duplicate logical jobs for confirmed matches. Uncertain metadata matches remain review-only.

## v1.6.0 – Automatic Search (FR-09)

- [ ] A – Configurable schedule, per-profile/source enablement, Europe/Budapest timezone.
- [ ] B – Twice-daily hosted execution, manual trigger compatibility and overlap prevention.
- [ ] C – Persistent run identity, bounded startup catch-up and restart recovery.
- [ ] D – Quota-aware scheduling, safe retries, source isolation and execution logs.
- [ ] E – Scheduling tests including DST, restart and cancellation; release.

Acceptance: execute scheduled searches without overlapping runs or exceeding configured quotas. Proposed times 08:00/17:00 Europe/Budapest (confirm before activation; original starter proposed 08:00/20:00). Local host must be running for scheduled execution.

## v1.7.0 – Advanced Integrations (FR-08)

- [ ] A – Evaluate LinkedIn, Profession and No Fluff Jobs permitted access; manual links and saved-search shortcuts where appropriate.
- [ ] B – Permitted email-alert import with explicit account access, deduplication and data minimization.
- [ ] C – Additional authorized ATS integrations and source-specific configuration.
- [ ] D – Optional Playwright for approved dynamic pages, with bounded resources and cancellation.
- [ ] E – Integration fixtures, change detection and failure recovery; release.

Acceptance: additional sources do not compromise existing searches. No restriction bypass; stop on access restrictions. Specific provider access remains unverified until integration work.

## v1.8.0 – Analytics and Productivity (FR-12–13)

- [ ] A – Application outcomes, response/interview rates and response-time statistics with explicit denominators and unknown-date handling.
- [ ] B – Source effectiveness and skill-gap analytics.
- [ ] C – Company watchlist/blacklist and relevance filters.
- [ ] D – Follow-up reminders, interview calendar and next-action management.
- [ ] E – CSV/Excel export; optional AI-assisted CV wording with explicit opt-in, data minimization and review.
- [ ] F – Analytics validation, privacy checks and release.

## v2.0.0 – Full Release

- [ ] A – Authentication, authorization and protection of professional profiles, notes and CV exports before non-local exposure.
- [ ] B – Secrets, safe logging, privacy controls, backup and restore verification.
- [ ] C – Docker deployment configuration, persistent storage and health checks.
- [ ] D – SQL Server integration tests, API end-to-end coverage, concurrency and performance hardening.
- [ ] E – Final documentation, release notes, regression suite and v2.0.0 tag.

## Cross-cutting release checklist

- [ ] Build and tests pass; verify actual application startup and relevant endpoints.
- [ ] Review migrations and back up existing data before schema changes.
- [ ] Verify persistent behavior in the UI and avoid regressions in Jooble import/quota handling.
- [ ] Review security, safe error messages, source permissions and personal data exposure.
- [ ] Update affected documentation and diagrams; review staged changes and exclude secrets.
- [ ] Commit and push; create version tag only when the whole milestone is accepted.
