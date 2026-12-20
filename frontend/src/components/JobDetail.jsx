import { useEffect, useState } from "react";
import { api } from "../api";
import { NEXT_STATUS, formatDateTime, statusLabel } from "../labels";

export default function JobDetail({ id, onBack }) {
  const [job, setJob] = useState(null);
  const [error, setError] = useState("");
  const [actionError, setActionError] = useState("");
  const [saving, setSaving] = useState(false);

  async function load() {
    setError("");
    setJob(null);
    try {
      setJob(await api.get(`/api/jobs/${id}`));
    } catch (err) {
      setError(err.message);
    }
  }

  useEffect(() => {
    load();
  }, [id]);

  async function changeStatus(newStatus) {
    setActionError("");
    setSaving(true);
    try {
      setJob(await api.patch(`/api/jobs/${id}/status`, { newStatus }));
    } catch (err) {
      setActionError(err.message);
    } finally {
      setSaving(false);
    }
  }

  if (error) {
    return (
      <section className="card">
        <p className="error" role="alert">{error}</p>
        <button className="secondary" onClick={onBack}>
          Till kön
        </button>
      </section>
    );
  }
  if (!job) {
    return (
      <section className="card">
        <p>Laddar jobbet...</p>
      </section>
    );
  }

  const next = NEXT_STATUS[job.status] || [];

  return (
    <section className="card">
      <div className="row between">
        <h2>{job.code}</h2>
        <span className="badge">{statusLabel(job.status)}</span>
      </div>

      <dl>
        <dt>Kund</dt>
        <dd>
          {job.customerName} ({job.customerEmail})
        </dd>
        <dt>Skada</dt>
        <dd>{job.damage}</dd>
        <dt>Klar senast</dt>
        <dd>{job.estimatedReady}</dd>
      </dl>

      {next.length > 0 ? (
        <div className="row">
          {next.map((status) => (
            <button key={status} disabled={saving} onClick={() => changeStatus(status)}>
              {saving ? "Sparar..." : `Markera som ${statusLabel(status).toLowerCase()}`}
            </button>
          ))}
        </div>
      ) : (
        <p className="hint">Jobbet är avslutat och kan inte ändras.</p>
      )}
      {actionError && <p className="error" role="alert">{actionError}</p>}

      <h3>Historik</h3>
      <ul className="history">
        {job.history.map((event, index) => (
          <li key={index}>
            {statusLabel(event.status)} <span className="hint">{formatDateTime(event.at)}</span>
          </li>
        ))}
      </ul>

      <button className="secondary" onClick={onBack}>
        Till kön
      </button>
    </section>
  );
}
