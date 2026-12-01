namespace SolicitorFinder.Core;

public class SearchReport
{
    public DateTime RanAtUtc { get; set; }
    public int FirmCount { get; set; }
    public double? AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public List<LocationSummary> Locations { get; set; } = new List<LocationSummary>();
    public List<Solicitor> TopTen { get; set; } = new List<Solicitor>();
    public List<Solicitor> Solicitors { get; set; } = new List<Solicitor>();
}

public class LocationSummary
{
    public string Location { get; set; } = "";
    public LocationStatus Status { get; set; }
    public string? Message { get; set; }
    public int FirmCount { get; set; }
    public double? AverageRating { get; set; }
    public int TotalReviews { get; set; }
}
