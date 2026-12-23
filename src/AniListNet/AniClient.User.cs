using AniListNet.Helpers;
using AniListNet.Objects;
using AniListNet.Parameters;

namespace AniListNet;

public partial class AniClient
{
    public Task<AniPagination<User>> GetUserFollowersAsync(int userId,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetUserFollowersAsync(userId, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserFollowersAsync(int, AniPaginationOptions)"/>
    public async Task<AniPagination<User>> GetUserFollowersAsync(int userId, AniPaginationOptions? paginationOptions,
        CancellationToken cancellationToken)
    {
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Page", new GqlSelection[]
        {
            new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
            new("followers", GqlParser.ParseToSelections<User>(), new GqlParameter[]
            {
                new("userId", userId)
            })
        }, paginationOptions.ToParameters());
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<User>(response["Page"], "followers");
    }

    public Task<AniPagination<User>> GetUserFollowingsAsync(int userId,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetUserFollowingsAsync(userId, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserFollowingsAsync(int, AniPaginationOptions)"/>
    public async Task<AniPagination<User>> GetUserFollowingsAsync(int userId, AniPaginationOptions? paginationOptions,
        CancellationToken cancellationToken)
    {
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Page", new GqlSelection[]
        {
            new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
            new("following", GqlParser.ParseToSelections<User>(), new GqlParameter[]
            {
                new("userId", userId)
            })
        }, paginationOptions.ToParameters());
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<User>(response["Page"], "following");
    }

    public Task<AniPagination<MediaEntry>> GetUserEntriesAsync(int userId, MediaEntryFilter? filter = null,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetUserEntriesAsync(userId, filter, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserEntriesAsync(int, MediaEntryFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<MediaEntry>> GetUserEntriesAsync(int userId, MediaEntryFilter? filter,
        AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        filter ??= new MediaEntryFilter();
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Page", new GqlSelection[]
        {
            new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
            new("mediaList", GqlParser.ParseToSelections<MediaEntry>(), new GqlParameter[]
            {
                new("userId", userId)
            }.Concat(filter.ToParameters()))
        }, paginationOptions.ToParameters());
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<MediaEntry>(response["Page"], "mediaList");
    }

    public Task<MediaEntryCollection> GetUserEntryCollectionAsync(int userId, MediaType type,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetUserEntryCollectionAsync(userId, type, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserEntryCollectionAsync(int, MediaType, AniPaginationOptions)"/>
    public async Task<MediaEntryCollection> GetUserEntryCollectionAsync(int userId, MediaType type,
        AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("MediaListCollection", GqlParser.ParseToSelections<MediaEntryCollection>(),
            new GqlParameter[]
            {
                new("userId", userId),
                new("type", type),
                new("chunk", paginationOptions.PageIndex),
                new("perChunk", paginationOptions.PageSize)
            });
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<MediaEntryCollection>(response["MediaListCollection"]);
    }

    public Task<MediaListCollection> GetUserListCollectionAsync(int userId, MediaType type)
    {
        return GetUserListCollectionAsync(userId, type, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserListCollectionAsync(int, MediaType)"/>
    public async Task<MediaListCollection> GetUserListCollectionAsync(int userId, MediaType type,
        CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("MediaListCollection", GqlParser.ParseToSelections<MediaListCollection>(),
            new GqlParameter[]
            {
                new("userId", userId),
                new("type", type)
            });
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<MediaListCollection>(response["MediaListCollection"]);
    }

    public Task<AniPagination<MediaReview>> GetUserMediaReviewsAsync(int userId, MediaReviewFilter? filter = null,
        AniPaginationOptions? pagination = null)
    {
        return GetUserMediaReviewsAsync(userId, filter, pagination, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserMediaReviewsAsync(int, MediaReviewFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<MediaReview>> GetUserMediaReviewsAsync(int userId, MediaReviewFilter? filter,
        AniPaginationOptions? pagination, CancellationToken cancellationToken)
    {
        filter ??= new MediaReviewFilter();
        pagination ??= new AniPaginationOptions();
        var selections = new GqlSelection("Page")
        {
            Parameters = pagination.ToParameters(),
            Selections = new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("reviews", GqlParser.ParseToSelections<MediaReview>(), filter.ToParameters().Concat(
                    new GqlParameter[]
                    {
                        new("userId", userId)
                    }))
            }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<MediaReview>(response["Page"], "reviews");
    }

    public Task<AniPagination<Media>> GetUserAnimeFavoritesAsync(int userId,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetUserAnimeFavoritesAsync(userId, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserAnimeFavoritesAsync(int, AniPaginationOptions)"/>
    public Task<AniPagination<Media>> GetUserAnimeFavoritesAsync(int userId, AniPaginationOptions? paginationOptions,
        CancellationToken cancellationToken)
    {
        paginationOptions ??= new AniPaginationOptions();
        return GetUserFavoritesAsync<Media>(userId, "anime", paginationOptions, cancellationToken);
    }

    public Task<AniPagination<Media>> GetUserMangaFavoritesAsync(int userId,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetUserMangaFavoritesAsync(userId, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserMangaFavoritesAsync(int, AniPaginationOptions)"/>
    public Task<AniPagination<Media>> GetUserMangaFavoritesAsync(int userId, AniPaginationOptions? paginationOptions,
        CancellationToken cancellationToken)
    {
        paginationOptions ??= new AniPaginationOptions();
        return GetUserFavoritesAsync<Media>(userId, "manga", paginationOptions, cancellationToken);
    }

    public Task<AniPagination<Character>> GetUserCharacterFavoritesAsync(int userId,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetUserCharacterFavoritesAsync(userId, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserCharacterFavoritesAsync(int, AniPaginationOptions)"/>
    public Task<AniPagination<Character>> GetUserCharacterFavoritesAsync(int userId,
        AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        paginationOptions ??= new AniPaginationOptions();
        return GetUserFavoritesAsync<Character>(userId, "characters", paginationOptions, cancellationToken);
    }

    public Task<AniPagination<Staff>> GetUserStaffFavoritesAsync(int userId,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetUserStaffFavoritesAsync(userId, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserStaffFavoritesAsync(int, AniPaginationOptions)"/>
    public Task<AniPagination<Staff>> GetUserStaffFavoritesAsync(int userId, AniPaginationOptions? paginationOptions,
        CancellationToken cancellationToken)
    {
        paginationOptions ??= new AniPaginationOptions();
        return GetUserFavoritesAsync<Staff>(userId, "staff", paginationOptions, cancellationToken);
    }

    public Task<AniPagination<Studio>> GetUserStudioFavoritesAsync(int userId,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetUserStudioFavoritesAsync(userId, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserStudioFavoritesAsync(int, AniPaginationOptions)"/>
    public Task<AniPagination<Studio>> GetUserStudioFavoritesAsync(int userId, AniPaginationOptions? paginationOptions,
        CancellationToken cancellationToken)
    {
        paginationOptions ??= new AniPaginationOptions();
        return GetUserFavoritesAsync<Studio>(userId, "studios", paginationOptions, cancellationToken);
    }

    /* below are methods made for private use */

    private async Task<AniPagination<TObject>> GetUserFavoritesAsync<TObject>(int userId, string type,
        AniPaginationOptions paginationOptions, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("User", new GqlSelection[]
        {
            new("favourites", new GqlSelection[]
            {
                new(type, new GqlSelection[]
                {
                    new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                    new("nodes", GqlParser.ParseToSelections<TObject>())
                }, paginationOptions.ToParameters())
            })
        }, new GqlParameter[]
        {
            new("id", userId)
        });
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<TObject>(response["User"]!["favourites"]![type], "nodes");
    }
}
