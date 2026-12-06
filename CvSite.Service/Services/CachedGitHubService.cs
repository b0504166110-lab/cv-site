using CvSite.Service.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CvSite.Service.Services;

// Decorator: עוטף את השירות האמיתי ומוסיף שמירה בזיכרון ל-GetPortfolio.
// ה-Cache מתנקה רק כשהמשתמש עשה פעולה ב-GitHub אחרי שהמידע נשמר.
public class CachedGitHubService : IGitHubService
{
    private const string PortfolioKey = "portfolio";

    private readonly IGitHubService _inner;
    private readonly IMemoryCache _cache;

    public CachedGitHubService(IGitHubService inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<List<RepositoryInfo>> GetPortfolio()
    {
        // בקשה אחת קלה: מתי הייתה הפעולה האחרונה ב-GitHub
        var lastActivity = await _inner.GetLastUserActivity();

        if (_cache.TryGetValue(PortfolioKey, out CachedPortfolio? cached) && cached != null)
        {
            // אין פעולה חדשה מאז שנשמר - מחזירים מה-Cache
            if (lastActivity == null || lastActivity <= cached.CachedAt)
                return cached.Data;
        }

        // אין Cache, או שהייתה פעולה חדשה - שולפים מחדש ושומרים עם זמן השמירה
        var data = await _inner.GetPortfolio();
        _cache.Set(PortfolioKey, new CachedPortfolio(data, DateTimeOffset.UtcNow));
        return data;
    }

    // חיפוש לא נשמר ב-Cache - פשוט מעבירים הלאה
    public Task<List<RepositorySearchResult>> SearchRepositories(string? name, string? language, string? userName)
        => _inner.SearchRepositories(name, language, userName);

    public Task<DateTimeOffset?> GetLastUserActivity()
        => _inner.GetLastUserActivity();

    // מה שנשמר ב-Cache: הנתונים + מתי נשמרו
    private record CachedPortfolio(List<RepositoryInfo> Data, DateTimeOffset CachedAt);
}
