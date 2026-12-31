import { useEffect, useState } from "react";
import { api } from "../api";
import { NEXT_STATUS, formatDateTime, offerAnswerForStore, statusLabel } from "../labels";

export default function JobDetail({ id, onBack }) {
  const [job, setJob] = useState(null);
  const [error, setError] = useState("");
  const [actionError, setActionError] = useState("");
  const [saving, setSaving] = useState(false);
  const [reason, setReason] = useState("");
  const [showOfferForm, setShowOfferForm] = useState(false);
  const [newCode, setNewCode] = useState(null);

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

  async function run(action) {
    setActionError("");
    setSaving(true);
    try {
      setJob(await action());
    } catch (err) {
      setActionError(err.message);
    } finally {
      setSaving(false);
    }
  }

  const changeStatus = (newStatus) => run(() => api.patch(`/api/jobs/${id}/status`, { newStatus }));

  async function sendOffer(event) {
    event.preventDefault();
    if (!reason.trim()) {
      setActionError("Skriv en motivering till kunden.");
      return;
    }
    await run(() => api.post(`/api/jobs/${id}/offer`, { reason }));
    setShowOfferForm(false);
    setReason("");
  }

  const confirmOffer = () => run(() => api.post(`/api/jobs/${id}/offer/confirm`));

  // Kunden har tappat sin aktiveringskod: butiken ger en ny (den gamla slutar gälla).
  async function giveNewCode() {
    setActionError("");
    setSaving(true);
    try {
      setNewCode(await api.post(`/api/jobs/${id}/customer/activation-code`));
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
  const canMarkWornOut = job.status === "Inlamnad" && !job.offer;
  const offer = job.offer;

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

      {job.customerActivated === false && (
        <div className="notice">
          <p>Kunden har inte aktiverat sitt konto än.</p>
          {newCode ? (
            <div>
              <p>Ny aktiveringskod (visas bara nu, giltig till {formatDateTime(newCode.expiresAt)}):</p>
              <p className="code">{newCode.activationCode}</p>
            </div>
          ) : (
            <button className="secondary" disabled={saving} onClick={giveNewCode}>
              Ge kunden en ny aktiveringskod
            </button>
          )}
        </div>
      )}

      {next.length > 0 && (
        <div className="row">
          {next.map((status) => (
            <button key={status} disabled={saving} onClick={() => changeStatus(status)}>
              {saving ? "Sparar..." : `Markera som ${statusLabel(status).toLowerCase()}`}
            </button>
          ))}
        </div>
      )}

      {canMarkWornOut && !showOfferForm && (
        <p>
          <button className="secondary" onClick={() => setShowOfferForm(true)}>
            Markera som för sliten
          </button>
        </p>
      )}
      {canMarkWornOut && showOfferForm && (
        <form onSubmit={sendOffer}>
          <label>
            Motivering till kunden
            <textarea value={reason} onChange={(e) => setReason(e.target.value)} rows={3} />
          </label>
          <div className="row">
            <button type="submit" disabled={saving}>
              {saving ? "Sparar..." : "Skicka erbjudande"}
            </button>
            <button type="button" className="secondary" onClick={() => setShowOfferForm(false)}>
              Avbryt
            </button>
          </div>
        </form>
      )}

      {offer && (
        <div className="notice">
          <h3>Erbjudande</h3>
          <p>
            Motivering: <em>{offer.reason}</em>
          </p>
          <p>{offerAnswerForStore(offer.answer)}</p>
          {offer.answer === "Accepted" && !job.discountCodeCreated && (
            <button disabled={saving} onClick={confirmOffer}>
              {saving ? "Sparar..." : "Bekräfta inlämning och skapa rabattkod"}
            </button>
          )}
          {job.discountCodeCreated && (
            <p>Rabattkoden är skapad och visas för kunden. Butiken ser inte själva koden.</p>
          )}
        </div>
      )}

      {next.length === 0 && !offer && <p className="hint">Jobbet är avslutat och kan inte ändras.</p>}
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
