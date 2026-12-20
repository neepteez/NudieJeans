import { useState } from "react";
import StoreQueue from "./StoreQueue.jsx";
import NewJobForm from "./NewJobForm.jsx";
import JobDetail from "./JobDetail.jsx";

// Butikens vyer: kön, registrera inlämning och ett enskilt jobb.
export default function StoreApp() {
  const [view, setView] = useState({ name: "queue" });

  if (view.name === "new") {
    return (
      <NewJobForm
        onBack={() => setView({ name: "queue" })}
        onOpenJob={(id) => setView({ name: "job", id })}
      />
    );
  }
  if (view.name === "job") {
    return <JobDetail id={view.id} onBack={() => setView({ name: "queue" })} />;
  }
  return (
    <StoreQueue
      onNew={() => setView({ name: "new" })}
      onOpenJob={(id) => setView({ name: "job", id })}
    />
  );
}
