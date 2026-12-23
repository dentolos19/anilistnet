using AniListNet.Helpers;
using AniListNet.Objects;
using AniListNet.Parameters;

namespace AniListNet;

public partial class AniClient
{
    public Task<User> GetAuthenticatedUserAsync()
    {
        return GetAuthenticatedUserAsync(CancellationToken.None);
    }

    /// <inheritdoc cref="GetAuthenticatedUserAsync()"/>
    public async Task<User> GetAuthenticatedUserAsync(CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("Viewer")
        {
            Selections = GqlParser.ParseToSelections<User>()
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<User>(response["Viewer"]);
    }

    public Task<User> UpdateUserOptionsAsync(UserOptionsMutation mutation)
    {
        return UpdateUserOptionsAsync(mutation, CancellationToken.None);
    }

    /// <inheritdoc cref="UpdateUserOptionsAsync(UserOptionsMutation)"/>
    public async Task<User> UpdateUserOptionsAsync(UserOptionsMutation mutation, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("UpdateUser")
        {
            Parameters = mutation.ToParameters(),
            Selections = GqlParser.ParseToSelections<User>()
        };
        var response = await PostMutationAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<User>(response["UpdateUser"]);
    }

    /// <summary>
    /// Create or update a media entry.
    /// </summary>
    public Task<MediaEntry> SaveMediaEntryAsync(int mediaId, MediaEntryMutation mutation)
    {
        return SaveMediaEntryAsync(mediaId, mutation, CancellationToken.None);
    }

    /// <inheritdoc cref="SaveMediaEntryAsync(int, MediaEntryMutation)"/>
    public async Task<MediaEntry> SaveMediaEntryAsync(int mediaId, MediaEntryMutation mutation,
        CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("SaveMediaListEntry")
        {
            Parameters = new GqlParameter[] { new("mediaId", mediaId) }.Concat(mutation.ToParameters()).ToArray(),
            Selections = GqlParser.ParseToSelections<MediaEntry>()
        };
        var response = await PostMutationAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<MediaEntry>(response["SaveMediaListEntry"]);
    }

    /// <summary>
    /// Delete a media entry.
    /// </summary>
    /// <param name="mediaId">The ID of the entry (<see cref="MediaEntry.Id"/>), not of the media.</param>
    public Task<bool> DeleteMediaEntryAsync(int mediaId)
    {
        return DeleteMediaEntryAsync(mediaId, CancellationToken.None);
    }

    /// <inheritdoc cref="DeleteMediaEntryAsync(int)"/>
    public async Task<bool> DeleteMediaEntryAsync(int mediaId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("DeleteMediaListEntry", new GqlSelection[]
        {
            new("deleted")
        }, new GqlParameter[]
        {
            new("id", mediaId)
        });
        var response = await PostMutationAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<bool>(response["DeleteMediaListEntry"]!["deleted"]);
    }

    /// <summary>
    /// Create or update a review.
    /// </summary>
    public Task<MediaReview> SaveMediaReviewAsync(int mediaId, MediaReviewMutation mutation)
    {
        return SaveMediaReviewAsync(mediaId, mutation, CancellationToken.None);
    }

    /// <inheritdoc cref="SaveMediaReviewAsync(int, MediaReviewMutation)"/>
    public async Task<MediaReview> SaveMediaReviewAsync(int mediaId, MediaReviewMutation mutation,
        CancellationToken cancellationToken)
    {
        var parameters = new List<GqlParameter> { new("mediaId", mediaId) }.Concat(mutation.ToParameters());
        var selections =
            new GqlSelection("SaveReview", GqlParser.ParseToSelections<MediaReview>(), parameters.ToArray());
        var response = await PostMutationAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<MediaReview>(response["SaveReview"]);
    }

    /// <summary>
    /// Delete a review.
    /// </summary>
    public Task<bool> DeleteMediaReviewAsync(int reviewId)
    {
        return DeleteMediaReviewAsync(reviewId, CancellationToken.None);
    }

    /// <inheritdoc cref="DeleteMediaReviewAsync(int)"/>
    public async Task<bool> DeleteMediaReviewAsync(int reviewId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("DeleteReview", new GqlSelection[]
        {
            new("deleted")
        }, new GqlParameter[]
        {
            new("id", reviewId)
        });
        var response = await PostMutationAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<bool>(response["DeleteReview"]!["deleted"]);
    }

    /// <summary>
    /// Rate a review.
    /// </summary>
    public Task<MediaReview> RateMediaReviewAsync(int reviewId, MediaReviewRating rating)
    {
        return RateMediaReviewAsync(reviewId, rating, CancellationToken.None);
    }

    /// <inheritdoc cref="RateMediaReviewAsync(int, MediaReviewRating)"/>
    public async Task<MediaReview> RateMediaReviewAsync(int reviewId, MediaReviewRating rating,
        CancellationToken cancellationToken)
    {
        var parameters = new List<GqlParameter> { new("reviewId", reviewId), new("rating", rating) };
        var selections =
            new GqlSelection("RateReview", GqlParser.ParseToSelections<MediaReview>(), parameters.ToArray());
        var response = await PostMutationAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<MediaReview>(response["RateReview"]);
    }

    /// <summary>
    /// Save a recommendation on a media.
    /// </summary>
    public Task<MediaRecommendation> SaveMediaRecommendationAsync(int mediaId,
        MediaRecommendationMutation mutation)
    {
        return SaveMediaRecommendationAsync(mediaId, mutation, CancellationToken.None);
    }

    /// <inheritdoc cref="SaveMediaRecommendationAsync(int, MediaRecommendationMutation)"/>
    public async Task<MediaRecommendation> SaveMediaRecommendationAsync(int mediaId,
        MediaRecommendationMutation mutation, CancellationToken cancellationToken)
    {
        var parameters = new List<GqlParameter> { new("mediaId", mediaId) }.Concat(mutation.ToParameters());
        var selections = new GqlSelection("SaveRecommendation", GqlParser.ParseToSelections<MediaRecommendation>(),
            parameters.ToArray());
        var response = await PostMutationAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<MediaRecommendation>(response["SaveRecommendation"]);
    }

    /// <summary>
    /// Follow or unfollow a user.
    /// </summary>
    /// <param name="mediaId">The ID of the user.</param>
    public Task<bool> ToggleFollowUserAsync(int mediaId)
    {
        return ToggleFollowUserAsync(mediaId, CancellationToken.None);
    }

    /// <inheritdoc cref="ToggleFollowUserAsync(int)"/>
    public async Task<bool> ToggleFollowUserAsync(int mediaId, CancellationToken cancellationToken)
    {
        var selections = new GqlSelection("ToggleFollow", new GqlSelection[]
        {
            new("isFollowing")
        }, new GqlParameter[]
        {
            new("userId", mediaId)
        });
        var response = await PostMutationAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<bool>(response["ToggleFollow"]!["isFollowing"]);
    }

    public Task<bool> ToggleMediaFavoriteAsync(int mediaId, MediaType type)
    {
        return ToggleMediaFavoriteAsync(mediaId, type, CancellationToken.None);
    }

    /// <inheritdoc cref="ToggleMediaFavoriteAsync(int, MediaType)"/>
    public Task<bool> ToggleMediaFavoriteAsync(int mediaId, MediaType type, CancellationToken cancellationToken)
    {
        return ToggleFavoriteAsync("Media", type == MediaType.Anime ? "animeId" : "mangaId", mediaId, cancellationToken);
    }

    public Task<bool> ToggleCharacterFavoriteAsync(int characterId)
    {
        return ToggleCharacterFavoriteAsync(characterId, CancellationToken.None);
    }

    /// <inheritdoc cref="ToggleCharacterFavoriteAsync(int)"/>
    public Task<bool> ToggleCharacterFavoriteAsync(int characterId, CancellationToken cancellationToken)
    {
        return ToggleFavoriteAsync("Character", "characterId", characterId, cancellationToken);
    }

    public Task<bool> ToggleStaffFavoriteAsync(int staffId)
    {
        return ToggleStaffFavoriteAsync(staffId, CancellationToken.None);
    }

    /// <inheritdoc cref="ToggleStaffFavoriteAsync(int)"/>
    public Task<bool> ToggleStaffFavoriteAsync(int staffId, CancellationToken cancellationToken)
    {
        return ToggleFavoriteAsync("Staff", "staffId", staffId, cancellationToken);
    }

    public Task<bool> ToggleStudioFavoriteAsync(int studioId)
    {
        return ToggleStudioFavoriteAsync(studioId, CancellationToken.None);
    }

    /// <inheritdoc cref="ToggleStudioFavoriteAsync(int)"/>
    public Task<bool> ToggleStudioFavoriteAsync(int studioId, CancellationToken cancellationToken)
    {
        return ToggleFavoriteAsync("Studio", "studioId", studioId, cancellationToken);
    }

    /* below are methods made for private use */

    private async Task<bool> ToggleFavoriteAsync(string type, string field, int id, CancellationToken cancellationToken)
    {
        var mutation = new GqlSelection("ToggleFavourite", new GqlSelection[]
        {
            new("anime", new GqlSelection[]
            {
                new("pageInfo", new GqlSelection[]
                {
                    new("total")
                })
            })
        }, new GqlParameter[]
        {
            new(field, id)
        });
        _ = await PostMutationAsync(mutation, cancellationToken);

        // The mutation does not return the new state of the item.
        var selections = new GqlSelection(type, new GqlSelection[]
        {
            new("isFavourite")
        }, new GqlParameter[]
        {
            new("id", id)
        });
        var response = await PostRequestAsync(selections, cancellationToken);
        return GqlParser.ParseFromJson<bool>(response[type]!["isFavourite"]);
    }
}
