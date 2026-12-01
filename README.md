# Solicitor Finder

Scrapes conveyancing solicitors from [solicitors.com](https://www.solicitors.com/conveyancing.html) for a list of locations and shows a report: headline figures, a summary by location, a top 10 by rating and a table of contact details. A .NET 10 Web API does the scraping; a React + TypeScript SPA edits the locations and shows the report.

## Run

Prerequisites: .NET SDK 10.0, and Node.js 20.19 (or a later 20.x) or 22.12 or later.

```bash
dotnet run --project src/SolicitorFinder.Api    # terminal 1, API on http://localhost:5080
cd client && npm ci && npm run dev              # terminal 2, SPA on http://localhost:5173
```

Open http://localhost:5173, add or remove locations, then choose **Run search**.

London has no listings of its own, only links to about 250 town pages, so a search that includes it takes two to three minutes. The other locations take a second or two each.

Tests: `dotnet test`

## Configuration

- `src/SolicitorFinder.Api/appsettings.json`
  - `Search:DefaultLocations`: the starting list shown in the UI
  - `Cors:AllowedOrigins`: the SPA origin
- `VITE_API_URL`: API address for the SPA, default `http://localhost:5080`
- No database: every search is scraped live.

## Structure

| Project | Responsibility |
|---|---|
| `SolicitorFinder.Core` | Models, `ISolicitorSource`, `SearchService`, `ReportBuilder`; no web or site code |
| `SolicitorFinder.Scraping` | The solicitors.com source: fetching pages and parsing listings |
| `SolicitorFinder.Api` | Controller (default locations, run a search), request validation, CORS |
| `SolicitorFinder.Tests` | Parser tests against saved pages, source tests against a fake site, report tests |
| `client` | React + TypeScript: locations panel and report |

## Notes

- No scraping library: the results page is split into listing blocks and each field is read with a regular expression.
- The site's search form posts to `/prepare-search.asp`, which only redirects to `conveyancing+<town>.html`. Building that address directly saves a request per location, and the form loses names with apostrophes such as King's Lynn.
- `ISolicitorSource` keeps site details out of the search and report code. Searching several sites at once would also need a source that calls each one and merges the results.
- London's town pages are read in parallel, at most six at once.
- A firm's offices share a profile page: each office is a row in the contact list, and an office repeated across pages is listed once.
- Offices of one firm can show different ratings, so firm figures use the office with the most reviews.
- Phone values with fewer than ten digits are junk on the site and are left blank.
- A location with no page shows "Not found". A site error, a refused request (the site also answers these with 404, but with a different page), or a page with no readable listings shows "Failed". The other locations still run.
- Up to 20 locations per search; blank and repeated entries are skipped.
- If some London town pages cannot be read, the report says how many. Read failures are logged by the API.

## Known limits

- Results are what the site lists for a location, which includes some firms with addresses elsewhere.
- Pages for large locations such as Birmingham hold exactly 75 listings (fewer rows once repeats are removed), and not the same 75 on each request. The site appears to cap and rotate them, so their figures vary between runs.
- Few listings link to a website, so that column is mostly blank.
- The site lists some firms twice under different names; each profile is counted as a firm.
- A search runs within one request, with no progress bar or cancel button.
- The contact list has no email addresses: the site offers an enquiry form instead.

## Next steps

- Save each run to a database and highlight firms that are new since the last one.
- One row per firm, with filtering and sorting.
- CSV export of the contact list for the sales team.
- Rank firms by number of offices to find the biggest sales prospects.
- Quality marks and enquiry links from each listing.
- A second listing site.
