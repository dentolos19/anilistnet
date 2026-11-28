# 0001. .NET Library

- Status: Accepted
- Date: 2026-11-28

## Context

The project conventions prefer TypeScript with Bun or Python with uv. AniList.NET exists to give .NET applications a typed AniList client distributed through NuGet.

## Decision

Keep C# with the .NET SDK, targeting .NET Standard 2.1 for the library and .NET 8 for the NUnit tests. The `Justfile` wraps `dotnet restore`, `dotnet test`, `dotnet build`, and `dotnet format`. A TypeScript or Python rewrite would not serve .NET consumers.

## Consequences

- Formatting comes from `dotnet format` with the root `.editorconfig` instead of Bun or Ruff.
- There is no NuGet lock file, so `just install` runs `dotnet restore` without locked mode.
- The library has no app, so `just start` runs the tests.
