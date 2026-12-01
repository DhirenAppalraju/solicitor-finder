import type { SearchReport } from './models';

export function Report(props: { report: SearchReport }) {
  const report = props.report;

  return (
    <>
      <p className="muted">Run {new Date(report.ranAtUtc).toLocaleString('en-GB')}</p>

      <dl className="tiles">
        <div className="card">
          <dt>Locations</dt>
          <dd>{report.locations.length}</dd>
        </div>
        <div className="card">
          <dt>Unique firms</dt>
          <dd>{report.firmCount}</dd>
        </div>
        <div className="card">
          <dt>Average rating</dt>
          <dd>{report.averageRating ?? '–'}</dd>
        </div>
        <div className="card">
          <dt>Total reviews</dt>
          <dd>{report.totalReviews.toLocaleString('en-GB')}</dd>
        </div>
      </dl>

      <section className="card">
        <h2>By location</h2>
        <div className="table-scroll">
          <table>
            <thead>
              <tr>
                <th>Location</th>
                <th>Status</th>
                <th className="num">Firms</th>
                <th className="num">Average rating</th>
                <th className="num">Reviews</th>
              </tr>
            </thead>
            <tbody>
              {report.locations.map(function (row) {
                return (
                  <tr key={row.location}>
                    <td>{row.location}</td>
                    <td>
                      <span className={'badge ' + row.status}>{row.status === 'NotFound' ? 'Not found' : row.status}</span>{' '}
                      <span className="muted">{row.message}</span>
                    </td>
                    <td className="num">{row.firmCount}</td>
                    <td className="num">{row.averageRating ?? '–'}</td>
                    <td className="num">{row.totalReviews.toLocaleString('en-GB')}</td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      </section>

      <section className="card">
        <h2>Top 10 rated</h2>
        <p className="muted">Most stars first, then most reviews. Firms with fewer than 10 reviews are left out.</p>
        <div className="table-scroll">
          <table>
            <thead>
              <tr>
                <th className="num">Rank</th>
                <th>Firm</th>
                <th>Location</th>
                <th className="num">Rating</th>
                <th className="num">Reviews</th>
                <th>Phone</th>
              </tr>
            </thead>
            <tbody>
              {report.topTen.map(function (firm, index) {
                return (
                  <tr key={firm.key}>
                    <td className="num">{index + 1}</td>
                    <td>{firm.name}</td>
                    <td>{firm.location}</td>
                    <td className="num">{firm.rating}</td>
                    <td className="num">{firm.reviewCount}</td>
                    <td className="nowrap">{firm.phone}</td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      </section>

      <section className="card">
        <h2>Contact details ({report.solicitors.length} listings)</h2>
        <p className="muted">A firm has a row for each of its offices in each location.</p>
        <div className="table-scroll">
          <table>
            <thead>
              <tr>
                <th>Name</th>
                <th>Location</th>
                <th>Address</th>
                <th>Phone</th>
                <th>Website</th>
                <th>Rating (reviews)</th>
              </tr>
            </thead>
            <tbody>
              {report.solicitors.map(function (s) {
                return (
                  <tr key={s.location + '|' + s.listingKey}>
                    <td>
                      {s.profileUrl?.startsWith('http') ? (
                        <a href={s.profileUrl} target="_blank" rel="noopener noreferrer">
                          {s.name}
                        </a>
                      ) : (
                        s.name
                      )}
                    </td>
                    <td>{s.location}</td>
                    <td>{s.address}</td>
                    <td className="nowrap">{s.phone}</td>
                    <td>
                      {s.website.startsWith('http') && (
                        <a href={s.website} target="_blank" rel="noopener noreferrer">
                          Website
                        </a>
                      )}
                    </td>
                    <td>
                      {s.rating ?? '–'} ({s.reviewCount})
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      </section>
    </>
  );
}
