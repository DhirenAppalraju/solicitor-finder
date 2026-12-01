using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using SolicitorFinder.Core;

namespace SolicitorFinder.Scraping;

public class SolicitorsComSource : ISolicitorSource
{
    private const string BaseUrl = "https://www.solicitors.com/";

    // polite limit on parallel requests for the London town pages
    private const int MaxConcurrency = 6;

    private const string MissingPage = "Page not found";

    private static readonly Regex NonSlugCharacters = new Regex("[^a-z0-9]+");

    private readonly HttpClient _http;
    private readonly ILogger<SolicitorsComSource> _logger;

    public SolicitorsComSource(HttpClient http, ILogger<SolicitorsComSource> logger)
    {
        _http = http;
        _http.Timeout = TimeSpan.FromSeconds(20);
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("SolicitorFinder/1.0");
        _logger = logger;
    }

    public async Task<LocationResult> SearchAsync(string location, CancellationToken cancellationToken)
    {
        // "St Albans" -> conveyancing+st-albans.html; the site drops apostrophes
        string name = location.ToLowerInvariant().Replace("'", "").Replace("’", "");
        string slug = NonSlugCharacters.Replace(name, "-").Trim('-');
        string url = BaseUrl + "conveyancing+" + slug + ".html";

        try
        {
            string? html = slug.Length > 0 ? await GetAsync(url, cancellationToken) : null;
            if (html == null)
            {
                return Empty(location, LocationStatus.NotFound, "No conveyancing page for '" + location + "'.");
            }

            string? message = null;
            List<Solicitor> solicitors = ResultsPageParser.Parse(html, location);
            if (solicitors.Count == 0)
            {
                List<string> towns = ResultsPageParser.ParseTownLinks(html);
                List<Solicitor>?[] pages = await ReadTownsAsync(towns, location, cancellationToken);
                solicitors = Merge(pages, out int failed);
                if (failed > 0)
                {
                    message = failed + " of " + towns.Count + " town pages could not be read, so results are incomplete.";
                }
            }

            // an empty report must not pass as success
            if (solicitors.Count == 0)
            {
                _logger.LogWarning("No listings read from {Url}", url);
                return Empty(location, LocationStatus.Failed, "No listings could be read. The site may be down or its layout may have changed.");
            }

            return new LocationResult(location, LocationStatus.Ok, message, Unique(solicitors));
        }
        catch (Exception ex) when (IsFetchFailure(ex, cancellationToken))
        {
            _logger.LogWarning(ex, "Could not read {Url}", url);
            return Empty(location, LocationStatus.Failed, "The site could not be read. Try again later.");
        }
    }

    private static LocationResult Empty(string location, LocationStatus status, string message)
    {
        return new LocationResult(location, status, message, new List<Solicitor>());
    }

    private async Task<List<Solicitor>?[]> ReadTownsAsync(List<string> towns, string location, CancellationToken cancellationToken)
    {
        using var throttle = new SemaphoreSlim(MaxConcurrency);
        var reads = new List<Task<List<Solicitor>?>>();
        foreach (string town in towns)
        {
            reads.Add(ReadTownAsync(town, location, throttle, cancellationToken));
        }

        return await Task.WhenAll(reads);
    }

    // a null page is a failed read
    private static List<Solicitor> Merge(List<Solicitor>?[] pages, out int failed)
    {
        failed = 0;
        var all = new List<Solicitor>();
        foreach (List<Solicitor>? page in pages)
        {
            if (page == null)
            {
                failed++;
                continue;
            }

            all.AddRange(page);
        }

        return all;
    }

    // an office repeated on a page or across town pages is listed once
    private static List<Solicitor> Unique(List<Solicitor> listings)
    {
        var keys = new HashSet<string>();
        var unique = new List<Solicitor>();
        foreach (Solicitor listing in listings)
        {
            if (keys.Add(listing.ListingKey))
            {
                unique.Add(listing);
            }
        }

        return unique;
    }

    private async Task<List<Solicitor>?> ReadTownAsync(string url, string location, SemaphoreSlim throttle, CancellationToken cancellationToken)
    {
        await throttle.WaitAsync(cancellationToken);
        try
        {
            string? html = await GetAsync(url, cancellationToken);
            if (html == null)
            {
                // the site's index has a dead link; a missing page holds no listings
                _logger.LogWarning("Town page not found: {Url}", url);
                return new List<Solicitor>();
            }

            return ResultsPageParser.Parse(html, location);
        }
        catch (Exception ex) when (IsFetchFailure(ex, cancellationToken))
        {
            // one bad town page should not lose the rest
            _logger.LogWarning(ex, "Could not read {Url}", url);
            return null;
        }
        finally
        {
            throttle.Release();
        }
    }

    // network errors and timeouts count; the caller cancelling does not
    private static bool IsFetchFailure(Exception ex, CancellationToken cancellationToken)
    {
        return ex is HttpRequestException || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested);
    }

    // null = page does not exist; the site also answers 404 when it refuses a request, with a different body
    private async Task<string?> GetAsync(string url, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await _http.GetAsync(url, cancellationToken);
        string body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound && body.StartsWith(MissingPage))
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return body;
    }
}
