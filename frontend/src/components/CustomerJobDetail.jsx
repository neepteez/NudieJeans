import { useEffect, useState } from "react";
import { api } from "../api";
import { formatDateTime, statusLabel } from "../labels";

export default function CustomerJobDetail({ id, onBack }) {
  const [job, setJob] = useState(null);
  const [error, setError] = useState("");
  const [actionError, setActionError] = useState("");
  const [saving, setSaving] = useState(false);

  async function load() {
    setError("");
    setJob(null);
    try {
      setJob(await api.get(`/api/me/jobs/${id}`));
    } catch (err) {
      setError(err.message);
    }
  }

  useEffect(() => {
    load();
  }, [id]);

  async function answer(accept) {
    setActionError("");
    setSaving(true);
    try {
      setJob(await api.post(`/api/me/jobs/${id}/offer-answer`, { accept }));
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
          Till mina jeans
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

  const offer = job.offer;

  return (
    <section className="card">
      <div className="row between">
        <h2>{job.code}</h2>
        <span className="badge">{statusLabel(job.status)}</span>
      </div>

      <dl>
        <dt>Station</dt>
        <dd>{job.station}</dd>
        <dt>Skada</dt>
        <dd>{job.damage}</dd>
        <dt>Klar senast</dt>
        <dd>
          {job.estimatedReady}
          {job.dateReason ? ` (${job.dateReason})` : ""}
        </dd>
      </dl>

      {offer && (
        <div className="notice">
          <h3>Erbjudande</h3>
          <p>
            Butiken bedömer att jeansen är för slitna för att lagas. Motivering: <em>{offer.reason}</em>
          </p>

          {offer.answer === null && (
            <>
              <p>Vill du acceptera erbjudandet?</p>
              <div className="row">
                <button disabled={saving} onClick={() => answer(true)}>
                  Acceptera
                </button>
                <button className="secondary" disabled={saving} onClick={() => answer(false)}>
                  Avböj
                </button>
              </div>
            </>
          )}
          {offer.answer === "Accepted" && !job.discountCode && (
            <p>Du har accepterat. När butiken bekräftar inlämningen får du din rabattkod här.</p>
          )}
          {offer.answer === "Declined" && <p>Du har avböjt. Dina jeans är klara att hämta.</p>}
          {job.discountCode && (
            <div>
              <p>Din rabattkod ({job.discountCode.percent} %, engångs, giltig till {job.discountCode.expires}):</p>
              <p className="code">{job.discountCode.code}</p>
            </div>
          )}
          {actionError && <p className="error" role="alert">{actionError}</p>}
        </div>
      )}

      <h3>Historik</h3>
      <ul className="history">
        {job.history.map((event, index) => (
          <li key={index}>
            {statusLabel(event.status)} <span className="hint">{formatDateTime(event.at)}</span>
          </li>
        ))}
      </ul>

      <button className="secondary" onClick={onBack}>
        Till mina jeans
      </button>
    </section>
  );
}
