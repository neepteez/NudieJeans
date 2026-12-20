import { useState } from "react";
import { api } from "../api";
import { inDaysIso, todayIso } from "../labels";

export default function NewJobForm({ onBack, onOpenJob }) {
  const [email, setEmail] = useState("");
  const [name, setName] = useState("");
  const [damage, setDamage] = useState("");
  const [estimatedReady, setEstimatedReady] = useState(inDaysIso(14));
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState(null);

  async function submit(event) {
    event.preventDefault();
    setError("");
    if (!email.trim() || !email.includes("@")) {
      setError("Fyll i en giltig e-postadress till kunden.");
      return;
    }
    if (!name.trim()) {
      setError("Fyll i kundens namn.");
      return;
    }
    if (!damage.trim()) {
      setError("Beskriv skadan.");
      return;
    }
    if (!estimatedReady) {
      setError("Fyll i klar senast.");
      return;
    }
    setLoading(true);
    try {
      const data = await api.post("/api/jobs", {
        customerEmail: email,
        customerName: name,
        damage,
        estimatedReady
      });
      setResult(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  if (result) {
    return (
      <section className="card">
        <h2>Inlämningen är registrerad</h2>
        <p>
          Ärendekod: <strong>{result.job.code}</strong>
        </p>
        {result.activationCode ? (
          <div className="notice">
            <p>Ny kund. Ge kunden den här aktiveringskoden. Den visas bara nu:</p>
            <p className="code">{result.activationCode}</p>
          </div>
        ) : (
          <p>Kunden har redan ett konto, så ingen ny aktiveringskod behövs.</p>
        )}
        <div className="row">
          <button onClick={() => onOpenJob(result.job.id)}>Öppna jobbet</button>
          <button className="secondary" onClick={onBack}>
            Till kön
          </button>
        </div>
      </section>
    );
  }

  return (
    <section className="card">
      <h2>Registrera inlämning</h2>
      <form onSubmit={submit}>
        <label>
          Kundens e-post
          <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} />
        </label>
        <label>
          Kundens namn
          <input value={name} onChange={(e) => setName(e.target.value)} />
        </label>
        <label>
          Skada
          <textarea value={damage} onChange={(e) => setDamage(e.target.value)} rows={3} />
        </label>
        <label>
          Klar senast
          <input
            type="date"
            value={estimatedReady}
            min={todayIso()}
            onChange={(e) => setEstimatedReady(e.target.value)}
          />
        </label>
        {error && <p className="error" role="alert">{error}</p>}
        <div className="row">
          <button type="submit" disabled={loading}>
            {loading ? "Sparar..." : "Spara inlämning"}
          </button>
          <button type="button" className="secondary" onClick={onBack}>
            Avbryt
          </button>
        </div>
      </form>
    </section>
  );
}
