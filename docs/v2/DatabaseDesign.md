# Database Design

## Current schema
SQL Server LocalDB, database JobHunterDb, configuration key ConnectionStrings:JobHunterDb. EF Core migrations are under Infrastructure/Persistence/Migrations.

| Entity | Key fields and relationships |
|---|---|
| JobPosting | Guid Id; title, nullable company/location, description, work arrangement, legacy Status, discovery/publication timestamps, IsViewed, FirstViewedAt?, LastViewedAt?, IsSaved, IsIgnored, archive flag/date |
| JobPostingSource | Guid Id, JobPostingId FK, source type, external ID, original/normalized URL, SHA-256 UrlFingerprint, discovered/last seen timestamps |
| JobApplication | Guid Id, unique JobPostingId FK, Stage (authoritative), AppliedAt?, ResponseReceivedAt?, InterviewScheduledAt?, InterviewCompletedAt?, Notes, NextAction, ContactName, ContactEmail, LastUpdatedAt |
| ApplicationStatusHistory | Guid Id, ApplicationId FK, FromStage?, ToStage, ChangedAt, EventAt?, Note; index ApplicationId/ChangedAt |
| JobSearchProfile | Guid Id, name, keywords, location, remote preference, enabled, timestamps |
| SearchExecution | Guid Id, profile FK, provider name, trigger/status, timestamps, retrieved/inserted/duplicate counts, error summary |
| ApiQuotaUsage | Guid Id, source type, UTC date, count, last request timestamp; unique source type/date |

Current unique source indexes: source type/external ID (non-null) and source type/URL fingerprint. Job sources and application cascade on posting deletion; application history cascades on application deletion; search history restricts profile deletion. Existing applied migrations must not be rewritten.

Current tracking schema is based on the reported completion of AllowMissingJobMetadata, AddJobInteractionTracking and AddApplicationLifecycle; verify migration history on the actual database. FR-14 requires no schema migration or new indexes for in-memory filtering. Saved is IsSaved, never legacy Status; stage is JobApplication.Stage. Unknown values remain nullable. If server-side filtering is introduced later, review query plans and indexes then.

## v1.3 profile schema (implementation prepared)

`ProfessionalProfiles`: integer singleton key (database check `Id = 1`), application-managed Guid concurrency version, required full name, optional contact fields, city/region, headline, summary and portfolio/LinkedIn URLs, UTC update timestamp.

`ProfileEntries`: Guid key, required parent foreign key (cascade), discriminator Kind (six kinds), title, optional category, organization, proficiency, description, evidence, URL, nullable dates, logical evidence-entry identifier, user confirmation flag, sort order. Index `(ProfessionalProfileId, Kind)`. The aggregate validates evidence links to existing projects/experience on every save. The logical reference is not an independent DB FK so the aggregate can be updated and deleted atomically without self-FK cascade ordering problems. Profile data is stored separately from jobs and applications. No historical dates are fabricated.

The planned per-kind tables below are replaced in v1.3 by a shared discriminated `ProfileEntries` table, with per-kind domain validation. The CV generator can select entries by kind without parsing arbitrary JSON.

## Proposed additive changes
| Entity | Fields / purpose |
|---|---|
| JobSource | Id, name, provider kind, base/search URL, enabled, extraction settings, secret reference (not secret), rate limit |
| SearchProfileSource | ProfileId + JobSourceId composite PK; enabled/config overrides |
| JobPostingSource (extend) | JobSourceId FK; instance-scoped external ID and fingerprint constraints after backfill |
| SearchExecution (extend) | JobSourceId?, failed count, safe error categories, scheduled slot reference |
| SearchScheduleRun | Id, scheduled UTC slot, state; unique slot for configured schedule |
| RoleTemplate | Id, name, weighted skill tags, language and section preferences |
| CvDocument | Id, ProfileId, JobPostingId?, RoleTemplateId?, title, created timestamp |
| CvVersion | Id, CvDocumentId, version number, immutable content snapshot, language, template version, created timestamp, approval timestamp? |
| JobApplication (extend) | SubmittedCvVersionId? FK to the actual version used |

```mermaid
erDiagram
  JobPosting ||--o{ JobPostingSource : has
  JobPosting ||--o| JobApplication : tracks
  JobApplication ||--o{ ApplicationStatusHistory : records
  JobSource ||--o{ JobPostingSource : provides
  JobSearchProfile ||--o{ SearchProfileSource : selects
  JobSource ||--o{ SearchProfileSource : selected_by
  JobSearchProfile ||--o{ SearchExecution : runs
  ProfessionalProfile ||--o{ ProfileEntry : owns
  ProfessionalProfile ||--o{ CvDocument : owns
  JobPosting o|--o{ CvDocument : targets
  RoleTemplate o|--o{ CvDocument : guides
  CvDocument ||--o{ CvVersion : versions
  CvVersion o|--o{ JobApplication : submitted_with
```

## Migration strategy
Back up DB; add nullable fields and new tables, backfill, validate, then add constraints. Preserve numeric values of existing enums. The interaction migration copies legacy Saved to IsSaved once. The lifecycle migration maps New/Saved to NotApplied, Applied to Applied, Interview to InterviewUnknown, Rejected to RejectedUnknown and OfferReceived to OfferReceived; it must not reapply the bookmark backfill. Legacy Saved status becomes New; historical event dates are not fabricated. Do not infer viewed dates, application dates or rejection timing. Switch stage authority to JobApplication only when API and UI migrate together; legacy status becomes compatibility projection, not independent writable truth. Backfill source instance IDs before changing unique indexes. For multi-source quota use source/account identity as appropriate. Never fill existing URL hashes with the same empty string. Store CV snapshots privately, enforce unique document/version, and support deletion with explicit handling of linked application records.
