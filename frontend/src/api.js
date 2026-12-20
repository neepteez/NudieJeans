// All kommunikation med API:et går via den här filen.
// Token sparas i sessionStorage och försvinner när fliken stängs.

const SESSION_KEY = "session";

export function getSession() {
  try {
    const raw = sessionStorage.getItem(SESSION_KEY);
    return raw ? JSON.parse(raw) : null;
  } catch {
    return null;
  }
}

export function saveSession(session) {
  sessionStorage.setItem(SESSION_KEY, JSON.stringify(session));
}

export function clearSession() {
  sessionStorage.removeItem(SESSION_KEY);
}

export class ApiError extends Error {
  constructor(status, message) {
    super(message);
    this.status = status;
  }
}

function errorMessage(status, data) {
  if (status === 429) return "För många försök. Vänta en minut och försök igen.";
  if (data && data.errors) {
    const all = Object.values(data.errors).flat();
    if (all.length > 0) return all.join(" ");
  }
  if (data && data.title) return data.title;
  if (status === 403) return "Du har inte behörighet till det här.";
  if (status === 404) return "Hittades inte.";
  return "Något gick fel. Försök igen.";
}

async function request(method, path, body) {
  const session = getSession();
  const headers = {};
  if (body !== undefined) headers["Content-Type"] = "application/json";
  if (session && session.token) headers["Authorization"] = "Bearer " + session.token;

  let response;
  try {
    response = await fetch(path, {
      method,
      headers,
      body: body !== undefined ? JSON.stringify(body) : undefined
    });
  } catch {
    throw new ApiError(0, "Kunde inte nå servern. Kontrollera att API:et körs.");
  }

  // Ogiltig eller utgången token: logga ut och visa inloggningen igen.
  if (response.status === 401 && session) {
    clearSession();
    window.dispatchEvent(new Event("session-expired"));
  }

  let data = null;
  const type = response.headers.get("content-type") || "";
  if (type.includes("json")) {
    data = await response.json().catch(() => null);
  }

  if (!response.ok) {
    throw new ApiError(response.status, errorMessage(response.status, data));
  }
  return data;
}

export const api = {
  get: (path) => request("GET", path),
  post: (path, body) => request("POST", path, body),
  patch: (path, body) => request("PATCH", path, body)
};
