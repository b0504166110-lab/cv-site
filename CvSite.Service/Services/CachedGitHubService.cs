using CvSite.Service.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CvSite.Service.Services;

// Decorator: עוטף את השירות האמיתי ומוסיף שמירה בזיכרון ל-GetPortfolio
public class CachedGitHubService : IGitHubService
{
    private const string PortfolioKey = "portfolio";
    private static readonly TimeSpan CacheTime = TimeSpan.FromMinutes(5);

    private readonly IGitHubService _inner;
    private readonly IMemoryCache _cache;

    public CachedGitHubService(IGitHubService inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<List<RepositoryInfo>> GetPortfolio()
    {
        // אם יש בזיכרון - מחזירים משם. אם לא - שולפים מ-GitHub ושומרים ל-5 דקות
        var portfolio = await _cache.GetOrCreateAsync(PortfolioKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheTime;
            return _inner.GetPortfolio();
        });
        return portfolio!;
    }

    // חיפוש לא נשמר ב-Cache - פשוט מעבירים הלאה
    public Task<List<RepositorySearchResult>> SearchRepositories(string? name, string? language, string? userName)
        => _inner.SearchRepositories(name, language, userName);
}
