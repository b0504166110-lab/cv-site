using CvSite.Service.Models;

namespace CvSite.Service.Services;

public interface IGitHubService
{
    Task<List<RepositoryInfo>> GetPortfolio();
    Task<List<RepositorySearchResult>> SearchRepositories(string? name, string? language, string? userName);

    // מתי הייתה הפעולה האחרונה של המשתמש ב-GitHub (דחיפה, יצירת repo וכו')
    Task<DateTimeOffset?> GetLastUserActivity();
}
