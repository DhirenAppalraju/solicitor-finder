namespace SolicitorFinder.Tests;

// saved copies of real pages
internal static class Fixture
{
    public static readonly string Bradford = Read("conveyancing-bradford.html");
    public static readonly string LondonTowns = Read("london-conveyancing-towns.html");

    private static string Read(string name)
    {
        return File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", name));
    }
}
