import { useState } from "react";
import { api } from "../api";

export default function ActivateView({ onDone }) {
  const [email, setEmail] = useState("");
  const [code, setCode] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [success, setSuccess] = useState(false);
  const [loading, setLoading] = useState(false);

  async function submit(event) {
    event.preventDefault();
    setError("");
    if (!email.trim() || !code.trim()) {
      setError("Fyll i e-post och aktiveringskod.");
      return;
    }
    if (password.length < 8) {
      setError("Lösenordet måste vara minst 8 tecken.");
      return;
    }
    setLoading(true);
    try {
      await api.post("/api/auth/activate", { email, code, password });
      setSuccess(true);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  if (success) {
    return (
      <section className="card">
        <h2>Kontot är aktiverat</h2>
        <p>Du kan nu logga in med din e-post och det lösenord du valde.</p>
        <button onClick={onDone}>Till inloggningen</button>
      </section>
    );
  }

  return (
    <section className="card">
      <h2>Aktivera ditt konto</h2>
      <p>Använd koden du fick i butiken när du lämnade in dina jeans.</p>
      <form onSubmit={submit}>
        <label>
          E-post
          <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} />
        </label>
        <label>
          Aktiveringskod
          <input value={code} onChange={(e) => setCode(e.target.value)} autoComplete="off" />
        </label>
        <label>
          Välj lösenord (minst 8 tecken)
          <input
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            autoComplete="new-password"
          />
        </label>
        {error && <p className="error" role="alert">{error}</p>}
        <button type="submit" disabled={loading}>
          {loading ? "Aktiverar..." : "Aktivera konto"}
        </button>
      </form>
      <p>
        <button className="link" onClick={onDone}>
          Tillbaka till inloggningen
        </button>
      </p>
    </section>
  );
}
