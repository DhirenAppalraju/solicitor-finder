namespace SolicitorFinder.Core;

public class SearchService
{
    private readonly ISolicitorSource _source;
    private readonly ReportBuilder _reportBuilder;

    public SearchService(ISolicitorSource source, ReportBuilder reportBuilder)
    {
        _source = source;
        _reportBuilder = reportBuilder;
    }

    public async Task<SearchReport> RunAsync(List<string> locations, CancellationToken cancellationToken)
    {
        var results = new List<LocationResult>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (string name in locations)
        {
            // a posted list can hold nulls
            string location = (name ?? "").Trim();
            if (location.Length == 0 || !seen.Add(location))
            {
                continue;
            }

            results.Add(await _source.SearchAsync(location, cancellationToken));
        }

        return _reportBuilder.Build(results);
    }
}
