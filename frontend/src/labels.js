// Visningsnamn och regler för status. Måste matcha StatusTransitions i API:et.

export const STATUS_LABEL = {
  Inlamnad: "Inlämnad",
  UnderLagning: "Under lagning",
  KlarAttHamta: "Klar att hämta",
  Hamtad: "Hämtad",
  ForSliten: "För sliten"
};

export const NEXT_STATUS = {
  Inlamnad: ["UnderLagning"],
  UnderLagning: ["KlarAttHamta"],
  KlarAttHamta: ["Hamtad"]
};

export const ROLE_LABEL = {
  Customer: "Kund",
  Store: "Butik",
  HQ: "Huvudkontor"
};

export function statusLabel(status) {
  return STATUS_LABEL[status] || status;
}

export function formatDateTime(value) {
  return new Date(value).toLocaleString("sv-SE", { dateStyle: "short", timeStyle: "short" });
}

export function todayIso() {
  return new Date().toISOString().slice(0, 10);
}

export function inDaysIso(days) {
  const d = new Date();
  d.setDate(d.getDate() + days);
  return d.toISOString().slice(0, 10);
}
