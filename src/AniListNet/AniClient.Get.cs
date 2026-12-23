using AniListNet.Helpers;
using AniListNet.Objects;
using AniListNet.Parameters;

namespace AniListNet;

public partial class AniClient
{
    /// <summary>
    /// Gets a collection of supported genres.
    /// </summary>
    public Task<string[]> GetGenreCollectionAsync()
    {
        return GetGenreCollectionAsync(CancellationToken.None);
    }

    /// <inheritdoc cref="GetGenreCollectionAsync()"/>
    public async Task<string[]> GetGenreCollectionAsync(CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("GenreCollection");
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<string[]>(response["GenreCollection"]);
    }

    /// <summary>
    /// Gets a collection of supported tags.
    /// </summary>
    public Task<MediaTag[]> GetTagCollectionAsync()
    {
        return GetTagCollectionAsync(CancellationToken.None);
    }

    /// <inheritdoc cref="GetTagCollectionAsync()"/>
    public async Task<MediaTag[]> GetTagCollectionAsync(CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("MediaTagCollection")
        {
            Selections = GqlParser.ParseToSelections<MediaTag>().ToArray()
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<MediaTag[]>(response["MediaTagCollection"]);
    }

    /// <summary>
    /// Gets the media with the given ID.
    /// </summary>
    public Task<Media> GetMediaAsync(int mediaId)
    {
        return GetMediaAsync(mediaId, CancellationToken.None);
    }

    /// <inheritdoc cref="GetMediaAsync(int)"/>
    public async Task<Media> GetMediaAsync(int mediaId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("Media")
        {
            Parameters = new GqlParameter[] { new("id", mediaId) },
            Selections = GqlParser.ParseToSelections<Media>().ToArray()
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<Media>(response["Media"]);
    }

    /// <summary>
    /// Gets the review with the given ID.
    /// </summary>
    public Task<MediaReview> GetMediaReviewAsync(int reviewId)
    {
        return GetMediaReviewAsync(reviewId, CancellationToken.None);
    }

    /// <inheritdoc cref="GetMediaReviewAsync(int)"/>
    public async Task<MediaReview> GetMediaReviewAsync(int reviewId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("Review")
        {
            Parameters = new GqlParameter[] { new("id", reviewId) },
            Selections = GqlParser.ParseToSelections<MediaReview>().ToArray()
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<MediaReview>(response["Review"]);
    }

    /// <summary>
    /// Gets collection of media schedules.
    /// </summary>
    public Task<AniPagination<MediaSchedule>> GetMediaSchedulesAsync(MediaSchedulesFilter? filter = null,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetMediaSchedulesAsync(filter, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetMediaSchedulesAsync(MediaSchedulesFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<MediaSchedule>> GetMediaSchedulesAsync(MediaSchedulesFilter? filter,
        AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        filter ??= new MediaSchedulesFilter();
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Page")
        {
            Parameters = paginationOptions.ToParameters(),
            Selections = new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("airingSchedules", GqlParser.ParseToSelections<MediaSchedule>(), filter.ToParameters())
            }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<MediaSchedule>(response["Page"], "airingSchedules");
    }

    /// <summary>
    /// Gets collection of trending media.
    /// </summary>
    public Task<AniPagination<MediaTrend>> GetTrendingMediaAsync(MediaTrendFilter? filter = null,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetTrendingMediaAsync(filter, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetTrendingMediaAsync(MediaTrendFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<MediaTrend>> GetTrendingMediaAsync(MediaTrendFilter? filter,
        AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        filter ??= new MediaTrendFilter();
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Page")
        {
            Parameters = paginationOptions.ToParameters(),
            Selections = new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("mediaTrends", GqlParser.ParseToSelections<MediaTrend>(), filter.ToParameters())
            }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<MediaTrend>(response["Page"], "mediaTrends");
    }

    /// <summary>
    /// Gets the character with the given ID.
    /// </summary>
    public Task<Character> GetCharacterAsync(int characterId)
    {
        return GetCharacterAsync(characterId, CancellationToken.None);
    }

    /// <inheritdoc cref="GetCharacterAsync(int)"/>
    public async Task<Character> GetCharacterAsync(int characterId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("Character")
        {
            Parameters = new GqlParameter[] { new("id", characterId) },
            Selections = GqlParser.ParseToSelections<Character>()
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<Character>(response["Character"]);
    }

    /// <summary>
    /// Gets the staff with the given ID.
    /// </summary>
    public Task<Staff> GetStaffAsync(int staffId)
    {
        return GetStaffAsync(staffId, CancellationToken.None);
    }

    /// <inheritdoc cref="GetStaffAsync(int)"/>
    public async Task<Staff> GetStaffAsync(int staffId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("Staff")
        {
            Parameters = new GqlParameter[] { new("id", staffId) },
            Selections = GqlParser.ParseToSelections<Staff>()
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<Staff>(response["Staff"]);
    }

    /// <summary>
    /// Gets the studio with the given ID.
    /// </summary>
    public Task<Studio> GetStudioAsync(int studioId)
    {
        return GetStudioAsync(studioId, CancellationToken.None);
    }

    /// <inheritdoc cref="GetStudioAsync(int)"/>
    public async Task<Studio> GetStudioAsync(int studioId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("Studio")
        {
            Parameters = new GqlParameter[] { new("id", studioId) },
            Selections = GqlParser.ParseToSelections<Studio>()
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<Studio>(response["Studio"]);
    }

    /// <summary>
    /// Gets the user with the given ID.
    /// </summary>
    public Task<User> GetUserAsync(int userId)
    {
        return GetUserAsync(userId, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserAsync(int)"/>
    public async Task<User> GetUserAsync(int userId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("User")
        {
            Parameters = new GqlParameter[] { new("id", userId) },
            Selections = GqlParser.ParseToSelections<User>()
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<User>(response["User"]);
    }
}
