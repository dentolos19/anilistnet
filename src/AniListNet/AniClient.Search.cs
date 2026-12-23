using AniListNet.Helpers;
using AniListNet.Objects;
using AniListNet.Parameters;

namespace AniListNet;

public partial class AniClient
{
    public Task<AniPagination<Media>> SearchMediaAsync(SearchMediaFilter filter,
        AniPaginationOptions? options = null)
    {
        return SearchMediaAsync(filter, options, CancellationToken.None);
    }

    /// <inheritdoc cref="SearchMediaAsync(SearchMediaFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<Media>> SearchMediaAsync(SearchMediaFilter filter, AniPaginationOptions? options,
        CancellationToken cancellationToken)
    {
        options ??= new AniPaginationOptions();
        var selections = new GqlSelection("Page")
        {
            Parameters = options.ToParameters(),
            Selections = new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("media", GqlParser.ParseToSelections<Media>(), filter.ToParameters())
            }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<Media>(response["Page"], "media");
    }

    public Task<AniPagination<Character>> SearchCharacterAsync(SearchCharacterFilter filter,
        AniPaginationOptions? options = null)
    {
        return SearchCharacterAsync(filter, options, CancellationToken.None);
    }

    /// <inheritdoc cref="SearchCharacterAsync(SearchCharacterFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<Character>> SearchCharacterAsync(SearchCharacterFilter filter,
        AniPaginationOptions? options, CancellationToken cancellationToken)
    {
        options ??= new AniPaginationOptions();
        var selections = new GqlSelection("Page")
        {
            Parameters = options.ToParameters(),
            Selections = new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("characters", GqlParser.ParseToSelections<Character>(), filter.ToParameters())
            }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<Character>(response["Page"], "characters");
    }

    public Task<AniPagination<Staff>> SearchStaffAsync(SearchStaffFilter filter,
        AniPaginationOptions? options = null)
    {
        return SearchStaffAsync(filter, options, CancellationToken.None);
    }

    /// <inheritdoc cref="SearchStaffAsync(SearchStaffFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<Staff>> SearchStaffAsync(SearchStaffFilter filter, AniPaginationOptions? options,
        CancellationToken cancellationToken)
    {
        options ??= new AniPaginationOptions();
        var selections = new GqlSelection("Page")
        {
            Parameters = options.ToParameters(),
            Selections = new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("staff", GqlParser.ParseToSelections<Staff>(), filter.ToParameters())
            }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<Staff>(response["Page"], "staff");
    }

    public Task<AniPagination<Studio>> SearchStudioAsync(SearchStudioFilter filter,
        AniPaginationOptions? options = null)
    {
        return SearchStudioAsync(filter, options, CancellationToken.None);
    }

    /// <inheritdoc cref="SearchStudioAsync(SearchStudioFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<Studio>> SearchStudioAsync(SearchStudioFilter filter,
        AniPaginationOptions? options, CancellationToken cancellationToken)
    {
        options ??= new AniPaginationOptions();
        var selections = new GqlSelection("Page")
        {
            Parameters = options.ToParameters(),
            Selections = new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("studios", GqlParser.ParseToSelections<Studio>(), filter.ToParameters())
            }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<Studio>(response["Page"], "studios");
    }

    public Task<AniPagination<User>> SearchUserAsync(SearchUserFilter filter,
        AniPaginationOptions? options = null)
    {
        return SearchUserAsync(filter, options, CancellationToken.None);
    }

    /// <inheritdoc cref="SearchUserAsync(SearchUserFilter, AniPaginationOptions)"/>
    public async Task<AniPagination<User>> SearchUserAsync(SearchUserFilter filter, AniPaginationOptions? options,
        CancellationToken cancellationToken)
    {
        options ??= new AniPaginationOptions();
        var selections = new GqlSelection("Page")
        {
            Parameters = options.ToParameters(),
            Selections = new GqlSelection[]
            {
                new("pageInfo", GqlParser.ParseToSelections<PageInfo>()),
                new("users", GqlParser.ParseToSelections<User>(), filter.ToParameters())
            }
        };
        var response = await PostRequestAsync(selections, cancellationToken);
        return ParsePagination<User>(response["Page"], "users");
    }

    /* below are methods that are the simplified versions of the above */

    public Task<AniPagination<Media>> SearchMediaAsync(string query, AniPaginationOptions? options = null)
    {
        return SearchMediaAsync(query, options, CancellationToken.None);
    }

    /// <inheritdoc cref="SearchMediaAsync(string, AniPaginationOptions)"/>
    public Task<AniPagination<Media>> SearchMediaAsync(string query, AniPaginationOptions? options,
        CancellationToken cancellationToken)
    {
        return SearchMediaAsync(new SearchMediaFilter { Query = query }, options, cancellationToken);
    }

    public Task<AniPagination<Character>> SearchCharacterAsync(string query, AniPaginationOptions? options = null)
    {
        return SearchCharacterAsync(query, options, CancellationToken.None);
    }

    /// <inheritdoc cref="SearchCharacterAsync(string, AniPaginationOptions)"/>
    public Task<AniPagination<Character>> SearchCharacterAsync(string query, AniPaginationOptions? options,
        CancellationToken cancellationToken)
    {
        return SearchCharacterAsync(new SearchCharacterFilter { Query = query }, options, cancellationToken);
    }

    public Task<AniPagination<Staff>> SearchStaffAsync(string query, AniPaginationOptions? options = null)
    {
        return SearchStaffAsync(query, options, CancellationToken.None);
    }

    /// <inheritdoc cref="SearchStaffAsync(string, AniPaginationOptions)"/>
    public Task<AniPagination<Staff>> SearchStaffAsync(string query, AniPaginationOptions? options,
        CancellationToken cancellationToken)
    {
        return SearchStaffAsync(new SearchStaffFilter { Query = query }, options, cancellationToken);
    }

    public Task<AniPagination<Studio>> SearchStudioAsync(string query, AniPaginationOptions? options = null)
    {
        return SearchStudioAsync(query, options, CancellationToken.None);
    }

    /// <inheritdoc cref="SearchStudioAsync(string, AniPaginationOptions)"/>
    public Task<AniPagination<Studio>> SearchStudioAsync(string query, AniPaginationOptions? options,
        CancellationToken cancellationToken)
    {
        return SearchStudioAsync(new SearchStudioFilter { Query = query }, options, cancellationToken);
    }

    public Task<AniPagination<User>> SearchUserAsync(string query, AniPaginationOptions? options = null)
    {
        return SearchUserAsync(query, options, CancellationToken.None);
    }

    /// <inheritdoc cref="SearchUserAsync(string, AniPaginationOptions)"/>
    public Task<AniPagination<User>> SearchUserAsync(string query, AniPaginationOptions? options,
        CancellationToken cancellationToken)
    {
        return SearchUserAsync(new SearchUserFilter { Query = query }, options, cancellationToken);
    }
}
