<img alt="AniList.NET" src="banner.png">

---

AniList.NET is a .NET library that wraps the [AniList](https://anilist.co) GraphQL API, so .NET developers can search, query, and update AniList data with typed methods instead of writing GraphQL by hand. It is published on NuGet as [`AniListNet`](https://nuget.org/packages/AniListNet) and targets .NET Standard 2.1.

The project is no longer actively maintained, and it does not implement the full API. For the API itself, see the [AniList Docs](https://docs.anilist.co).

## Features

- **Authentication**: Sign in with an AniList access token through `TryAuthenticateAsync`.
- **Search**: Find anime, manga, characters, staff, studios, and users, with filters.
- **Media Details**: Get relations, characters, staff, studios, recommendations, reviews, schedules, and trends.
- **People and Studios**: Get the media a character, staff member, or studio appeared in or worked on.
- **Users**: Get followers, followings, entries, list collections, and favorites.
- **Mutations**: Update user options, list entries, follows, favorites, reviews, and recommendations.
- **Pagination and Rate Limits**: Page through results and observe rate limits through the `RateChanged` event.

## Tech Stack

- [.NET Standard 2.1](https://learn.microsoft.com/dotnet/standard/net-standard) for the library.
- [Newtonsoft.Json](https://www.newtonsoft.com/json) for building queries and parsing responses.
- [NUnit](https://nunit.org) with [DotNetEnv](https://github.com/tonerdo/dotnet-env) for the tests on .NET 8.

## Getting Started

### Prerequisites

- [.NET SDK](https://dot.net) 8 or newer, with the .NET 8 runtime for the tests
- [Just](https://just.systems)

### Setup

1. Copy `src/AniListNet.Tests/.env.template` to `src/AniListNet.Tests/.env` and set `AUTH_TOKEN` to an AniList access token. See [Authenticating with AniList](https://github.com/dentolos19/AniListNet/wiki/Tutorials#authenticating-with-anilist).

   ```sh
   cp src/AniListNet.Tests/.env.template src/AniListNet.Tests/.env
   ```

2. Run `just setup` to restore packages.

   ```sh
   just setup
   ```

3. Run `just start` to run the tests against the live AniList API.

   ```sh
   just start
   ```

To use the library in a project, install the package.

```sh
dotnet add package AniListNet
```

## Documentation

- [Wiki](https://github.com/dentolos19/AniListNet/wiki)
- [Agent Instructions](AGENTS.md)
- [Product Specifications](PRODUCT.md)
- [Documentation Guidelines](docs/README.md)
- [Publishing](docs/guides/publishing.md)

## License

Licensed under the [MIT License](LICENSE).
