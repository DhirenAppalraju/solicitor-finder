using SolicitorFinder.Core;
using SolicitorFinder.Scraping;

namespace SolicitorFinder.Tests;

public class ParserTests
{
    [Fact]
    public void Reads_every_listing_on_a_results_page()
    {
        List<Solicitor> solicitors = ResultsPageParser.Parse(Fixture.Bradford, "Bradford");

        Assert.Equal(26, solicitors.Count);
        foreach (Solicitor solicitor in solicitors)
        {
            Assert.NotEmpty(solicitor.Name);
            Assert.NotEmpty(solicitor.Address);
            Assert.NotEmpty(solicitor.Phone);
            // relative and absolute profile links both resolve once
            Assert.StartsWith("https://www.solicitors.com/", solicitor.ProfileUrl);
        }
    }

    [Fact]
    public void Reads_a_listing_in_full()
    {
        Solicitor levi = ResultsPageParser.Parse(Fixture.Bradford, "Bradford")[0];

        Assert.Equal("Levi Solicitors LLP", levi.Name);
        Assert.Equal("Bradford", levi.Location);
        Assert.Equal("33 St. Pauls Street, Leeds, Yorkshire LS1 2JJ", levi.Address);
        Assert.Equal("0800 988 7756", levi.Phone);
        Assert.Equal("http://www.levisolicitors.co.uk", levi.Website);
        Assert.Equal("https://www.solicitors.com/levi-solicitors-llp.html", levi.ProfileUrl);
        Assert.Equal(4.5, levi.Rating);
        Assert.Equal(438, levi.ReviewCount);
    }

    [Fact]
    public void Lists_the_town_pages_on_the_london_index()
    {
        List<string> towns = ResultsPageParser.ParseTownLinks(Fixture.LondonTowns);

        Assert.Equal(253, towns.Count);
        Assert.Equal("https://www.solicitors.com/conveyancing+abbey-wood.html", towns[0]);
        Assert.Empty(ResultsPageParser.Parse(Fixture.LondonTowns, "London"));
    }
}
