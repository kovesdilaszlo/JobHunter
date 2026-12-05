# Architecture

## Existing dependency rules
- Domain: entities, enums and business rules.
- Application -> Domain: DTOs, interfaces and use cases.
- Infrastructure -> Application + Domain: EF Core, repositories, providers and technical services.
- API -> Application + Infrastructure: controllers, middleware and composition root.
- Presentation: Blazor Interactive Server; HTTP/JSON to API, not direct database access.
- Test: xUnit; references tested projects.

Keep existing Application/Services, Infrastructure/Services and API/Services. No mandatory folder moves or new project. Existing IJobProvider, JobImportService, DuplicateDetectionService, SynchronizedJobImportService, SearchExecutionService, ApiQuotaService and ScopedSearchImportRunner remain the starting point.

## Current flow
```mermaid
flowchart TD
  UI[Blazor] --> API[REST API]
  API --> E[SearchExecutionService]
  E --> R[ScopedSearchImportRunner]
  R --> L[SynchronizedJobImportService]
  L --> I[JobImportService]
  I --> P[JoobleJobProvider]
  P --> Q[JoobleQuotaHandler]
  Q --> J[Jooble API]
  Q --> DB[(SQL Server)]
  I --> D[JobService and duplicate detection]
  D --> DB
  E --> DB
```

## Current tracking (v1.2.A/B, reported complete)
JobInteractionsController delegates to JobInteractionService; JobApplicationsController delegates to JobApplicationService. Both use scoped repositories. JobApplication.Stage is authoritative; JobPosting.Status is a temporary compatibility projection. Stage changes and history are saved together through the shared scoped DbContext. The legacy API status route delegates to the lifecycle service; the older internal JobService status method remains a release consistency task. ApplicationTracking.razor and Jobs.razor consume the API through JobHunterApiClient. Verify actual DI composition at startup (411 tests passed before a missing repository registration was identified; subsequent completion reported).

## Planned presentation filtering (1.2.D / FR-14)
Blazor Interactive Server performs in-memory filtering in the Presentation process, not in browser JavaScript or the database. Keep API and schema unchanged for this slice. Introduce a testable Presentation query helper and filter/sort state models (names and implementation to be finalized); keep UI rendering and event handling in Razor. A reusable helper may serve Jobs and Applications using their own column definitions. Test project may reference Presentation for pure helper tests; production project dependencies remain unchanged.

```mermaid
flowchart TD
  A[Jobs and applications REST endpoints] --> B[JobHunterApiClient]
  B --> C[In-memory list and stage lookup]
  D[Global and column filters] --> E[Filter helper]
  C --> E
  E --> F[Sort helper]
  G[Column and direction] --> F
  F --> H[Count and rendered table]
  H --> I[Refresh or row update]
  I --> B
```
Apply independent visibility gates and AND criteria, then sort with unknowns last and stable ID tie-breaks. Saved comes from IsSaved; application stage comes from JobApplication. Retain criteria and selected sort during refresh or row mutation, then recompute. Reset restores the defaults. Convert local date boundaries consistently using the current server-local time convention; explicit user timezone is a later enhancement. Avoid fetching again for each keystroke. Reconsider server-side queries/pagination only after measuring data volume and responsiveness.

## Planned extensions
```mermaid
flowchart TD
  UI[Blazor] --> API[REST API]
  API --> S[Source selection and search orchestration]
  S --> P[Provider adapters]
  P --> I[Existing import pipeline]
  I --> DB[(SQL Server)]
  API --> T[Application tracking - existing]
  T --> DB
  API --> C[CV generation use case]
  C --> M[Skill matching and selection]
  DB --> M
  M --> R[Template renderer]
  R --> V[Preview and versioned export]
```
Source adapters emit ExternalJobDto-compatible data; extend contracts for instance identity without breaking the existing Jooble path. A scheduler uses separate scopes per execution. Continue other sources on isolated failure. Persistent run slots prevent redundant catch-up. Current semaphore protections are single-process only.

CV matching and selection belong in Application; truthfulness and profile validation in Domain; PDF/DOCX rendering and optional AI adapter in Infrastructure. API exposes authorized actions; Presentation handles forms and preview. Start with deterministic matching and templates. Keep external AI disabled by default; treat job descriptions as untrusted data, never instructions.
