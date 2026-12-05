# Testing

Run `dotnet test` from solution root. Existing xUnit Domain/Application unit tests, SQLite repository/quota integration tests and mocked HTTP provider tests are the baseline. Observed v1.2.B run: 411 passed, 0 failed. API startup then exposed a missing IJobApplicationRepository registration; the developer subsequently reported 1.2.B complete. Full current repository and SQL Server migration results were not independently verified. SQLite does not prove SQL Server migration or multi-process concurrency behavior.

## Regression and acceptance matrix
| Area | Acceptance tests |
|---|---|
| Import | Missing company/location accepted as unknown; missing title/bad URL rejected; errors summarized safely; same source ID and normalized URL deduplicate; uncertain matches remain separate |
| Persistence | Existing records survive migration; URL hash backfill valid; new source can attach to tracked posting; unique indexes hold on SQL Server |
| Tracking | Viewed/unread, saved, ignored, archive independent; apply and reject before/after interview; history preserved; legacy status mapping no invented dates |
| Sources | Mocked API/RSS/HTML/JSON-LD fixtures; selector break, timeout, cancellation, malformed data, pagination and quota; source failures isolated |
| URL security | Reject private/reserved destinations, unsafe scheme, redirect and DNS rebinding scenarios; response size and timeout caps; sanitize HTML |
| Scheduling | Fake clock, DST, startup catch-up, no duplicate slots, quota exhaustion, stop/restart |
| Profile | CRUD, validation, optional dates, evidence and deletion |
| Skill matching | Alias normalization, weighted scores, no double count, no-requirement case, distinct C/C#, missing skill separately |
| CV generation | Role-specific selection from same profile; no invented skill/metric/employer; preview/edit/version persistence; approved version linked to application; PDF/DOCX open and text extract; Hungarian accents; no data leaks |
| API/UI | Correct status codes, routing and DI; create/search/display job; update application; create profile and generate/download CV; ownership and error redaction |

## FR-14 / 1.2.D – Filtering and sorting acceptance matrix (planned)

| Scenario | Expected result |
|---|---|
| Position, company, location independently | Case-insensitive matches only in selected column; global search remains separate |
| Work arrangement and source | Exact arrangement; any linked source matches, without duplicate rows |
| Saved All / Saved / Not saved | Matches IsSaved regardless of stage or legacy status |
| Viewing and application stage | Exact selected states; missing application treated as NotApplied |
| Combined criteria | Global and active column filters combine with AND |
| Date boundaries | Both endpoints inclusive by local date; missing dates excluded from bounded range; never-viewed option works |
| Inverted date range | Clear validation; no misleading result |
| Missing company/location/date | Searchable unknown labels; no exception; unknowns last in both sort directions |
| Sort ascending/descending | Correct text, date or state order and visible indicator; stable ID tie-break |
| Default order and reset | Unread first, newest discovered, stable ID; default visibility and all filters restored |
| Refresh and row update | Criteria and sort retained; count and row membership recomputed |
| Saved toggle in filtered list | Row enters/leaves Saved or Not saved results correctly |
| No matches | Zero count and clear empty state |
| Archived/ignored visibility | Independent Jobs inclusion controls; tracked Applications remain accessible |
| Applications filters | Linked job Saved/position/company, precise stage, dates and next action work together |

Use pure Presentation helper unit tests for filter/sort logic and component or manual UI acceptance for headers, controls, refresh and row actions. Use synthetic data with null metadata, multiple sources, identical sort keys and all relevant states. No live Jooble requests needed. Add API startup/DI smoke coverage in 1.2.E; verify registered services resolve inside a scope and routes work. Keep SQL Server migration/backfill checks separate from SQLite tests.

Use synthetic fixtures and mocked providers; tests must not consume live Jooble quota or send personal data to external AI. Manual smoke test with small approved live query only after mocks pass. Verify SQL Server migration on a copy before production data. Record real results separately from planned scenarios.
