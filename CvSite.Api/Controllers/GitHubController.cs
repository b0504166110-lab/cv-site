using CvSite.Service.Models;
using CvSite.Service.Services;
using Microsoft.AspNetCore.Mvc;

namespace CvSite.Api.Controllers;

[ApiController]
[Route("api")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public GitHubController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    // GET api/portfolio
    [HttpGet("portfolio")]
    public async Task<ActionResult<List<RepositoryInfo>>> GetPortfolio()
    {
        return await _gitHubService.GetPortfolio();
    }

    // GET api/search?name=...&language=...&userName=...
    [HttpGet("search")]
    public async Task<ActionResult<List<RepositorySearchResult>>> Search(
        [FromQuery] string? name, [FromQuery] string? language, [FromQuery] string? userName)
    {
        if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(language) && string.IsNullOrWhiteSpace(userName))
            return BadRequest("יש למלא לפחות אחד מהשדות: name, language, userName");

        try
        {
            return await _gitHubService.SearchRepositories(name, language, userName);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
