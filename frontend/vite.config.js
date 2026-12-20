import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// Under utveckling skickas alla anrop som börjar med /api vidare till .NET-API:et.
// Byt porten (5034) om ditt API startar på en annan port.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      "/api": {
        target: "http://localhost:5034",
        changeOrigin: true
      }
    }
  }
});
