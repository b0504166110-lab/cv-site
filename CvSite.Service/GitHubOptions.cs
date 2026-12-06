namespace CvSite.Service;

// ההגדרות לחיבור ל-GitHub. נטענות מ-appsettings.json ומ-secrets.json (סעיף "GitHub")
public class GitHubOptions
{
    public string UserName { get; set; } = "";
    public string Token { get; set; } = "";
}
