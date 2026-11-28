# Agent Instructions

AniList.NET is a .NET Standard 2.1 library, published to NuGet as `AniListNet`, that wraps the AniList GraphQL API. It has no app, so `just start` runs the NUnit tests in `src/AniListNet.Tests` against the live API.

## Commands

- `just setup`: Run `just install`.
- `just install`: Restore NuGet packages for the solution.
- `just start`: Run the tests. Tests that mutate user data need `AUTH_TOKEN` in `src/AniListNet.Tests/.env`.
- `just build`: Build the solution.
- `just check`: Format with `dotnet format`, then build.

## Stack

C# on .NET Standard 2.1 with Newtonsoft.Json, tested with NUnit, DotNetEnv, and ObjectDumper.NET on .NET 8, with the GitHub wiki deployed from `docs/wiki` by GitHub Actions.

## Rules

- Edit wiki pages in `docs/wiki`; pushing them to `main` deploys the GitHub wiki. See [Wiki Source in the Repository](docs/decisions/0002-wiki-source-in-repository.md).
- The tests call the live AniList API and some change the authenticated user's data, so use a test account token.

## Documentation

- [Product Specifications](PRODUCT.md)
- [Documentation Guidelines](docs/README.md)
- [Publishing](docs/guides/publishing.md)
