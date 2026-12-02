// Thin fetch wrapper: JSON in/out, JWT bearer header, problem-details errors.

export const API_URL = (import.meta.env.VITE_API_URL || 'http://localhost:5193').replace(/\/$/, '');

let tokenProvider = () => null;
let unauthorizedHandler = () => {};

/** Called by the auth store so the client can read the token without importing the store (no cycle). */
export function configureAuth({ getToken, onUnauthorized }) {
  tokenProvider = getToken;
  unauthorizedHandler = onUnauthorized;
}

export class ApiError extends Error {
  constructor(status, problem) {
    super(problem?.detail || problem?.title || `Błąd serwera (${status})`);
    this.status = status;
    this.title = problem?.title;
    /** Field errors: { fieldName: [messages] } */
    this.errors = problem?.errors ?? {};
  }

  /** First message for a form field, if any (keys are matched case-insensitively). */
  fieldError(field) {
    const key = Object.keys(this.errors).find((k) => k.toLowerCase() === field.toLowerCase());
    return key ? this.errors[key][0] : null;
  }
}

export async function request(path, { method = 'GET', body, headers = {}, signal } = {}) {
  const token = tokenProvider();
  let response;
  try {
    response = await fetch(`${API_URL}${path}`, {
      method,
      signal,
      headers: {
        Accept: 'application/json',
        ...(body !== undefined ? { 'Content-Type': 'application/json' } : {}),
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
        ...headers,
      },
      body: body !== undefined ? JSON.stringify(body) : undefined,
    });
  } catch (error) {
    if (error.name === 'AbortError') throw error;
    throw new ApiError(0, { detail: 'Brak połączenia z serwerem. Sprawdź internet i spróbuj ponownie.' });
  }

  if (response.status === 204) return null;

  const isJson = response.headers.get('content-type')?.includes('json');
  const data = isJson ? await response.json() : null;

  if (!response.ok) {
    if (response.status === 401 && token) unauthorizedHandler();
    throw new ApiError(response.status, data);
  }
  return data;
}

/** Absolute URL of a file served by the API (e.g. covers), or null. */
export function assetUrl(path) {
  if (!path) return null;
  return /^https?:\/\//.test(path) ? path : `${API_URL}${path}`;
}
