using Microsoft.AspNetCore.Cors.Infrastructure;
using SolicitorFinder.Core;
using SolicitorFinder.Scraping;

var builder = WebApplication.CreateBuilder(args);

SearchOptions searchOptions = builder.Configuration.GetSection("Search").Get<SearchOptions>() ?? new SearchOptions();
builder.Services.AddSingleton(searchOptions);
builder.Services.AddSingleton<ReportBuilder>();
builder.Services.AddTransient<SearchService>();
builder.Services.AddHttpClient<ISolicitorSource, SolicitorsComSource>();
builder.Services.AddControllers();

// the spa runs on another origin
string[] allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(AddSpaPolicy);

var app = builder.Build();

app.UseCors();
app.MapControllers();

app.Run();

void AddSpaPolicy(CorsOptions cors)
{
    cors.AddDefaultPolicy(new CorsPolicyBuilder().WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod().Build());
}
