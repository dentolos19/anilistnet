using AniListNet.Helpers;
using AniListNet.Objects;
using AniListNet.Parameters;

namespace AniListNet;

public partial class AniClient
{
    /// <summary>
    /// Gets the media that the character was part of.
    /// </summary>
    public Task<AniPagination<MediaCharacterEdge>> GetCharacterMediaAsync(int characterId,
        GetMediaFilter? filter = null, AniPaginationOptions? paginationOptions = null)
    {
        return GetCharacterMediaAsync(characterId, filter, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetCharacterMediaAsync(int, GetMediaFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<MediaCharacterEdge>> GetCharacterMediaAsync(int characterId,
        GetMediaFilter? filter, AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        filter ??= new GetMediaFilter();
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Character", new GqlSelection[]
            {
                new(
                    "media",
                    new GqlSelection[]
                    {
                        new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                        new("edges", GqlParser.ParseToSelections<MediaCharacterEdge>())
                    },
                    filter.ToParameters().Concat(paginationOptions.ToParameters())
                )
            },
            new GqlParameter[]
            {
                new("id", characterId)
            });
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<MediaCharacterEdge>(response["Character"]!["media"], "edges");
    }

    /// <summary>
    /// Gets the media that the staff was involved in.
    /// </summary>
    public Task<AniPagination<MediaStaffEdge>> GetStaffProductionMediaAsync(int staffId,
        GetMediaFilter? filter = null, AniPaginationOptions? paginationOptions = null)
    {
        return GetStaffProductionMediaAsync(staffId, filter, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetStaffProductionMediaAsync(int, GetMediaFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<MediaStaffEdge>> GetStaffProductionMediaAsync(int staffId, GetMediaFilter? filter,
        AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        filter ??= new GetMediaFilter();
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Staff", new GqlSelection[]
        {
            new("staffMedia", new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("edges", GqlParser.ParseToSelections<MediaStaffEdge>())
            }, filter.ToParameters().Concat(paginationOptions.ToParameters()))
        }, new GqlParameter[]
        {
            new("id", staffId)
        });
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<MediaStaffEdge>(response["Staff"]!["staffMedia"], "edges");
    }

    /// <summary>
    /// Gets the media that the staff voiced in.
    /// AniList cannot filter this by <see cref="GetMediaFilter.Type"/> and rejects the request when it is set.
    /// </summary>
    public Task<AniPagination<MediaStaffEdge>> GetStaffVoicedMediaAsync(int staffId,
        GetMediaFilter? filter = null, AniPaginationOptions? paginationOptions = null)
    {
        return GetStaffVoicedMediaAsync(staffId, filter, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetStaffVoicedMediaAsync(int, GetMediaFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<MediaStaffEdge>> GetStaffVoicedMediaAsync(int staffId, GetMediaFilter? filter,
        AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        filter ??= new GetMediaFilter();
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Staff", new GqlSelection[]
        {
            new("characterMedia", new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("edges", GqlParser.ParseToSelections<MediaStaffEdge>())
            }, filter.ToParameters().Concat(paginationOptions.ToParameters()))
        }, new GqlParameter[]
        {
            new("id", staffId)
        });
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<MediaStaffEdge>(response["Staff"]!["characterMedia"], "edges");
    }

    /// <summary>
    /// Gets the characters that the staff voiced for.
    /// </summary>
    public Task<AniPagination<CharacterEdge>> GetStaffVoicedCharactersAsync(int staffId,
        CharacterSort sort = CharacterSort.Relevance, AniPaginationOptions? paginationOptions = null)
    {
        return GetStaffVoicedCharactersAsync(staffId, sort, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetStaffVoicedCharactersAsync(int, CharacterSort, AniPaginationOptions)"/>
    public async Task<AniPagination<CharacterEdge>> GetStaffVoicedCharactersAsync(int staffId, CharacterSort sort,
        AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Staff", new GqlSelection[]
        {
            new("characters", new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("edges", GqlParser.ParseToSelections<CharacterEdge>())
            }, new GqlParameter[]
            {
                new("sort", sort)
            }.Concat(paginationOptions.ToParameters()))
        }, new GqlParameter[]
        {
            new("id", staffId)
        });
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<CharacterEdge>(response["Staff"]!["characters"], "edges");
    }

    /// <summary>
    /// Gets the media that the studio produced.
    /// AniList cannot filter this by <see cref="GetMediaFilter.Type"/> and rejects the request when it is set.
    /// </summary>
    public Task<AniPagination<MediaStudioEdge>> GetStudioMediaAsync(int studioId, GetMediaFilter? filter = null,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetStudioMediaAsync(studioId, filter, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetStudioMediaAsync(int, GetMediaFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<MediaStudioEdge>> GetStudioMediaAsync(int studioId, GetMediaFilter? filter,
        AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        filter ??= new GetMediaFilter();
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Studio", new GqlSelection[]
        {
            new("media", new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("edges", GqlParser.ParseToSelections<MediaStudioEdge>())
            }, filter.ToParameters().Concat(paginationOptions.ToParameters()))
        }, new GqlParameter[]
        {
            new("id", studioId)
        });
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<MediaStudioEdge>(response["Studio"]!["media"], "edges");
    }
}
