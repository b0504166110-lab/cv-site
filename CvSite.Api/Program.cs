using CvSite.Service;
using CvSite.Service.Services;

var builder = WebApplication.CreateBuilder(args);

// טעינת שם המשתמש והטוקן מהסעיף "GitHub" (appsettings.json + secrets.json)
builder.Services.Configure<GitHubOptions>(builder.Configuration.GetSection("GitHub"));

builder.Services.AddMemoryCache();

// רישום השירות האמיתי, ואז עטיפה שלו ב-Cache בעזרת Scrutor
builder.Services.AddScoped<IGitHubService, GitHubService>();
builder.Services.Decorate<IGitHubService, CachedGitHubService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
