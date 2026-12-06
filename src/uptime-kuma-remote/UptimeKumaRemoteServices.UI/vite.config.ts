import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    // Forwards API calls to the backend during `npm run dev` so the SPA
    // can call same-origin paths (see src/api/client.ts) without CORS.
    proxy: {
      '/api': {
        target: 'http://localhost:61422',
        changeOrigin: true,
      },
      // The dashboard's SignalR connection (see src/realtime); ws: true lets Vite proxy the
      // WebSocket upgrade, not just the initial HTTP negotiate request.
      '/hubs': {
        target: 'http://host.docker.internal:5173',
        changeOrigin: true,
        ws: true,
      },
    },
  },
})
