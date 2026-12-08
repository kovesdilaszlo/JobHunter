# Requirements

## Scope
Personal, initially single-user application. Target positions: Junior C#/.NET Developer, Junior Software Developer, Junior Data Analyst, Junior BI Analyst/Developer, SQL Developer, IT Support and System Administrator. Default region Budapest and surrounding areas; configurable location and work arrangements. Remote preference is stored but not enforced by the current Jooble provider.

## Functional requirements
| ID | Requirement | State |
|---|---|---|
| FR-01 | Configure search profiles, keywords, location and activation | Current |
| FR-02 | Manual Jooble import, deduplication, history and local daily quota | Current |
| FR-03 | Browse jobs, track application stage and archive/restore; legacy status endpoint retained for compatibility | Current |
| FR-04 | Accept missing company/location without inventing values; reject missing title or invalid URL | Completed (reported) |
| FR-05 | Track viewed/unread, bookmark, ignore and archive independently | Completed (reported) |
| FR-06 | Track application stage, dates, notes and stage history; distinguish rejection before and after interview | Completed (reported) |
| FR-07 | Job details, manual URL entry and editable missing metadata | Planned |
| FR-08 | Configure multiple source instances per search profile; authorized API, RSS, HTML/JSON-LD and browser extraction; manual links and permitted email alerts | Planned |
| FR-09 | Automatic twice-daily search and bounded startup catch-up; configurable Europe/Budapest schedule | Planned |
| FR-10 | Maintain professional profile, skills, evidence, education, experience, projects, languages and certifications | Implementation prepared; verification pending |
| FR-11 | Generate role-specific or posting-specific CV from verified profile; preview, edit, version, export PDF/DOCX | Planned |
| FR-12 | Skill matching, missing requirements, dashboard and application analytics | Planned |
| FR-13 | CSV/Excel export, reminders, company watchlist/blacklist and interview calendar | Later |
| FR-14 | Column-specific filtering and sorting on Job Postings and relevant Applications columns; independent three-state Saved filter; combined criteria, result count, reset and refresh preservation | Planned (1.2.D) |

## FR-14 – List filtering and sorting

| Column (Job Postings) | Filter | Sort |
|---|---|---|
| Position, Company, Location | Independent case-insensitive text; searchable Unknown company/location | A–Z / Z–A |
| Work arrangement | All or exact arrangement including Unknown | By label |
| Source | All or source type; any linked source matches | Optional |
| Viewing status | All / Viewed / Unread | By state |
| Saved status | All / Saved / Not saved | By state |
| Application stage | All or exact stage | By stage |
| Discovered | Inclusive local calendar date range | Oldest / newest |
| Last viewed | Inclusive local calendar date range or never viewed | Oldest / newest |
| Ignored / Archived | Independent inclusion controls | Not required |
| Actions | None | None |

Applications supports independent position/company filters, exact stage, Saved status from the linked job, applied/interview date ranges or unknown, and next-action text (optionally empty). Sort position, company, stage, Saved and dates; next-action sorting optional. Do not silently hide applications linked to archived or ignored jobs.

- Combine active filters and global search with AND; within a source filter any linked source may match. Global search remains available.
- Saved means JobPosting.IsSaved only; no inference from application stage or legacy status.
- Default Job Postings order: unread first, newest discovered next, ID tie-breaker. Explicit sort overrides default; unknown values last in both directions. Applications default to most recently updated, then ID.
- Show active sort direction, filtered count and empty state. Reset restores default visibility, filters and order. Refresh and successful row actions preserve criteria and re-evaluate membership; no cross-session persistence required.
- Date ranges use inclusive local calendar dates; unknown dates do not match a bounded range. Reject inverted ranges with a clear validation message.
- Initial implementation operates on the fetched list; server-side pagination/filtering is deferred until measured need.

## Business rules
- Viewing/opening a link is not applying. A link click records an open action, not proof of reading. Allow manual mark unread.
- Saved, ignored and archived flags are separate from application stage. Archive does not erase history.
- Application stages: NotApplied, Applied, ResponseReceived, Screening, InterviewScheduled, InterviewCompleted, TechnicalAssessment, RejectedBeforeInterview, RejectedAfterInterview, OfferReceived, OfferAccepted, OfferDeclined, Withdrawn, NoResponse; compatibility states RejectedUnknown and InterviewUnknown. Allow corrections and skipped stages; NoResponse is user-confirmed. Persist actual event dates when known.
- One logical posting can have multiple source records. Confirm duplicates via source identity or normalized URL; uncertain company/title/location matches are review-only. Missing company/location never establishes a match by itself.
- Missing company/location are nullable in the current model; UI displays Unknown company/location. Do not invent employer or location.
- CV generation never invents qualifications, dates, employers or metrics. Missing requirements are shown separately, not added to CV. No automatic application submission in scope.

## Non-functional requirements
Maintain current six projects; add classes only where needed. Local-first, bounded concurrency, request limits, cancellation, isolated source failures, safe retries, persistent logs without secrets. Respect source permissions and stop on access restrictions. Protect custom URLs against SSRF, unsafe redirects and oversized responses; sanitize imported HTML. Keep personal data and exports private, allow editing/deletion and backups. Authentication and authorization required before non-local exposure. Default CV generation is offline and deterministic; optional external AI requires explicit opt-in and data minimization.
