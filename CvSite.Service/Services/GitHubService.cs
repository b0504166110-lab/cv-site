using CvSite.Service.Models;
using Microsoft.Extensions.Options;
using Octokit;

namespace CvSite.Service.Services;

public class GitHubService : IGitHubService
{
    private readonly GitHubClient _client;
    private readonly GitHubClient _publicClient;
    private readonly GitHubOptions _options;

    public GitHubService(IOptions<GitHubOptions> options)
    {
        _options = options.Value;
        _client = new GitHubClient(new ProductHeaderValue("CvSite"))
        {
            Credentials = new Credentials(_options.Token)
        };
        _publicClient = new GitHubClient(new ProductHeaderValue("CvSite"));
    }

    public async Task<List<RepositoryInfo>> GetPortfolio()
    {
        var repos = await _client.Repository.GetAllForCurrent(
            new RepositoryRequest { Affiliation = RepositoryAffiliation.Owner });

        var tasks = repos.Select(BuildRepositoryInfo);
        var result = await Task.WhenAll(tasks);
        return result.ToList();
    }

    private async Task<RepositoryInfo> BuildRepositoryInfo(Repository repo)
    {
        var languagesTask = _client.Repository.GetAllLanguages(repo.Id);
        var pullRequestsTask = _client.PullRequest.GetAllForRepository(
            repo.Id, new PullRequestRequest { State = ItemStateFilter.All });
        var lastCommitTask = GetLastCommitDate(repo.Id);

        await Task.WhenAll(languagesTask, pullRequestsTask, lastCommitTask);

        return new RepositoryInfo
        {
            Name = repo.Name,
            Description = repo.Description,
            Languages = languagesTask.Result.Select(l => l.Name).ToList(),
            LastCommit = lastCommitTask.Result,
            Stars = repo.StargazersCount,
            PullRequests = pullRequestsTask.Result.Count,
            HtmlUrl = repo.HtmlUrl,
            Homepage = string.IsNullOrWhiteSpace(repo.Homepage) ? null : repo.Homepage
        };
    }

    private async Task<DateTimeOffset?> GetLastCommitDate(long repoId)
    {
        try
        {
            var commits = await _client.Repository.Commit.GetAll(
                repoId, new ApiOptions { PageSize = 1, PageCount = 1 });
            return commits.FirstOrDefault()?.Commit.Author.Date;
        }
        catch (ApiException)
        {
            return null;
        }
    }

    public async Task<DateTimeOffset?> GetLastUserActivity()
    {
        var events = await _client.Activity.Events.GetAllUserPerformed(
            _options.UserName, new ApiOptions { PageSize = 1, PageCount = 1 });
        return events.FirstOrDefault()?.CreatedAt;
    }

    public async Task<List<RepositorySearchResult>> SearchRepositories(string? name, string? language, string? userName)
    {
        var request = string.IsNullOrWhiteSpace(name)
            ? new SearchRepositoriesRequest()
            : new SearchRepositoriesRequest(name) { In = new[] { InQualifier.Name } };

        if (!string.IsNullOrWhiteSpace(userName))
            request.User = userName;

        if (!string.IsNullOrWhiteSpace(language))
        {
            if (Enum.TryParse<Language>(language, ignoreCase: true, out var lang))
                request.Language = lang;
            else
                throw new ArgumentException($"שפה לא מוכרת: {language}");
        }

        var result = await _publicClient.Search.SearchRepo(request);

        return result.Items.Select(r => new RepositorySearchResult
        {
            Name = r.Name,
            Owner = r.Owner.Login,
            Description = r.Description,
            Language = r.Language,
            Stars = r.StargazersCount,
            HtmlUrl = r.HtmlUrl
        }).ToList();
    }
}
