# REST API

## Current contracts
| Method | Path |
|---|---|
| GET / POST | /api/jobs |
| GET | /api/jobs/{id} |
| PATCH | /api/jobs/{id}/status, /archive, /restore (suffixes on job ID) |
| GET / POST | /api/search-profiles |
| GET / PUT | /api/search-profiles/{id} |
| PATCH | /api/search-profiles/{id}/enable, /disable |
| GET / POST | /api/search-executions |
| GET | /api/search-executions/{id} |
| GET | /api/quota/jooble |

Search POST: searchProfileId, sourceType (Jooble=1), triggerType (server forces Manual), maxResults. Current status updates use numeric ApplicationStatus values. Current job create returns 201 when new, 200 for confirmed existing. Error handling includes 400, 404, 429, 502, 500. No public deployment without authentication.

## Current tracking contracts (v1.2.A/B, reported complete)
| Method | Path | Purpose |
|---|---|---|
| PATCH | /api/jobs/{id}/viewed | Mark viewed/unread |
| PATCH | /api/jobs/{id}/saved | Bookmark |
| PATCH | /api/jobs/{id}/ignored | Ignore/unignore |
| GET / POST | /api/applications | List/start tracking |
| GET | /api/applications/{id} | Read application |
| GET | /api/applications/job/{jobPostingId} | Read by posting ID |
| PATCH | /api/applications/{id}/stage | Stage, optional eventAt and note |
| PATCH | /api/applications/{id}/details | Notes, nextAction, contactName, contactEmail |
| PATCH | /api/applications/{id}/dates | AppliedAt, responseReceivedAt, interviewScheduledAt, interviewCompletedAt |
| GET | /api/applications/{id}/history | Stage events |
Interaction PATCH bodies: `isViewed`, `isSaved`, `isIgnored` respectively (boolean). Application create body: `jobPostingId`, numeric `stage`, optional `eventAt`, `notes`. Successful PATCH returns 204; missing record 404; duplicate application creation returns 409 when detected by the service (concurrent conflict handling remains pending). Stage values: NotApplied=0, Applied=1, ResponseReceived=2, Screening=3, InterviewScheduled=4, InterviewCompleted=5, TechnicalAssessment=6, RejectedBeforeInterview=7, RejectedAfterInterview=8, OfferReceived=9, OfferAccepted=10, OfferDeclined=11, Withdrawn=12, NoResponse=13, RejectedUnknown=14, InterviewUnknown=15. Legacy status PATCH delegates to lifecycle service.

FR-14 (1.2.D) uses existing GET /api/jobs and GET /api/applications responses; no new query parameters or routes required initially. Job DTO exposes IsViewed, FirstViewedAt, LastViewedAt, IsSaved and IsIgnored. Server-side filter/sort/pagination contracts are deferred.

## Professional profile contracts (v1.3 implementation; local verification pending)

| Method | Path | Purpose |
|---|---|---|
| GET | /api/professional-profile | Return the one saved profile, or 404 |
| PUT | /api/professional-profile | Create or atomically replace the complete editable profile and entry collection |
| DELETE | /api/professional-profile?version={guid} | Delete the profile and entries; requires current version |
| GET | /api/professional-profile/export | Download saved JSON, including contact details |

PUT body: `version` (null on first create), `identity` (fullName, email?, phone?, location?, headline?, summary?, portfolioUrl?, linkedInUrl?), `entries` (id, kind, title, category?, organization?, level?, description?, evidence?, url?, startDate?, endDate?, evidenceEntryId?, isVerified). Numeric kind: Skill=0, Experience=1, Education=2, Project=3, Language=4, Certification=5. `200` with the saved profile and new version; `400` for invalid data; `409` for stale versions or competing creation. `DELETE` returns 204, 404 or 409. Responses are not cacheable. Local-only, no public deployment before authentication. Entry creation/update/removal uses the same atomic PUT rather than independent endpoints.

## Planned contracts (proposal, not live)
| Method | Path | Purpose |
|---|---|---|
| POST | /api/jobs/import-url | Manual URL + user-entered metadata (1.2.C); final route to be confirmed; automated extraction deferred |
| GET / POST | /api/sources | List/create source configuration |
| GET / PUT / DELETE | /api/sources/{id} | Read/edit/delete or deactivate if referenced |
| POST | /api/sources/{id}/test | Bounded approved source test |
| PUT | /api/search-profiles/{id}/sources | Set source instance IDs |
| POST | /api/jobs/{id}/match | Explain matched/missing skills |
| GET / POST | /api/cvs | List/generate CV draft |
| GET | /api/cvs/{id} | Document and versions |
| POST | /api/cvs/{id}/versions | Save edited snapshot |
| POST | /api/cvs/{id}/versions/{version}/approve | Approve exact snapshot |
| GET | /api/cvs/{id}/versions/{version}/export?format=pdf | Download approved PDF or DOCX |
| DELETE | /api/cvs/{id} | Delete subject to linked record policy |

Example draft request: `{ "jobPostingId": null, "roleTemplateId": "<guid>", "language": "en" }`. A posting or role target must be supplied. Draft response includes selected facts, missing skills separately and version identifier. Export returns proper MIME and safe filename; no public file URLs. Planned endpoints must validate ownership, input and state, return 409 on conflicts, and never leak API keys or CV contents through logs. Preserve existing routes until coordinated UI changes are verified.
