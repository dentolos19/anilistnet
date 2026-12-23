using AniListNet.Helpers;
using AniListNet.Objects;
using AniListNet.Parameters;

namespace AniListNet;

public partial class AniClient
{
    /// <summary>
    /// Gets tags associated with the given media ID.
    /// </summary>
    public Task<MediaTag[]> GetMediaTagsAsync(int mediaId)
    {
        return GetMediaTagsAsync(mediaId, CancellationToken.None);
    }

    /// <inheritdoc cref="GetMediaTagsAsync(int)"/>
    public async Task<MediaTag[]> GetMediaTagsAsync(int mediaId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("Media")
        {
            Parameters = new GqlParameter[] { new("id", mediaId) },
            Selections = new GqlSelection[] { new("tags", GqlParser.ParseToSelections<MediaTag>()) }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<MediaTag[]>(response["Media"]!["tags"]);
    }

    /// <summary>
    /// Gets relations associated with the given media ID.
    /// </summary>
    public Task<MediaRelationEdge[]> GetMediaRelationsAsync(int mediaId)
    {
        return GetMediaRelationsAsync(mediaId, CancellationToken.None);
    }

    /// <inheritdoc cref="GetMediaRelationsAsync(int)"/>
    public async Task<MediaRelationEdge[]> GetMediaRelationsAsync(int mediaId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("Media")
        {
            Parameters = new GqlParameter[] { new("id", mediaId) },
            Selections = new GqlSelection[]
            {
                new("relations", new GqlSelection[]
                {
                    new("edges", GqlParser.ParseToSelections<MediaRelationEdge>())
                })
            }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<MediaRelationEdge[]>(response["Media"]!["relations"]!["edges"]);
    }

    /// <summary>
    /// Gets characters associated with the given media ID.
    /// </summary>
    public Task<AniPagination<CharacterEdge>> GetMediaCharactersAsync(int mediaId,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetMediaCharactersAsync(mediaId, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetMediaCharactersAsync(int, AniPaginationOptions)"/>
    public async Task<AniPagination<CharacterEdge>> GetMediaCharactersAsync(int mediaId,
        AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Media")
        {
            Parameters = new GqlParameter[] { new("id", mediaId) },
            Selections = new GqlSelection[]
            {
                new("characters")
                {
                    Parameters = new GqlParameter[] { new("sort", CharacterSort.Role) }
                        .Concat(paginationOptions.ToParameters()).ToArray(),
                    Selections = new GqlSelection[]
                    {
                        new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                        new("edges", GqlParser.ParseToSelections<CharacterEdge>())
                    }
                }
            }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<CharacterEdge>(response["Media"]!["characters"], "edges");
    }

    /// <summary>
    /// Gets staff members associated with the given media ID.
    /// </summary>
    public Task<AniPagination<StaffEdge>> GetMediaStaffAsync(int mediaId,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetMediaStaffAsync(mediaId, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetMediaStaffAsync(int, AniPaginationOptions)"/>
    public async Task<AniPagination<StaffEdge>> GetMediaStaffAsync(int mediaId,
        AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Media", new GqlSelection[]
        {
            new("staff", new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("edges", GqlParser.ParseToSelections<StaffEdge>())
            }, paginationOptions.ToParameters())
        }, new GqlParameter[]
        {
            new("id", mediaId)
        });
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<StaffEdge>(response["Media"]!["staff"], "edges");
    }

    /// <summary>
    /// Gets studios associated with the given media ID.
    /// </summary>
    public Task<StudioEdge[]> GetMediaStudiosAsync(int mediaId)
    {
        return GetMediaStudiosAsync(mediaId, CancellationToken.None);
    }

    /// <inheritdoc cref="GetMediaStudiosAsync(int)"/>
    public async Task<StudioEdge[]> GetMediaStudiosAsync(int mediaId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("Media", new GqlSelection[]
        {
            new("studios", new GqlSelection[]
            {
                new("edges", GqlParser.ParseToSelections<StudioEdge>())
            })
        }, new GqlParameter[]
        {
            new("id", mediaId)
        });
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<StudioEdge[]>(response["Media"]!["studios"]!["edges"]);
    }

    /// <summary>
    /// Gets recommendations associated with the given media ID.
    /// </summary>
    public Task<AniPagination<MediaRecommendationEdge>> GetMediaRecommendationsAsync(int mediaId,
        AniPaginationOptions? paginationOptions = null)
    {
        return GetMediaRecommendationsAsync(mediaId, paginationOptions, CancellationToken.None);
    }

    /// <inheritdoc cref="GetMediaRecommendationsAsync(int, AniPaginationOptions)"/>
    public async Task<AniPagination<MediaRecommendationEdge>> GetMediaRecommendationsAsync(int mediaId,
        AniPaginationOptions? paginationOptions, CancellationToken cancellationToken)
    {
        paginationOptions ??= new AniPaginationOptions();
        var selections = new GqlSelection("Media", new GqlSelection[]
        {
            new("recommendations", new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("edges", GqlParser.ParseToSelections<MediaRecommendationEdge>())
            }, paginationOptions.ToParameters())
        }, new GqlParameter[]
        {
            new("id", mediaId)
        });
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<MediaRecommendationEdge>(response["Media"]!["recommendations"], "edges");
    }

    /// <summary>
    /// Gets reviews associated with the given media ID.
    /// </summary>
    public Task<AniPagination<MediaReview>> GetMediaReviewsAsync(int mediaId, MediaReviewFilter? filter = null,
        AniPaginationOptions? pagination = null)
    {
        return GetMediaReviewsAsync(mediaId, filter, pagination, CancellationToken.None);
    }

    /// <inheritdoc cref="GetMediaReviewsAsync(int, MediaReviewFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<MediaReview>> GetMediaReviewsAsync(int mediaId, MediaReviewFilter? filter,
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
                        new("mediaId", mediaId)
                    }))
            }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<MediaReview>(response["Page"], "reviews");
    }

    /* below is properties only for the authenticated user */

    public Task<MediaEntry?> GetMediaEntryAsync(int mediaId)
    {
        return GetMediaEntryAsync(mediaId, CancellationToken.None);
    }

    /// <inheritdoc cref="GetMediaEntryAsync(int)"/>
    public async Task<MediaEntry?> GetMediaEntryAsync(int mediaId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("Media")
        {
            Parameters = new GqlParameter[] { new("id", mediaId) },
            Selections = new GqlSelection[] { new("mediaListEntry", GqlParser.ParseToSelections<MediaEntry>()) }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<MediaEntry?>(response["Media"]!["mediaListEntry"]);
    }
}
