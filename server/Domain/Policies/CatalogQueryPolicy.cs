using server.models;

namespace server.Domain.Policies
{
    public enum CatalogSort
    {
        Updated,
        Popular,
        Rating,
        Title,
        Newest
    }

    /// <summary>Raw catalog parameters as they arrive in the query string.</summary>
    public sealed record CatalogQuery(string? Q, string? Genres, string? Status, string? Sort, int? Page, int? PageSize);

    /// <summary>Validated catalog parameters.</summary>
    public sealed record CatalogCriteria(
        string? Search,
        IReadOnlyList<string> GenreSlugs,
        NovelStatus? Status,
        CatalogSort Sort,
        int Page,
        int PageSize);

    public static class CatalogQueryPolicy
    {
        public const int MinSearchLength = 2;
        public const int DefaultPageSize = 24;
        public const int MaxPageSize = 100;

        public static CatalogCriteria Parse(CatalogQuery query)
        {
            var errors = new Dictionary<string, string[]>();

            var search = query.Q?.Trim();
            if (search is { Length: < MinSearchLength })
            {
                search = null;
            }

            var genres = (query.Genres ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(g => g.ToLowerInvariant())
                .Distinct()
                .ToList();

            NovelStatus? status = null;
            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                if (Enum.TryParse<NovelStatus>(query.Status, ignoreCase: true, out var parsed)
                    && Enum.IsDefined(parsed)
                    && !int.TryParse(query.Status, out _))
                {
                    status = parsed;
                }
                else
                {
                    errors["status"] = new[] { "Dozwolone statusy: ongoing, completed, hiatus." };
                }
            }

            var sort = CatalogSort.Updated;
            if (!string.IsNullOrWhiteSpace(query.Sort))
            {
                if (Enum.TryParse<CatalogSort>(query.Sort, ignoreCase: true, out var parsedSort)
                    && Enum.IsDefined(parsedSort)
                    && !int.TryParse(query.Sort, out _))
                {
                    sort = parsedSort;
                }
                else
                {
                    errors["sort"] = new[] { "Dozwolone sortowanie: updated, popular, rating, title, newest." };
                }
            }

            var page = query.Page ?? 1;
            if (page < 1)
            {
                errors["page"] = new[] { "Numer strony musi być większy lub równy 1." };
            }

            var pageSize = query.PageSize ?? DefaultPageSize;
            if (pageSize < 1 || pageSize > MaxPageSize)
            {
                errors["pageSize"] = new[] { $"Rozmiar strony musi być z zakresu 1–{MaxPageSize}." };
            }

            if (errors.Count > 0)
            {
                throw new ValidationException(errors);
            }

            return new CatalogCriteria(search, genres, status, sort, page, pageSize);
        }
    }
}
