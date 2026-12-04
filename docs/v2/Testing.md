# Testing

Run `dotnet test` from solution root. Existing xUnit Domain/Application unit tests, SQLite repository/quota integration tests and mocked HTTP provider tests are the baseline. Actual current test count is not verified. SQLite does not prove SQL Server migration or multi-process concurrency behavior.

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

Use synthetic fixtures and mocked providers; tests must not consume live Jooble quota or send personal data to external AI. Manual smoke test with small approved live query only after mocks pass. Verify SQL Server migration on a copy before production data. Record real results separately from planned scenarios.
