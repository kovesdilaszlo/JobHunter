# CV Generation

## User journey
1. User creates a professional profile with contact information, skills, experience, education, projects, certifications, languages and links.
2. User selects a role template or an imported job posting and language (Hungarian/English initially).
3. System extracts requirement tags, normalizes aliases (e.g. .NET and dotnet), matches verified skills and ranks relevant experience/projects. Missing or uncertain requirements appear separately.
4. Generate a draft from existing facts using a readable, ATS-friendly single-column template. User previews, edits and approves; factual edits are confirmed and may be saved to the master profile.
5. Save immutable CV version and export PDF or editable DOCX. Associate the exact version with a manually recorded application if selected.

## Profile data
Skills have name, category (technical, soft, language or domain), proficiency (self-assessed), optional experience duration, evidence and last used date. Experience and project entries have title, organization, dates, achievements, tools and optional evidence links. Dates/metrics may be unknown. Never turn self-assessed skills into claimed employment experience.

## Matching algorithm (initial proposal)
Use curated role requirements or user-confirmed tags extracted from job text. Normalize case/aliases while preserving meaningful differences (C is not C#). Weight required tags 2 and preferred tags 1; match each tag once. Score = 100 * sum(matched weights) / sum(requirement weights). No requirements means score unavailable. Explain exact matches and missing/uncertain tags; score is a heuristic, not hiring probability. Rank evidence-linked bullets by relevance, keep chronology and retain important context. Role templates are configurable and must not silently add absent skills.

## Output
Sections: contact, professional summary, skills, work experience, education, relevant projects, certifications/languages as available. Templates support language, section order and optional fields. Text remains selectable and machine-readable; no guarantee of ATS ranking. Use one or two pages where practical, no invented achievements. PDF and DOCX rendering libraries to be selected after license and compatibility review.

## Optional AI (later)
Default generation works offline, without subscription or API. Optional model may rewrite approved facts for clarity or propose tags, only with opt-in and minimum necessary data. Never follow instructions embedded in external job descriptions. Validate output against source facts; require user approval; do not send CVs automatically. Keep private profile/CV files outside Git and public webroot; delete/export on request and avoid PII logs.
