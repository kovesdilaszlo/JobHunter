# JobHunter 2.0 – Software Design Diagrams

Based on the JobHunter 2.0 documentation. Current diagrams describe the reported v1.2.B baseline; planned diagrams are design proposals, not implemented features. Solid arrows in flowcharts denote runtime flow unless explicitly labeled as project dependencies. No existing project or folder moves are required.

## 1. System context (target)

```mermaid
flowchart LR
    U[Job seeker] --> J[JobHunter 2.0]
    J --> A[Jooble REST API]
    J --> B[Authorized ATS APIs]
    J --> C[Approved career pages and RSS]
    D[Permitted job alerts] --> J
    J --> DB[(SQL Server)]
    J --> E[Private PDF and DOCX exports]
    J -. Optional opt-in .-> AI[External AI provider]
```

## 2. Clean Architecture – project dependencies (current)

```mermaid
flowchart TD
    P[JobHunter.Presentation] -. HTTP only .-> API[JobHunter.API]
    API --> A[JobHunter.Application]
    API --> I[JobHunter.Infrastructure]
    I --> A
    I --> D[JobHunter.Domain]
    A --> D
    T[JobHunter.Test] --> A
    T --> I
    T --> D
```

Solid arrows are project dependencies; the dashed arrow is communication over HTTP, not a project reference.

## 3. Current search sequence

```mermaid
sequenceDiagram
    actor U as User
    participant UI as Blazor
    participant API as SearchExecutionsController
    participant E as SearchExecutionService
    participant R as ScopedSearchImportRunner
    participant I as Import services
    participant P as JoobleJobProvider
    participant Q as JoobleQuotaHandler
    participant J as Jooble API
    participant DB as SQL Server
    U->>UI: Search Now
    UI->>API: POST /api/search-executions
    API->>E: ExecuteAsync
    E->>DB: Save Running execution
    E->>R: RunAsync in separate scope
    R->>I: ImportAsync (synchronized)
    I->>P: Search
    loop Each requested page
        P->>Q: HTTP request
        Q->>DB: Reserve quota
        alt Quota available
            Q->>J: Send request
            J-->>P: Job results
        else Quota exhausted
            Q-->>P: Quota exception
        end
    end
    I->>DB: Validate, deduplicate and save jobs
    I-->>E: Import result via runner
    E->>DB: Save final execution state
    E-->>API: Execution DTO
    API-->>UI: Result or HTTP error
    UI-->>U: Search outcome
```

Simplified successful/partial path; provider or storage exceptions can abort the import and are handled by the execution service. Quota reservations are separate from job persistence.

## 4. Current relational model (ER)

```mermaid
erDiagram
    JobPosting ||--o{ JobPostingSource : has
    JobPosting ||--o| JobApplication : tracks
    JobSearchProfile ||--o{ SearchExecution : runs
    JobApplication ||--o{ ApplicationStatusHistory : records
    JobPosting {
        guid Id PK
        string Title
        string Company "nullable"
        string Location "nullable"
        int Status
        bool IsViewed
        datetime FirstViewedAt "nullable"
        datetime LastViewedAt "nullable"
        bool IsSaved
        bool IsIgnored
        bool IsArchived
    }
    JobPostingSource {
        guid Id PK
        guid JobPostingId FK
        int SourceType
        string ExternalId
        string OriginalUrl
        string UrlFingerprint
    }
    JobApplication {
        guid Id PK
        guid JobPostingId FK, UK
        int Stage
        datetime AppliedAt "nullable"
        datetime ResponseReceivedAt "nullable"
        datetime InterviewScheduledAt "nullable"
        datetime InterviewCompletedAt "nullable"
        string Notes
        string NextAction
        string ContactName
        string ContactEmail
        datetime LastUpdatedAt
    }
    ApplicationStatusHistory {
        guid Id PK
        guid ApplicationId FK
        int FromStage "nullable"
        int ToStage
        datetime ChangedAt
        datetime EventAt "nullable"
        string Note
    }
    JobSearchProfile {
        guid Id PK
        string Keywords
        string Location "nullable"
        bool IsEnabled
    }
    SearchExecution {
        guid Id PK
        guid JobSearchProfileId FK
        int Status
        int RetrievedCount
        int InsertedCount
        int DuplicateCount
    }
    ApiQuotaUsage {
        guid Id PK
        int SourceType
        date UsageDate
        int RequestCount
    }
```

Selected attributes only. ApiQuotaUsage is independent; its composite unique key is SourceType + UsageDate.

## 5. Planned source and tracking model (ER)

```mermaid
erDiagram
    JobSearchProfile ||--o{ SearchProfileSource : selects
    JobSource ||--o{ SearchProfileSource : assigned_to
    JobSource ||--o{ JobPostingSource : provides
    JobPosting ||--o{ JobPostingSource : has
    JobPosting ||--o| JobApplication : tracks
    JobApplication ||--o{ ApplicationStatusHistory : records
    JobSearchProfile ||--o{ SearchExecution : runs
    JobSource o|--o{ SearchExecution : identifies
    SearchScheduleRun o|--o{ SearchExecution : groups
    JobPosting {
        guid Id PK
        string Company "nullable"
        bool IsViewed
        datetime FirstViewedAt "nullable"
        datetime LastViewedAt "nullable"
        bool IsSaved
        bool IsIgnored
        bool IsArchived
    }
    JobApplication {
        guid Id PK
        guid JobPostingId FK, UK
        int Stage
        guid SubmittedCvVersionId FK
    }
    ApplicationStatusHistory {
        guid Id PK
        guid ApplicationId FK
        int FromStage "nullable"
        int ToStage
        datetime ChangedAt
        datetime EventAt "nullable"
        string Note
    }
    SearchProfileSource {
        guid ProfileId PK, FK
        guid JobSourceId PK, FK
    }
```

Target relationships after backfill. Legacy posting status remains during transition; JobApplication.Stage becomes the sole application-stage authority after coordinated migration. SubmittedCvVersionId is optional and shown in diagram 6.

## 6. Planned professional profile and CV model (ER)

```mermaid
erDiagram
    ProfessionalProfile ||--o{ ProfileSkill : owns
    ProfessionalProfile ||--o{ WorkExperience : owns
    ProfessionalProfile ||--o{ Education : owns
    ProfessionalProfile ||--o{ PortfolioProject : owns
    ProfessionalProfile ||--o{ Certification : owns
    ProfessionalProfile ||--o{ ProfileLanguage : owns
    ProfessionalProfile ||--o{ CvDocument : owns
    JobPosting o|--o{ CvDocument : targets
    RoleTemplate o|--o{ CvDocument : guides
    CvDocument ||--o{ CvVersion : versions
    CvVersion o|--o{ JobApplication : submitted_with
    ProfileSkill {
        guid Id PK
        guid ProfileId FK
        string CanonicalName
        string Category
        string Proficiency
        string Evidence
    }
    CvDocument {
        guid Id PK
        guid ProfileId FK
        guid JobPostingId FK
        guid RoleTemplateId FK
    }
    CvVersion {
        guid Id PK
        guid CvDocumentId FK
        int VersionNumber
        string ContentSnapshot
        string Language
        datetime ApprovedAt
    }
```

JobPostingId and RoleTemplateId are optional individually, but generation needs a target. ApprovedAt is nullable. CvDocumentId + VersionNumber is unique; content snapshots are immutable.

## 7. Application state diagram (current, typical transitions)

```mermaid
stateDiagram-v2
    [*] --> NotApplied
    NotApplied --> Applied
    Applied --> ResponseReceived
    Applied --> NoResponse
    Applied --> RejectedBeforeInterview
    Applied --> Withdrawn
    NoResponse --> ResponseReceived
    ResponseReceived --> Screening
    ResponseReceived --> InterviewScheduled
    Screening --> InterviewScheduled
    Screening --> RejectedBeforeInterview
    InterviewScheduled --> InterviewCompleted
    InterviewCompleted --> TechnicalAssessment
    TechnicalAssessment --> InterviewScheduled
    InterviewCompleted --> RejectedAfterInterview
    TechnicalAssessment --> RejectedAfterInterview
    InterviewCompleted --> OfferReceived
    TechnicalAssessment --> OfferReceived
    OfferReceived --> OfferAccepted
    OfferReceived --> OfferDeclined
```

Illustrative common transitions, not an exhaustive enforcement graph. Skips, corrections and withdrawal from other stages are allowed. Viewed, bookmarked, ignored and archived are independent of this lifecycle; NoResponse is user-confirmed. InterviewUnknown and RejectedUnknown preserve legacy states; they may be corrected to a more precise stage.

## 8. Multi-source import flow (planned)

```mermaid
flowchart TD
    S[Manual or scheduled search] --> P[Load enabled profile and sources]
    P --> N{Next source available?}
    N -- No --> F[Summarize cycle]
    N -- Yes --> A{Authorized and within limits?}
    A -- No --> X[Record skipped or blocked source]
    A -- Yes --> B[Fetch via source adapter]
    B --> C{Fetch successful?}
    C -- No --> H[Record isolated source failure]
    C -- Yes --> D[Normalize records and preserve provenance]
    D --> V{Next record valid?}
    V -- No --> E[Reject invalid title or URL]
    V -- Yes --> G{Confirmed duplicate?}
    G -- Yes --> L[Attach or update source record]
    G -- No --> M[Insert job; flag uncertain match for review]
    E --> K{More records?}
    L --> K
    M --> K
    K -- Yes --> V
    K -- No --> R[Save per-source results]
    X --> N
    H --> N
    R --> N
```

Empty results skip record processing. Unknown company/location is accepted as missing data. Storage failures require isolated error handling; diagram does not imply atomic multi-source import.

## 9. Custom source selection (planned)

```mermaid
flowchart TD
    A[Configured source URL] --> B{Allowed source and safe destination?}
    B -- No --> X[Reject or require review]
    B -- Yes --> C{Documented API or RSS available?}
    C -- Yes --> D[API or feed adapter]
    C -- No --> E{JobPosting JSON-LD available?}
    E -- Yes --> F[JSON-LD extractor]
    E -- No --> G{Approved HTML selectors usable?}
    G -- Yes --> H[HTML parser]
    G -- No --> I{Browser rendering permitted and needed?}
    I -- Yes --> J[Bounded Playwright extraction]
    I -- No --> X
    D --> K[Validate and preview sample]
    F --> K
    H --> K
    J --> K
    K --> L{User accepts configuration?}
    L -- Yes --> M[Enable source]
    L -- No --> X
```

Validate destinations and redirects, apply limits and stop on access restrictions. Extraction strategies are proposals; access is not assumed for any specific portal.

## 10. CV generation sequence (planned)

```mermaid
sequenceDiagram
    actor U as User
    participant UI as Blazor CV page
    participant API as REST API
    participant G as CV generation use case
    participant M as Skill matching
    participant DB as SQL Server
    participant R as Document renderer
    U->>UI: Select job or role and language
    UI->>API: POST /api/cvs
    API->>G: Generate draft
    G->>DB: Load profile and target facts
    G->>M: Match requirements and rank evidence
    M-->>G: Matched and missing tags
    G->>DB: Save draft snapshot
    G-->>UI: Draft via API
    U->>UI: Review and edit
    UI->>API: Save new version and approve
    API->>DB: Persist exact approved snapshot
    U->>UI: Export PDF or DOCX
    UI->>API: Request approved version export
    API->>DB: Load approved snapshot
    API->>R: Render snapshot
    R-->>API: File bytes
    API-->>UI: Private download
    opt User records application
        U->>UI: Select actual submitted CV version
        UI->>API: Update application
        API->>DB: Link application to CvVersion
    end
```

## 11. Skill matching activity (planned)

```mermaid
flowchart TD
    A[User profile and role or job requirements] --> B[Normalize aliases and confirm extracted tags]
    B --> C{Any requirement tags?}
    C -- No --> D[Score unavailable]
    C -- Yes --> E[Deduplicate tags and assign weights]
    E --> F[Compare with user-provided skills]
    F --> G[Calculate weighted match percentage]
    F --> H[List missing or uncertain skills]
    G --> I[Rank evidence-linked experience and projects]
    H --> I
    D --> I
    I --> J[Generate CV from supported facts only]
    J --> K[User review and approval]
```

Required weight 2, preferred weight 1. Score = 100 × matched weight / total weight. Not a hiring probability. Missing skills are excluded from CV claims.

## 12. Scheduler activity (planned)

```mermaid
flowchart TD
    A[Application starts or timer ticks] --> B[Find due schedule slot in configured time zone]
    B --> C{Unclaimed eligible slot?}
    C -- No --> W[Wait for next tick]
    C -- Yes --> D[Persist unique slot claim]
    D --> E[Load enabled profiles and sources]
    E --> F[Run bounded searches in separate scopes]
    F --> G[Record per-source results and slot state]
    G --> W
    W --> B
```

Startup catch-up is bounded; recovery of interrupted runs needs a defined policy. Proposed schedule 08:00 and 17:00 Europe/Budapest, not yet confirmed. Existing quota lock is single-process only.

## 13. List filtering and sorting (planned, 1.2.D / FR-14)

```mermaid
flowchart TD
    A[Jobs and applications REST data] --> B[Presentation list and stage lookup]
    C[Global and column criteria] --> D[Validate date ranges]
    D --> E{Valid criteria?}
    E -- No --> X[Show validation message]
    E -- Yes --> F[Apply visibility and AND filters]
    B --> F
    F --> G[Apply column sort or default order]
    G --> H[Unknowns last and stable ID tie-break]
    H --> I[Render results and count]
    I --> J{User action}
    J -- Refresh or saved toggle --> B
    J -- Change filters or sort --> C
    J -- Reset --> K[Restore defaults]
    K --> C
```

Saved uses IsSaved; stage uses the linked application. Refresh and row actions retain criteria. No database or API changes required initially.
