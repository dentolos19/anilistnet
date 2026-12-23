# 0003. Offline Tests with xUnit

- Status: Accepted
- Date: 2026-12-23

## Context

The NUnit tests called the live AniList API. They needed a real token, changed that user's data, ran into the rate limit, and could not run in CI. Many had no assertions, and none covered escaping or error responses.

## Decision

Replace them with xUnit tests in `tests/` that run against a fake `HttpMessageHandler`, passed through an internal `AniClient` constructor. Keeping the live tests beside the new ones was the alternative, but they would still need a token and network access. This replaces the test framework named in [0001](0001-dotnet-library.md).

## Consequences

- The tests run anywhere, including in the Quality Gate workflow, without secrets.
- They do not notice when the live API changes.
- The tests target .NET 10 and roll forward to newer runtimes. `global.json` selects Microsoft.Testing.Platform, which xUnit v3 needs on current SDKs.
