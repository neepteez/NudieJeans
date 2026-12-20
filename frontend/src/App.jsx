import { useEffect, useState } from "react";
import { clearSession, getSession, saveSession } from "./api";
import { ROLE_LABEL } from "./labels";
import LoginView from "./components/LoginView.jsx";
import ActivateView from "./components/ActivateView.jsx";
import StoreApp from "./components/StoreApp.jsx";

export default function App() {
  const [session, setSession] = useState(getSession());
  const [screen, setScreen] = useState("login"); // login | activate

  useEffect(() => {
    const onExpired = () => setSession(null);
    window.addEventListener("session-expired", onExpired);
    return () => window.removeEventListener("session-expired", onExpired);
  }, []);

  function handleLogin(newSession) {
    saveSession(newSession);
    setSession(newSession);
  }

  function handleLogout() {
    clearSession();
    setSession(null);
    setScreen("login");
  }

  if (!session) {
    return (
      <main className="narrow">
        <h1 className="brand">Reparationstavlan</h1>
        {screen === "activate" ? (
          <ActivateView onDone={() => setScreen("login")} />
        ) : (
          <LoginView onLogin={handleLogin} onActivate={() => setScreen("activate")} />
        )}
      </main>
    );
  }

  return (
    <>
      <header className="topbar">
        <strong className="brand">Reparationstavlan</strong>
        <span className="who">
          {session.name} · {ROLE_LABEL[session.role] || session.role}
        </span>
        <button className="link" onClick={handleLogout}>
          Logga ut
        </button>
      </header>
      <main>
        {session.role === "Store" && <StoreApp />}
        {session.role === "Customer" && (
          <section className="card">
            <h2>Mina jeans</h2>
            <p>Kundens vy byggs i nästa steg. Inloggningen fungerar redan.</p>
          </section>
        )}
        {session.role === "HQ" && (
          <section className="card">
            <h2>Översikt</h2>
            <p>Huvudkontorets vy byggs i ett senare steg. Inloggningen fungerar redan.</p>
          </section>
        )}
      </main>
    </>
  );
}
