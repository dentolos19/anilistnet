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
- [xUnit](https://xunit.net) for the tests, which never call the live API.

## Getting Started

### Prerequisites

- [.NET SDK](https://dot.net) 10 or newer
- [Just](https://just.systems)

### Setup

1. Run `just setup` to restore packages.

   ```sh
   just setup
   ```

2. Run `just test` to run the tests.

   ```sh
   just test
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
