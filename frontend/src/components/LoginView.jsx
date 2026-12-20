import { useState } from "react";
import { api } from "../api";

const DEMO_PASSWORD = "Test1234!";
const DEMO_ACCOUNTS = [
  { label: "Butik Göteborg", email: "butik.goteborg@example.test" },
  { label: "Butik Malmö", email: "butik.malmo@example.test" },
  { label: "Kund", email: "kund@example.test" },
  { label: "Huvudkontor", email: "hq@example.test" }
];

export default function LoginView({ onLogin, onActivate }) {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  async function submit(event) {
    event.preventDefault();
    setError("");
    if (!email.trim() || !password) {
      setError("Fyll i e-post och lösenord.");
      return;
    }
    setLoading(true);
    try {
      const data = await api.post("/api/auth/login", { email, password });
      onLogin({ token: data.token, role: data.role, name: data.name });
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  return (
    <section className="card">
      <h2>Logga in</h2>
      <form onSubmit={submit}>
        <label>
          E-post
          <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} autoComplete="username" />
        </label>
        <label>
          Lösenord
          <input
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            autoComplete="current-password"
          />
        </label>
        {error && <p className="error" role="alert">{error}</p>}
        <button type="submit" disabled={loading}>
          {loading ? "Loggar in..." : "Logga in"}
        </button>
      </form>

      <p>
        Ny kund med aktiveringskod?{" "}
        <button className="link" onClick={onActivate}>
          Aktivera ditt konto
        </button>
      </p>

      <details className="demo">
        <summary>Testkonton (påhittade, för demo)</summary>
        <div className="row">
          {DEMO_ACCOUNTS.map((account) => (
            <button
              key={account.email}
              type="button"
              className="secondary"
              onClick={() => {
                setEmail(account.email);
                setPassword(DEMO_PASSWORD);
              }}
            >
              {account.label}
            </button>
          ))}
        </div>
      </details>
    </section>
  );
}
