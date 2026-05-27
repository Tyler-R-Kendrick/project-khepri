---
applyTo: "**/*"
description: "Reliable verification and flaky test optimization"
---

# Reliable Verification

When a test, browser check, build, or eval flakes, treat the instability as a product issue in the verification surface. Improve the test so it proves user-visible behavior deterministically instead of only increasing retries or timeouts.

Prefer these fixes:

- Wait for explicit application state, stable selectors, network responses, process readiness, or persisted data instead of fixed sleeps.
- Assert behavior and durable evidence before screenshots or cosmetic checks.
- Keep external services, ports, databases, clocks, and generated files isolated per run.
- Capture enough diagnostics on failure to make the next fix obvious: command, URL, selector or query, response status, relevant log path, and screenshot when a browser is involved.
- Move reusable reliability improvements into shared validation scripts, helpers, skills, hooks, or instructions so later agents inherit the fix.

Only add broad retries after removing known nondeterminism, and document what risk remains.
