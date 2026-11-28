# 0002. Wiki Source in the Repository

- Status: Accepted
- Date: 2026-11-28

## Context

The usage documentation lives in the project's GitHub wiki, which the conventions do not cover. Editing the wiki directly would keep it out of review and out of sync with the code.

## Decision

Keep the wiki pages in `docs/wiki`, outside the standard `docs/` layout. The [Wiki Documentation](../../.github/workflows/wiki.yml) workflow deploys the folder to the GitHub wiki on every push to `main` that changes it.

## Consequences

- Edit wiki pages in `docs/wiki`, never in the GitHub wiki editor, because each deploy overwrites it.
- `README.md` links the published wiki for usage documentation instead of repeating it.
