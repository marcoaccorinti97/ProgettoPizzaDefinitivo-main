# Contributing

## Branch Strategy

- Use `main` for stable integration.
- Use feature branches with prefixes:
  - `backend/<feature-name>`
  - `frontend/<feature-name>`
  - `docs/<feature-name>`

## Commit Convention

Use concise messages with scope:

- `backend: add recipe-line fallback usage`
- `frontend: improve inventory screen state`
- `docs: align school report to implementation`

## Pull Requests

Before opening a PR:

1. Run backend build and tests.
2. Run frontend build.
3. Update docs when behavior changes.
4. Keep changes small and reviewable.

PR requirements:

1. Clear summary of problem and solution.
2. Linked test evidence.
3. No unrelated file churn.

## Code Style

- Preserve existing naming and architecture.
- Prefer incremental changes over broad refactors.
- Keep API contracts backward compatible unless explicitly approved.
