# Database Design

## Current schema
SQL Server LocalDB, database JobHunterDb, configuration key ConnectionStrings:JobHunterDb. EF Core migrations are under Infrastructure/Persistence/Migrations.

| Entity | Key fields and relationships |
|---|---|
| JobPosting | Guid Id; title, company, location, description, work arrangement, legacy Status, discovery/publication timestamps, archive flag/date |
| JobPostingSource | Guid Id, JobPostingId FK, source type, external ID, original/normalized URL, SHA-256 UrlFingerprint, discovered/last seen timestamps |
| JobApplication | Guid Id, unique JobPostingId FK, AppliedAt, Notes, LastUpdatedAt; no duplicate current status field |
| JobSearchProfile | Guid Id, name, keywords, location, remote preference, enabled, timestamps |
| SearchExecution | Guid Id, profile FK, provider name, trigger/status, timestamps, retrieved/inserted/duplicate counts, error summary |
| ApiQuotaUsage | Guid Id, source type, UTC date, count, last request timestamp; unique source type/date |

Current unique source indexes: source type/external ID (non-null) and source type/URL fingerprint. Job sources and application cascade on posting deletion; search history restricts profile deletion. Existing applied migrations must not be rewritten.

## Proposed additive changes
| Entity | Fields / purpose |
|---|---|
| JobPosting (extend) | FirstViewedAt?, LastViewedAt?, IsSaved, IsIgnored; nullable Company/Location; retain archive and existing status during transition |
| JobApplication (extend) | Stage, response/interview dates, next action, optional contact and notes; one per posting initially |
| ApplicationStatusHistory | Id, ApplicationId, FromStage?, ToStage, ChangedAt, EventAt?, Note? |
| JobSource | Id, name, provider kind, base/search URL, enabled, extraction settings, secret reference (not secret), rate limit |
| SearchProfileSource | ProfileId + JobSourceId composite PK; enabled/config overrides |
| JobPostingSource (extend) | JobSourceId FK; instance-scoped external ID and fingerprint constraints after backfill |
| SearchExecution (extend) | JobSourceId?, failed count, safe error categories, scheduled slot reference |
| SearchScheduleRun | Id, scheduled UTC slot, state; unique slot for configured schedule |
| ProfessionalProfile | Id, display name, optional contact/location/links, summary, preferred language |
| ProfileSkill | Id, ProfileId, canonical name, category, proficiency, evidence, optional last-used date |
| WorkExperience / Education / PortfolioProject / ProfileLanguage / Certification | Id, ProfileId, user-entered facts, dates and optional evidence/links |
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
  ProfessionalProfile ||--o{ ProfileSkill : owns
  ProfessionalProfile ||--o{ WorkExperience : owns
  ProfessionalProfile ||--o{ Education : owns
  ProfessionalProfile ||--o{ PortfolioProject : owns
  ProfessionalProfile ||--o{ ProfileLanguage : owns
  ProfessionalProfile ||--o{ Certification : owns
  ProfessionalProfile ||--o{ CvDocument : owns
  JobPosting o|--o{ CvDocument : targets
  RoleTemplate o|--o{ CvDocument : guides
  CvDocument ||--o{ CvVersion : versions
  CvVersion o|--o{ JobApplication : submitted_with
```

## Migration strategy
Back up DB; add nullable fields and new tables, backfill, validate, then add constraints. Preserve numeric values of existing enums. Map legacy New/Saved to NotApplied (Saved also sets bookmark), Applied/Interview/OfferReceived to corresponding stages, Rejected to a legacy/unknown rejection stage until manually clarified. Do not infer viewed dates, application dates or rejection timing. Switch stage authority to JobApplication only when API and UI migrate together; legacy status becomes compatibility projection, not independent writable truth. Backfill source instance IDs before changing unique indexes. For multi-source quota use source/account identity as appropriate. Never fill existing URL hashes with the same empty string. Store CV snapshots privately, enforce unique document/version, and support deletion with explicit handling of linked application records.
