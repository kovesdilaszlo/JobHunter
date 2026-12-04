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

## Planned contracts (proposal, not live)
| Method | Path | Purpose |
|---|---|---|
| PATCH | /api/jobs/{id}/viewed | Mark viewed/unread |
| PATCH | /api/jobs/{id}/saved | Bookmark |
| PATCH | /api/jobs/{id}/ignored | Ignore/unignore |
| POST | /api/jobs/import-url | Manual URL + user-entered metadata; approved extraction optional |
| GET / POST | /api/applications | List/start tracking |
| GET / PATCH | /api/applications/{id} | Details, stage, dates, notes |
| GET | /api/applications/{id}/history | Stage events |
| GET / POST | /api/sources | List/create source configuration |
| GET / PUT / DELETE | /api/sources/{id} | Read/edit/delete or deactivate if referenced |
| POST | /api/sources/{id}/test | Bounded approved source test |
| PUT | /api/search-profiles/{id}/sources | Set source instance IDs |
| GET / PUT | /api/professional-profile | Read/update personal facts |
| GET / POST | /api/professional-profile/skills | List/add skills |
| PUT / DELETE | /api/professional-profile/skills/{id} | Edit/delete skill |
| POST | /api/jobs/{id}/match | Explain matched/missing skills |
| GET / POST | /api/cvs | List/generate CV draft |
| GET | /api/cvs/{id} | Document and versions |
| POST | /api/cvs/{id}/versions | Save edited snapshot |
| POST | /api/cvs/{id}/versions/{version}/approve | Approve exact snapshot |
| GET | /api/cvs/{id}/versions/{version}/export?format=pdf | Download approved PDF or DOCX |
| DELETE | /api/cvs/{id} | Delete subject to linked record policy |

Example draft request: `{ "jobPostingId": null, "roleTemplateId": "<guid>", "language": "en" }`. A posting or role target must be supplied. Draft response includes selected facts, missing skills separately and version identifier. Export returns proper MIME and safe filename; no public file URLs. Planned endpoints must validate ownership, input and state, return 409 on conflicts, and never leak API keys or CV contents through logs. Preserve existing routes until coordinated UI changes are verified.
