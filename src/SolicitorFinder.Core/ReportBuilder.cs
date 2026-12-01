namespace SolicitorFinder.Core;

// search results in, report out
public class ReportBuilder
{
    private const int TopCount = 10;

    // reviews a firm needs before it can enter the top 10; the report page states this figure
    private const int MinimumReviews = 10;

    public SearchReport Build(List<LocationResult> results)
    {
        var report = new SearchReport { RanAtUtc = DateTime.UtcNow };
        var all = new List<Solicitor>();

        foreach (LocationResult result in results)
        {
            report.Locations.Add(Summarise(result));
            all.AddRange(result.Solicitors);
        }

        List<Solicitor> firms = Firms(all);
        report.Solicitors = all;
        report.FirmCount = firms.Count;
        report.AverageRating = AverageRating(firms);
        report.TotalReviews = TotalReviews(firms);
        report.TopTen = TopRated(firms);
        return report;
    }

    private static LocationSummary Summarise(LocationResult result)
    {
        List<Solicitor> firms = Firms(result.Solicitors);
        return new LocationSummary
        {
            Location = result.Location,
            Status = result.Status,
            Message = result.Message,
            FirmCount = firms.Count,
            AverageRating = AverageRating(firms),
            TotalReviews = TotalReviews(firms)
        };
    }

    // branches and repeat locations share a key, so a firm counts once; offices can differ in
    // rating, so the office with the most reviews speaks for the firm
    private static List<Solicitor> Firms(List<Solicitor> listings)
    {
        var firms = new Dictionary<string, Solicitor>();
        foreach (Solicitor listing in listings)
        {
            if (!firms.TryGetValue(listing.Key, out Solicitor? best) || listing.ReviewCount > best.ReviewCount)
            {
                firms[listing.Key] = listing;
            }
        }

        return new List<Solicitor>(firms.Values);
    }

    // most stars first, then most reviews; firms with too few reviews are left out
    private static List<Solicitor> TopRated(List<Solicitor> firms)
    {
        var ranked = new List<Solicitor>();
        foreach (Solicitor firm in firms)
        {
            if (firm.Rating != null && firm.ReviewCount >= MinimumReviews)
            {
                ranked.Add(firm);
            }
        }

        ranked.Sort(CompareByRating);
        if (ranked.Count > TopCount)
        {
            ranked.RemoveRange(TopCount, ranked.Count - TopCount);
        }

        return ranked;
    }

    private static int CompareByRating(Solicitor x, Solicitor y)
    {
        int byRating = y.Rating!.Value.CompareTo(x.Rating!.Value);
        return byRating != 0 ? byRating : y.ReviewCount.CompareTo(x.ReviewCount);
    }

    // unrated firms are left out of the average
    private static double? AverageRating(List<Solicitor> solicitors)
    {
        double total = 0;
        int rated = 0;
        foreach (Solicitor solicitor in solicitors)
        {
            if (solicitor.Rating != null)
            {
                total += solicitor.Rating.Value;
                rated++;
            }
        }

        return rated > 0 ? Math.Round(total / rated, 2) : null;
    }

    private static int TotalReviews(List<Solicitor> solicitors)
    {
        int total = 0;
        foreach (Solicitor solicitor in solicitors)
        {
            total += solicitor.ReviewCount;
        }

        return total;
    }
}
