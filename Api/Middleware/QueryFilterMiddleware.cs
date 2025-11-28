namespace Api.Middleware;

/// <summary>
/// Middleware to parse and normalize query parameters
/// Supports pagination (page, pageSize) and generic filters
/// Usage: ?page=1&pageSize=20&name=John&email=john@example.com
/// </summary>
public class QueryFilterMiddleware
{
    private readonly RequestDelegate _next;

    public QueryFilterMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context)
    {
        var query = context.Request.Query;

        // Parse and normalize pagination parameters
        int page = 1;
        int pageSize = 20;

        if (query.TryGetValue("page", out var pageStr) && int.TryParse(pageStr, out var pageInt))
            page = Math.Max(1, pageInt);

        if (query.TryGetValue("pageSize", out var pageSizeStr) && int.TryParse(pageSizeStr, out var pageSizeInt))
            pageSize = Math.Clamp(pageSizeInt, 1, 100); // Max 100 items per page

        // Parse generic filters into a dictionary
        var filters = new Dictionary<string, string>();
        foreach (var param in query)
        {
            var key = param.Key.ToLower();
            
            // Skip pagination parameters
            if (key == "page" || key == "pagesize")
                continue;

            // Store filter values
            if (!string.IsNullOrWhiteSpace(param.Value))
                filters[key] = param.Value.ToString();
        }

        // Store in HttpContext.Items for use in Controllers/Services
        context.Items["page"] = page;
        context.Items["pageSize"] = pageSize;
        context.Items["filters"] = filters;

        // Store pagination info for response headers
        context.Items["isFiltered"] = filters.Count > 0;

        await _next(context);
    }
}

/// <summary>
/// Filter Model for strongly-typed filter passing
/// </summary>
public class PaginationFilter
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Dictionary<string, string> Filters { get; set; } = new();

    public static PaginationFilter FromHttpContext(HttpContext context)
    {
        return new PaginationFilter
        {
            Page = (int?)context.Items["page"] ?? 1,
            PageSize = (int?)context.Items["pageSize"] ?? 20,
            Filters = (Dictionary<string, string>?)context.Items["filters"] ?? new()
        };
    }
}
