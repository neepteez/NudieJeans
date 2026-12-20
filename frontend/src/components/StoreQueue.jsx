import { useEffect, useState } from "react";
import { api } from "../api";
import { statusLabel, todayIso } from "../labels";

export default function StoreQueue({ onNew, onOpenJob }) {
  const [jobs, setJobs] = useState(null);
  const [error, setError] = useState("");

  async function load() {
    setError("");
    setJobs(null);
    try {
      setJobs(await api.get("/api/jobs"));
    } catch (err) {
      setError(err.message);
    }
  }

  useEffect(() => {
    load();
  }, []);

  const today = todayIso();

  return (
    <section className="card">
      <div className="row between">
        <h2>Stationens kö</h2>
        <button onClick={onNew}>Registrera inlämning</button>
      </div>

      {error && (
        <p className="error" role="alert">
          {error} <button className="link" onClick={load}>Försök igen</button>
        </p>
      )}
      {!error && jobs === null && <p>Laddar kön...</p>}
      {jobs && jobs.length === 0 && <p>Inga öppna jobb just nu.</p>}

      {jobs && jobs.length > 0 && (
        <div className="scroll">
          <table>
            <thead>
              <tr>
                <th>Ärende</th>
                <th>Kund</th>
                <th>Skada</th>
                <th>Klar senast</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {jobs.map((job) => (
                <tr key={job.id} className="clickable" onClick={() => onOpenJob(job.id)}>
                  <td>{job.code}</td>
                  <td>{job.customerName}</td>
                  <td>{job.damage}</td>
                  <td className={job.estimatedReady < today ? "late" : ""}>
                    {job.estimatedReady}
                    {job.estimatedReady < today ? " (försenad)" : ""}
                  </td>
                  <td>
                    <span className="badge">{statusLabel(job.status)}</span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      <p className="hint">Sorterat med äldst "klar senast" först. Klicka på en rad för att öppna jobbet.</p>
    </section>
  );
}
