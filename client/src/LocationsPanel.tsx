import { useState, type ChangeEvent, type FormEvent } from 'react';

interface Props {
  locations: string[];
  running: boolean;
  hasLondon: boolean;
  onAdd(name: string): boolean;
  onRemove(name: string): void;
  onSearch(): void;
}

export function LocationsPanel(props: Props) {
  const [name, setName] = useState('');
  const [rejected, setRejected] = useState(false);

  function handleNameChange(event: ChangeEvent<HTMLInputElement>) {
    setName(event.target.value);
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const added = props.onAdd(name);
    setRejected(!added);
    // keep rejected text so it can be corrected
    if (added) {
      setName('');
    }
  }

  return (
    <section className="card">
      <h2>Locations</h2>
      <ul className="row">
        {props.locations.map(function (location) {
          return (
            <li key={location} className="chip">
              {location}{' '}
              <button
                type="button"
                aria-label={'Remove ' + location}
                onClick={function () {
                  props.onRemove(location);
                }}
              >
                &times;
              </button>
            </li>
          );
        })}
        {props.locations.length === 0 && <li className="muted">No locations. Add one to search.</li>}
      </ul>
      <form className="row" onSubmit={handleSubmit}>
        <input type="text" aria-label="Add location" placeholder="Add a town or city" value={name} onChange={handleNameChange} />
        <button type="submit">Add</button>
      </form>
      {rejected && (
        <p className="error" role="alert">
          Enter a town or city that is not already in the list.
        </p>
      )}
      <div className="row">
        <button type="button" className="primary" disabled={props.running || props.locations.length === 0} onClick={props.onSearch}>
          {props.running ? 'Searching…' : 'Run search'}
        </button>
        {props.hasLondon && <span className="muted">London reads about 250 pages and takes two to three minutes.</span>}
      </div>
    </section>
  );
}
