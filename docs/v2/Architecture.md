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

## Planned extensions
```mermaid
flowchart TD
  UI[Blazor] --> API[REST API]
  API --> S[Source selection and search orchestration]
  S --> P[Provider adapters]
  P --> I[Existing import pipeline]
  I --> DB[(SQL Server)]
  API --> T[Application tracking]
  T --> DB
  API --> C[CV generation use case]
  C --> M[Skill matching and selection]
  DB --> M
  M --> R[Template renderer]
  R --> V[Preview and versioned export]
```
Source adapters emit ExternalJobDto-compatible data; extend contracts for instance identity without breaking the existing Jooble path. A scheduler uses separate scopes per execution. Continue other sources on isolated failure. Persistent run slots prevent redundant catch-up. Current semaphore protections are single-process only.

CV matching and selection belong in Application; truthfulness and profile validation in Domain; PDF/DOCX rendering and optional AI adapter in Infrastructure. API exposes authorized actions; Presentation handles forms and preview. Start with deterministic matching and templates. Keep external AI disabled by default; treat job descriptions as untrusted data, never instructions.
