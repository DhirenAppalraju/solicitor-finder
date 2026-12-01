using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using SolicitorFinder.Core;
using SolicitorFinder.Scraping;

namespace SolicitorFinder.Tests;

public class SourceTests
{
    private const string Index = "<ul class=\"keywords-list\">"
        + "<li><a href=\"https://www.solicitors.com/conveyancing+good.html\">Good</a></li>"
        + "<li><a href=\"https://www.solicitors.com/conveyancing+broken.html\">Broken</a></li></ul>";

    private const string Listing = "<div class=\"result-item\"><span class=\"h2\">Acme</span></div>";

    [Fact]
    public async Task Says_when_town_pages_could_not_be_read()
    {
        var pages = new Dictionary<string, string>
        {
            ["/conveyancing+london.html"] = Index,
            ["/conveyancing+good.html"] = Listing
        };

        LocationResult result = await Search(pages, "London");

        Assert.Equal(LocationStatus.Ok, result.Status);
        Assert.Single(result.Solicitors);
        Assert.Equal("1 of 2 town pages could not be read, so results are incomplete.", result.Message);
    }

    [Fact]
    public async Task Lists_each_office_once_and_drops_a_junk_phone()
    {
        string head = Office("1 High&nbsp;Street", "0113 496 0000");
        string branch = Office("2 Low Road", "04.42E+11");
        var pages = new Dictionary<string, string> { ["/conveyancing+kings-lynn.html"] = head + head + branch };

        LocationResult result = await Search(pages, "King's Lynn");

        Assert.Equal(2, result.Solicitors.Count);
        Assert.Equal("1 High Street", result.Solicitors[0].Address);
        Assert.Equal("0113 496 0000", result.Solicitors[0].Phone);
        Assert.Empty(result.Solicitors[1].Phone);
    }

    private static string Office(string address, string phone)
    {
        return Listing
            + "<a href=\"/acme.html\" class=\"link-map\"><address>" + address + "</address></a>"
            + "<a href=\"tel:1\">" + phone + "</a>";
    }

    private static Task<LocationResult> Search(Dictionary<string, string> pages, string location)
    {
        var http = new HttpClient(new FakeSite(pages));
        var source = new SolicitorsComSource(http, NullLogger<SolicitorsComSource>.Instance);
        return source.SearchAsync(location, CancellationToken.None);
    }

    // serves the given pages; anything else is a server error
    private class FakeSite : HttpMessageHandler
    {
        private readonly Dictionary<string, string> _pages;

        public FakeSite(Dictionary<string, string> pages)
        {
            _pages = pages;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);
            if (_pages.TryGetValue(request.RequestUri!.AbsolutePath, out string? html))
            {
                response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(html) };
            }

            return Task.FromResult(response);
        }
    }
}
