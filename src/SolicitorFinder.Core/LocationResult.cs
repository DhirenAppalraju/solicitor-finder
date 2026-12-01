using System.Text.Json.Serialization;

namespace SolicitorFinder.Core;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum LocationStatus
{
    Ok,
    NotFound,
    Failed
}

// what a source found for one location
public class LocationResult
{
    public LocationResult(string location, LocationStatus status, string? message, List<Solicitor> solicitors)
    {
        Location = location;
        Status = status;
        Message = message;
        Solicitors = solicitors;
    }

    public string Location { get; }
    public LocationStatus Status { get; }
    public string? Message { get; }
    public List<Solicitor> Solicitors { get; }
}
