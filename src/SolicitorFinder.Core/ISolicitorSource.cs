namespace SolicitorFinder.Core;

// one implementation per listing site
public interface ISolicitorSource
{
    Task<LocationResult> SearchAsync(string location, CancellationToken cancellationToken);
}
