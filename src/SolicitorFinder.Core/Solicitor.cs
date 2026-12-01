namespace SolicitorFinder.Core;

public class Solicitor
{
    public string Name { get; set; } = "";
    public string Location { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Website { get; set; } = "";
    public string? ProfileUrl { get; set; }
    public double? Rating { get; set; }
    public int ReviewCount { get; set; }

    // same firm across pages and locations: profile page, else name and address
    public string Key
    {
        get { return (ProfileUrl ?? Name + "|" + Address).ToLowerInvariant(); }
    }

    // one office of a firm: branches share a profile page
    public string ListingKey
    {
        get { return Key + "|" + Address.ToLowerInvariant(); }
    }
}
