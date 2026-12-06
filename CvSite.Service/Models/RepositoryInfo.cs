namespace CvSite.Service.Models;

// מידע על repository אחד מתיק העבודות
public class RepositoryInfo
{
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public List<string> Languages { get; set; } = new();
    public DateTimeOffset? LastCommit { get; set; }
    public int Stars { get; set; }
    public int PullRequests { get; set; }
    public string HtmlUrl { get; set; } = "";
    public string? Homepage { get; set; }
}
