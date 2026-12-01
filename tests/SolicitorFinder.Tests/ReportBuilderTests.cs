using SolicitorFinder.Core;

namespace SolicitorFinder.Tests;

public class ReportBuilderTests
{
    [Fact]
    public void Top_ten_ranks_by_stars_then_reviews_and_skips_firms_with_few_reviews()
    {
        SearchReport report = Build(In("Leeds",
            Firm("Two Reviews", "Leeds", 5.0, 2),
            Firm("Busy", "Leeds", 4.5, 900),
            Firm("Quiet", "Leeds", 4.5, 40),
            Firm("Best", "Leeds", 5.0, 30),
            Firm("Unrated", "Leeds", null, 0)));

        Assert.Equal(3, report.TopTen.Count);
        Assert.Equal("Best", report.TopTen[0].Name);
        Assert.Equal("Busy", report.TopTen[1].Name);
        Assert.Equal("Quiet", report.TopTen[2].Name);
    }

    [Fact]
    public void A_firm_listed_in_two_locations_is_counted_once()
    {
        SearchReport report = Build(
            In("Leeds", Firm("Acme", "Leeds", 4.0, 200), Firm("Bolt", "Leeds", 3.0, 50)),
            In("Bradford", Firm("Acme", "Bradford", 4.0, 200)),
            new LocationResult("Atlantis", LocationStatus.NotFound, "No page.", new List<Solicitor>()));

        Assert.Equal(2, report.FirmCount);
        Assert.Equal(3.5, report.AverageRating);
        Assert.Equal(250, report.TotalReviews);
        Assert.Equal(3, report.Solicitors.Count);

        LocationSummary leeds = report.Locations[0];
        Assert.Equal(2, leeds.FirmCount);
        Assert.Equal(3.5, leeds.AverageRating);
        Assert.Equal(250, leeds.TotalReviews);

        LocationSummary atlantis = report.Locations[2];
        Assert.Equal(LocationStatus.NotFound, atlantis.Status);
        Assert.Equal(0, atlantis.FirmCount);
        Assert.Null(atlantis.AverageRating);
    }

    private static Solicitor Firm(string name, string location, double? rating, int reviews)
    {
        return new Solicitor
        {
            Name = name,
            Location = location,
            Address = "1 High Street",
            Rating = rating,
            ReviewCount = reviews
        };
    }

    private static LocationResult In(string location, params Solicitor[] solicitors)
    {
        return new LocationResult(location, LocationStatus.Ok, null, new List<Solicitor>(solicitors));
    }

    private static SearchReport Build(params LocationResult[] results)
    {
        var builder = new ReportBuilder();
        return builder.Build(new List<LocationResult>(results));
    }
}
