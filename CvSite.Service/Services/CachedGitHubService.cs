using CvSite.Service.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CvSite.Service.Services;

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
        var lastActivity = await _inner.GetLastUserActivity();

        if (_cache.TryGetValue(PortfolioKey, out CachedPortfolio? cached) && cached != null)
        {
            if (lastActivity == null || lastActivity <= cached.CachedAt)
                return cached.Data;
        }

        var data = await _inner.GetPortfolio();
        _cache.Set(PortfolioKey, new CachedPortfolio(data, DateTimeOffset.UtcNow));
        return data;
    }

    public Task<List<RepositorySearchResult>> SearchRepositories(string? name, string? language, string? userName)
        => _inner.SearchRepositories(name, language, userName);

    public Task<DateTimeOffset?> GetLastUserActivity()
        => _inner.GetLastUserActivity();

    private record CachedPortfolio(List<RepositoryInfo> Data, DateTimeOffset CachedAt);
}
