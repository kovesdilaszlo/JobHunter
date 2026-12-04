# Roadmap

## Baseline observed
- [x] Six-project Clean Architecture and local SQL Server database.
- [x] REST API and initial Blazor Dashboard, Jobs, Search Profiles, History.
- [x] Real Jooble import: 14 inserted of 20; repeat 14 duplicates; six missing-company failures.
- [x] Quota endpoint and search history.
- [ ] Verify remaining UI status/archive actions and full regression suite.

## Incremental milestones
1. Import quality: missing company/location, safe error summaries, Razor date formatting and partial-success UI. Acceptance: valid jobs not rejected solely for missing employer.
2. Job detail and tracking: viewed/unread, bookmark/ignore, application stages, notes and history, manual URL entry. Acceptance: track an application through interview and rejection without losing history.
3. Professional profile and CV MVP: skills/evidence, experience, education, projects, role templates, matching, preview, versions and PDF/DOCX export. Acceptance: generate different truthful CVs from one profile and link the selected version to an application.
4. Source Manager: instance configuration, profile-source selection, first additional authorized ATS provider, RSS/JSON-LD, manual links and safe custom URL extraction. Acceptance: aggregate two sources with provenance and no duplicate logical jobs for confirmed matches.
5. Scheduler: configurable twice daily, startup catch-up, quota awareness, recovery and per-source logging. Proposed 08:00/17:00 Europe/Budapest (confirm before activation; original starter proposed 08:00/20:00).
6. Expanded sources: permitted alerts and additional ATS integrations; optional Playwright for approved dynamic pages, no restriction bypass.
7. Analytics, reminders, company filters, CSV/Excel export and optional AI-assisted CV wording.
8. Authentication, authorization, privacy, Docker deployment, SQL Server integration and end-to-end hardening before non-local exposure.

Each milestone includes UI, API, persistence and regression checks. No structural refactoring merely for naming consistency. Prioritize user-visible outcomes; no fixed delivery dates or unverified completion claims.
