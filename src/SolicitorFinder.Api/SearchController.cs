using Microsoft.AspNetCore.Mvc;
using SolicitorFinder.Core;

namespace SolicitorFinder.Api;

[ApiController]
[Route("api")]
public class SearchController : ControllerBase
{
    private readonly SearchService _searchService;
    private readonly SearchOptions _options;

    public SearchController(SearchService searchService, SearchOptions options)
    {
        _searchService = searchService;
        _options = options;
    }

    // GET api/locations
    [HttpGet("locations")]
    public ActionResult<List<string>> GetDefaultLocations()
    {
        return Ok(_options.DefaultLocations);
    }

    // POST api/searches; [ApiController] returns 400 for an invalid request
    [HttpPost("searches")]
    public async Task<ActionResult<SearchReport>> Search(SearchRequest request, CancellationToken cancellationToken)
    {
        // a list of only blanks passes [MinLength] but holds nothing to search
        bool hasLocation = false;
        foreach (string location in request.Locations)
        {
            if (!string.IsNullOrWhiteSpace(location))
            {
                hasLocation = true;
                break;
            }
        }

        if (!hasLocation)
        {
            ModelState.AddModelError(nameof(request.Locations), "Add at least one location.");
            return ValidationProblem(ModelState);
        }

        SearchReport report = await _searchService.RunAsync(request.Locations, cancellationToken);
        return Ok(report);
    }
}
