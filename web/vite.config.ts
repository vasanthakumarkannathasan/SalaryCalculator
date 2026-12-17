import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// The page only talks to the gateway. During development /api is proxied to it,
// and `npm run build` writes the page into the gateway's wwwroot so one URL serves everything.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      '/api': 'http://localhost:5000',
    },
  },
  build: {
    outDir: '../src/Gateway.Api/wwwroot',
    emptyOutDir: true,
  },
})
