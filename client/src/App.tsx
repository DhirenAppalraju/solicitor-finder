import { useEffect, useState } from 'react';
import { getDefaultLocations, runSearch } from './api';
import { LocationsPanel } from './LocationsPanel';
import type { SearchReport } from './models';
import { Report } from './Report';

export function App() {
  const [locations, setLocations] = useState<string[]>([]);
  const [report, setReport] = useState<SearchReport | null>(null);
  const [running, setRunning] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // load the default locations once
  useEffect(function () {
    async function loadDefaults() {
      try {
        setLocations(await getDefaultLocations());
      } catch (e) {
        setError((e as Error).message);
      }
    }
    void loadDefaults();
  }, []);

  // false = rejected: blank or already listed
  function addLocation(name: string): boolean {
    const trimmed = name.trim();
    if (trimmed === '' || hasLocation(trimmed)) {
      return false;
    }
    setLocations(locations.concat(trimmed));
    return true;
  }

  function hasLocation(name: string): boolean {
    for (const location of locations) {
      if (location.toLowerCase() === name.toLowerCase()) {
        return true;
      }
    }
    return false;
  }

  function removeLocation(name: string) {
    setLocations(
      locations.filter(function (location) {
        return location !== name;
      }),
    );
  }

  async function search() {
    setRunning(true);
    setError(null);
    // an old report must not sit under a new error
    setReport(null);
    try {
      setReport(await runSearch(locations));
    } catch (e) {
      setError((e as Error).message);
    } finally {
      setRunning(false);
    }
  }

  return (
    <>
      <header>
        <h1>Solicitor Finder</h1>
        <p className="muted">Conveyancing solicitors from solicitors.com</p>
      </header>
      <main>
        <LocationsPanel
          locations={locations}
          running={running}
          hasLondon={hasLocation('london')}
          onAdd={addLocation}
          onRemove={removeLocation}
          onSearch={search}
        />
        {error && (
          <p className="card error" role="alert">
            {error}
          </p>
        )}
        {report && <Report report={report} />}
        {!report && !running && !error && <p className="card muted">No report yet. Check the locations, then choose Run search.</p>}
      </main>
    </>
  );
}
