import { useEffect, useState } from "react";
import { api } from "../api";
import { statusLabel } from "../labels";
import CustomerJobDetail from "./CustomerJobDetail.jsx";

// Kundens vyer: mina jobb och ett enskilt jobb.
export default function CustomerApp() {
  const [openId, setOpenId] = useState(null);

  if (openId) {
    return <CustomerJobDetail id={openId} onBack={() => setOpenId(null)} />;
  }
  return <CustomerJobs onOpen={setOpenId} />;
}

function CustomerJobs({ onOpen }) {
  const [jobs, setJobs] = useState(null);
  const [error, setError] = useState("");

  async function load() {
    setError("");
    setJobs(null);
    try {
      setJobs(await api.get("/api/me/jobs"));
    } catch (err) {
      setError(err.message);
    }
  }

  useEffect(() => {
    load();
  }, []);

  return (
    <section className="card">
      <h2>Mina jeans</h2>

      {error && (
        <p className="error" role="alert">
          {error} <button className="link" onClick={load}>Försök igen</button>
        </p>
      )}
      {!error && jobs === null && <p>Laddar dina jobb...</p>}
      {jobs && jobs.length === 0 && <p>Du har inga jeans inlämnade just nu.</p>}

      {jobs && jobs.length > 0 && (
        <div className="scroll">
          <table>
            <thead>
              <tr>
                <th>Ärende</th>
                <th>Station</th>
                <th>Klar senast</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {jobs.map((job) => (
                <tr key={job.id} className="clickable" onClick={() => onOpen(job.id)}>
                  <td>{job.code}</td>
                  <td>{job.station}</td>
                  <td>{job.estimatedReady}</td>
                  <td>
                    <span className="badge">{statusLabel(job.status)}</span>
                    {job.offerAwaitsAnswer && <span className="badge alert"> Svar önskas</span>}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      <p className="hint">Klicka på en rad för att se status och historik.</p>
    </section>
  );
}
