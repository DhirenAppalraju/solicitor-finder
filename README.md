# Solicitor Finder

Scrapes conveyancing solicitors from [solicitors.com](https://www.solicitors.com/conveyancing.html) for a list of locations and reports headline figures, a summary by location, a top 10 by rating and contact details. .NET 10 Web API scrapes; React + TypeScript SPA edits locations and shows the report.

## Run

Needs .NET SDK 10.0 and Node.js 20.19+ or 22.12+.

```bash
dotnet run --project src/SolicitorFinder.Api # API on http://localhost:5080
cd client && npm ci && npm run dev # SPA on http://localhost:5173
```

Tests: `dotnet test`. London links to about 250 town pages, so including it takes two to three minutes.

## Configuration

`appsettings.json` holds `Search:DefaultLocations` and `Cors:AllowedOrigins`; `VITE_API_URL` points the SPA at the API. No database.

## Notes

- Fields are read with regular expressions.
- Result addresses are built directly, skipping the search form, which loses apostrophes.
- Repeated offices are listed once; firm figures use the office with most reviews.
- Missing locations show "Not found", errors "Failed"; others still run.
- Up to 20 locations per search.

## Known limits

- Large locations return a rotating 75 listings, so figures vary.
- No emails or progress bar; few websites.

## Next steps if I had more time

Saved runs, CSV export, streaming results.
