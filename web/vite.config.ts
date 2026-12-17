import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// `npm run build` makes a fully static page in web/dist: the calculation runs in the browser,
// and the relative base lets it work from any address, such as https://<user>.github.io/SalaryCalculator/.
// `npm run build:api` (mode "api") makes the version that calls the C# gateway, and writes it
// into the gateway's wwwroot so the gateway can serve it.
export default defineConfig(({ mode }) => ({
  plugins: [react()],
  base: './',
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      '/api': 'http://localhost:5000',
    },
  },
  build: {
    outDir: mode === 'api' ? '../src/Gateway.Api/wwwroot' : 'dist',
    emptyOutDir: true,
  },
}))
