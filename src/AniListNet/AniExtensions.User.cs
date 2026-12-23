using AniListNet.Objects;

namespace AniListNet;

public static partial class AniExtensions
{
    public static Task<AniPagination<User>> GetFollowersAsync
    (
        this User user,
        AniPaginationOptions? pagination = null,
        AniClient? client = null
    )
    {
        client ??= DefaultClient;
        return client.GetUserFollowersAsync(user.Id, pagination);
    }

    public static Task<AniPagination<User>> GetFollowingsAsync
    (
        this User user,
        AniPaginationOptions? pagination = null,
        AniClient? client = null
    )
    {
        client ??= DefaultClient;
        return client.GetUserFollowingsAsync(user.Id, pagination);
    }

    public static Task<AniPagination<Media>> GetAnimeFavoritesAsync
    (
        this User user,
        AniPaginationOptions? pagination = null,
        AniClient? client = null
    )
    {
        client ??= DefaultClient;
        return client.GetUserAnimeFavoritesAsync(user.Id, pagination);
    }

    public static Task<AniPagination<Media>> GetMangaFavoritesAsync
    (
        this User user,
        AniPaginationOptions? pagination = null,
        AniClient? client = null
    )
    {
        client ??= DefaultClient;
        return client.GetUserMangaFavoritesAsync(user.Id, pagination);
    }

    public static Task<AniPagination<Character>> GetCharacterFavoritesAsync
    (
        this User user,
        AniPaginationOptions? pagination = null,
        AniClient? client = null
    )
    {
        client ??= DefaultClient;
        return client.GetUserCharacterFavoritesAsync(user.Id, pagination);
    }

    public static Task<AniPagination<Staff>> GetStaffFavoritesAsync
    (
        this User user,
        AniPaginationOptions? pagination = null,
        AniClient? client = null
    )
    {
        client ??= DefaultClient;
        return client.GetUserStaffFavoritesAsync(user.Id, pagination);
    }

    public static Task<AniPagination<Studio>> GetStudioFavoritesAsync
    (
        this User user,
        AniPaginationOptions? pagination = null,
        AniClient? client = null
    )
    {
        client ??= DefaultClient;
        return client.GetUserStudioFavoritesAsync(user.Id, pagination);
    }
}
