using System.Net;
using System.Text.RegularExpressions;
using SolicitorFinder.Core;

namespace SolicitorFinder.Scraping;

// solicitors.com results page html in, listings out
public static class ResultsPageParser
{
    // also matches "result-item item-small"
    private const string CardStart = "<div class=\"result-item";

    // sidebar after the listings; it holds the site's own phone number
    private const string ListingsEnd = "<aside";

    private static readonly Uri SiteRoot = new Uri("https://www.solicitors.com/");

    private static readonly Regex Name = new Regex("<span class=\"h2\">([^<]+)");
    private static readonly Regex ReviewCount = new Regex(@"\((\d+)\)</span>");
    private static readonly Regex Phone = new Regex("href=\"tel:[^\"]*\">([^<]+)</a>");
    private static readonly Regex Address = new Regex("<address>([^<]*)</address>");
    private static readonly Regex Profile = new Regex("href=\"([^\"]+)\" class=\"link-map\"");
    private static readonly Regex Website = new Regex("href=\"([^\"]+)\"[^>]*>(?:<i[^>]*></i>)?Website</a>");
    private static readonly Regex TownList = new Regex("<ul class=\"keywords-list[^\"]*\">(.*?)</ul>", RegexOptions.Singleline);
    private static readonly Regex TownLink = new Regex("href=\"(https://www\\.solicitors\\.com/conveyancing\\+[^\"]+\\.html)\"");
    private static readonly Regex Whitespace = new Regex(@"\s+");

    public static List<Solicitor> Parse(string html, string location)
    {
        var solicitors = new List<Solicitor>();
        int end = html.IndexOf(ListingsEnd);
        string[] cards = (end >= 0 ? html[..end] : html).Split(CardStart);

        // cards[0] is the page before the first listing
        for (int i = 1; i < cards.Length; i++)
        {
            Solicitor? solicitor = ReadCard(cards[i], location);
            if (solicitor != null)
            {
                solicitors.Add(solicitor);
            }
        }

        return solicitors;
    }

    // area pages (London) list town pages instead of solicitors
    public static List<string> ParseTownLinks(string html)
    {
        var towns = new List<string>();
        foreach (Match list in TownList.Matches(html))
        {
            foreach (Match link in TownLink.Matches(list.Groups[1].Value))
            {
                string url = link.Groups[1].Value;
                if (!towns.Contains(url))
                {
                    towns.Add(url);
                }
            }
        }

        return towns;
    }

    private static Solicitor? ReadCard(string card, string location)
    {
        string name = Read(Name, card);
        if (name.Length == 0)
        {
            return null;
        }

        var solicitor = new Solicitor
        {
            Name = name,
            Location = location,
            Address = Read(Address, card).TrimEnd(',', '.', ' '),
            Phone = ReadPhone(card),
            Website = Read(Website, card)
        };

        // large cards link relatively, small cards absolutely
        string profile = Read(Profile, card);
        if (profile.Length > 0 && Uri.TryCreate(SiteRoot, profile, out Uri? profileUri))
        {
            solicitor.ProfileUrl = profileUri.AbsoluteUri;
        }

        // no review block = unrated
        string reviews = Read(ReviewCount, card);
        if (reviews.Length > 0)
        {
            solicitor.ReviewCount = int.Parse(reviews);
            solicitor.Rating = CountStars(card);
        }

        return solicitor;
    }

    // the site holds junk such as "0" or "04.42E+11": under ten digits is no phone
    private static string ReadPhone(string card)
    {
        string phone = Read(Phone, card).TrimEnd(',', ' ');
        int digits = 0;
        foreach (char character in phone)
        {
            if (char.IsAsciiDigit(character))
            {
                digits++;
            }
        }

        return digits >= 10 ? phone : "";
    }

    private static double CountStars(string card)
    {
        return Count(card, "star-full") + Count(card, "star-half") * 0.5;
    }

    private static int Count(string text, string value)
    {
        int count = 0;
        int index = text.IndexOf(value);
        while (index >= 0)
        {
            count++;
            index = text.IndexOf(value, index + value.Length);
        }

        return count;
    }

    // first capture group, decoded and trimmed; empty if no match
    private static string Read(Regex regex, string text)
    {
        Match match = regex.Match(text);
        // runs of spaces and &nbsp; become one space so text can be searched and compared
        return match.Success ? Whitespace.Replace(WebUtility.HtmlDecode(match.Groups[1].Value), " ").Trim() : "";
    }
}
