# Product Specifications

## Purpose

AniList.NET gives .NET developers a simpler way to access and interact with the [AniList](https://anilist.co) GraphQL API through typed methods and models, without writing GraphQL queries by hand.

## Users

- **.NET Developers**: Build apps, bots, and tools that read or update AniList data, installing the library from NuGet.

## Core Features

- **Client**: [`AniClient`](src/AniListNet/AniClient.cs) sends queries to `https://graphql.anilist.co` and throws `AniException` with the query and response when a request fails. Every request accepts a `CancellationToken`.
- **Authentication**: `TryAuthenticateAsync` signs in with a user's access token and reports whether it succeeded.
- **Search**: Search media, characters, staff, studios, and users with filter objects in [`src/AniListNet/Parameters`](src/AniListNet/Parameters).
- **Queries**: Get genres, tags, media, reviews, airing schedules, trending media, characters, staff, studios, and users, plus each one's related media, characters, staff, studios, recommendations, and reviews.
- **User Data**: Get followers, followings, entries, entry and list collections, and favorites.
- **Mutations**: For the authenticated user, update options, save and delete entries, save, delete, and rate reviews, save recommendations, follow users, and toggle favorites.
- **Pagination**: Paged methods take `AniPaginationOptions` and return `AniPagination<T>` with page details.
- **Rate Limits**: The `RateChanged` event reports the rate limit, remaining requests, and retry time from response headers. A rejected request also carries the wait in `AniException.RetryAfter`; callers decide when to retry.

## Scope

- The library covers the AniList features listed in the [wiki's Features page](docs/wiki/Features.md).
- Models live in [`src/AniListNet/Objects`](src/AniListNet/Objects), and GraphQL selections are built from attributes in [`src/AniListNet/Helpers`](src/AniListNet/Helpers).
- Tests in [`tests/AniListNet.Tests`](tests/AniListNet.Tests) use a fake HTTP handler and never call the live API.

### Out of Scope

- Full coverage of the AniList API, including notifications and user activities.
- Obtaining access tokens; callers supply a token from AniList's OAuth flow.
- Active maintenance; the project accepts only occasional structural changes.
