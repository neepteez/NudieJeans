import { useEffect, useState } from "react";
import { api } from "../api";

// Huvudkontorets översikt: antal jobb per station och månad. Inga kunduppgifter visas.
export default function HqApp() {
  const [from, setFrom] = useState("");
  const [to, setTo] = useState("");
  const [type, setType] = useState("");
  const [rows, setRows] = useState(null);
  const [error, setError] = useState("");

  async function load() {
    setError("");
    if (from && to && to < from) {
      setError("Slutdatum kan inte ligga före startdatum.");
      return;
    }
    setRows(null);
    const params = new URLSearchParams();
    if (from) params.set("from", from);
    if (to) params.set("to", to);
    if (type) params.set("type", type);
    const query = params.toString();
    try {
      setRows(await api.get("/api/overview" + (query ? `?${query}` : "")));
    } catch (err) {
      setError(err.message);
      setRows([]);
    }
  }

  useEffect(() => {
    load();
  }, []);

  return (
    <section className="card">
      <h2>Översikt per station och månad</h2>

      <form
        className="filters"
        onSubmit={(event) => {
          event.preventDefault();
          load();
        }}
      >
        <label>
          Från
          <input type="date" value={from} onChange={(e) => setFrom(e.target.value)} />
        </label>
        <label>
          Till
          <input type="date" value={to} onChange={(e) => setTo(e.target.value)} />
        </label>
        <label>
          Stationstyp
          <select value={type} onChange={(e) => setType(e.target.value)}>
            <option value="">Alla</option>
            <option value="Egen">Egen</option>
            <option value="Partner">Partner</option>
          </select>
        </label>
        <button type="submit">Visa</button>
      </form>

      {error && <p className="error" role="alert">{error}</p>}
      {!error && rows === null && <p>Laddar översikten...</p>}
      {rows && rows.length === 0 && !error && <p>Inga jobb för det här urvalet.</p>}

      {rows && rows.length > 0 && (
        <div className="scroll">
          <table>
            <thead>
              <tr>
                <th>Månad</th>
                <th>Station</th>
                <th>Typ</th>
                <th>Inlämningar</th>
                <th>Lagningar</th>
                <th>Öppna jobb</th>
                <th>Slitna par</th>
              </tr>
            </thead>
            <tbody>
              {rows.map((row) => (
                <tr key={`${row.month}-${row.station}`}>
                  <td>{row.month}</td>
                  <td>{row.station}</td>
                  <td>{row.stationType}</td>
                  <td>{row.submissions}</td>
                  <td>{row.repairs}</td>
                  <td>{row.open}</td>
                  <td>{row.wornOut}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      <p className="hint">
        Månad = månaden då jobbet lämnades in. Lagningar = jobb som haft status Under lagning. Slitna par = jobb som
        fått ett erbjudande, även om kunden tackade nej. Bara siffror visas, aldrig kundnamn eller e-post.
      </p>
    </section>
  );
}
