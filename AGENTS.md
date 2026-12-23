# Agent Instructions

AniList.NET is a .NET Standard 2.1 library, published to NuGet as `AniListNet`, that wraps the AniList GraphQL API. It has no app, so `just start` runs the tests.

## Commands

- `just setup`: Run `just install`.
- `just install`: Restore NuGet packages for the solution.
- `just start`: Run the tests.
- `just build`: Build the library and tests.
- `just check`: Format with `dotnet format`, then build.
- `just test`: Run the offline tests in `tests/`.
- `just secure`: Check for leaked secrets, vulnerable packages, and unsafe workflows and code. Needs Docker and uv.

## Stack

C# on .NET Standard 2.1 with Newtonsoft.Json, tested with xUnit on .NET 10, with the GitHub wiki deployed from `docs/wiki` by GitHub Actions.

## Rules

- Keep the public API compatible with the published package. Add overloads instead of optional parameters, and mark a replaced member `[Obsolete]` instead of removing it.
- Pass caller input to queries as plain values, which `GqlParser` escapes. `GqlLiteral` writes its text unescaped, so use it only for enum names.
- Never call the live API from a test. Use `FakeHandler`. See [Offline Tests with xUnit](docs/decisions/0003-offline-tests-with-xunit.md).
- Edit wiki pages in `docs/wiki`; pushing them to `main` deploys the GitHub wiki. See [Wiki Source in the Repository](docs/decisions/0002-wiki-source-in-repository.md).

## Documentation

- [Product Specifications](PRODUCT.md)
- [Documentation Guidelines](docs/README.md)
- [Publishing](docs/guides/publishing.md)
