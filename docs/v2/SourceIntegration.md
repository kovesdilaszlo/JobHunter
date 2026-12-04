# Source Integration

## Approach
Hybrid source manager; multiple source instances per profile. Prefer documented API or RSS, then permitted JSON-LD/HTML extraction, and browser rendering only when needed and allowed. Do not use anti-bot bypass, CAPTCHA solving, proxy rotation or unauthorized authenticated scraping.

| Source | Proposed integration |
|---|---|
| Jooble | Existing REST API; local 100/day quota, configurable; UTC rollover assumption not provider-confirmed |
| Greenhouse / Lever | Documented public job-board endpoints, subject to terms and board configuration |
| LinkedIn / Profession.hu | Permitted job alert import, manual URL and saved searches; no unauthorized scraping |
| No Fluff Jobs | Investigate authorized access; manual link initially |
| Custom career page | Approved host, JSON-LD JobPosting or configured CSS selectors; optional Playwright |
| RSS / email | Allowed feeds or user-authorized alerts; deduplicate messages and URLs |

## Custom source settings
Name, allowed host(s), URL, method, job container/title/company/location/link selectors, pagination, maximum pages/results, timeouts, rate limits, activation, schedule and optional secret reference. Validate and preview a small sample before enabling. For missing company/location, retain unknown values rather than inventing facts. Reject invalid HTTP(S) URL or missing title. Keep source provenance and discovery time.

## Security and operations
Only HTTP(S), prefer HTTPS; block loopback, private, link-local, metadata and reserved destinations, validate resolved addresses and each redirect, protect against DNS rebinding, cap bytes/pages/time, isolate browser execution and disable unnecessary network access. Respect terms, permissions, robots directives and provider quotas; stop on 401/403/429 or challenges as appropriate. Do not log secrets or imported personal data. Treat HTML and job text as untrusted; sanitize display. Do not fetch arbitrary private URLs by default.

Run sequentially or with bounded concurrency, preserve successful sources on failure and record per-source counts. Retry transient errors conservatively respecting Retry-After; quota reservation counts attempts. Maintain fixtures and selector tests; disable broken sources pending review. JobHunter cannot guarantee complete or fresh coverage of every site.
