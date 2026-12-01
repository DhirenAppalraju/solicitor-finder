using System.ComponentModel.DataAnnotations;

namespace SolicitorFinder.Api;

public class SearchRequest
{
    // blank and repeated entries are skipped by the search
    [Required]
    [MinLength(1, ErrorMessage = "Add at least one location.")]
    [MaxLength(20, ErrorMessage = "Search up to 20 locations at a time.")]
    public List<string> Locations { get; set; } = new List<string>();
}
