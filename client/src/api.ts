import type { SearchReport } from './models';

// api address: VITE_API_URL, else the local api
const baseUrl = (import.meta.env.VITE_API_URL || 'http://localhost:5080') + '/api';

interface ProblemDetails {
  title?: string;
  errors?: Record<string, string[]>;
}

export async function getDefaultLocations(): Promise<string[]> {
  const response = await send('/locations');
  return (await response.json()) as string[];
}

export async function runSearch(locations: string[]): Promise<SearchReport> {
  const response = await send('/searches', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ locations: locations }),
  });
  return (await response.json()) as SearchReport;
}

// one place for friendly errors
async function send(path: string, init?: RequestInit): Promise<Response> {
  let response: Response;
  try {
    response = await fetch(baseUrl + path, init);
  } catch {
    throw new Error('The API cannot be reached. Check it is running, then try again.');
  }
  if (!response.ok) {
    throw new Error(await readError(response));
  }
  return response;
}

// first validation message, else the problem title
async function readError(response: Response): Promise<string> {
  try {
    const problem = (await response.json()) as ProblemDetails;
    const messages = Object.values(problem.errors ?? {});
    if (messages.length > 0) {
      return messages[0][0];
    }
    if (problem.title) {
      return problem.title;
    }
  } catch {
    // body was not json
  }
  return 'The request failed (' + response.status + ').';
}
