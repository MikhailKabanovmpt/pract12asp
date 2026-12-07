import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// Порт 5173 должен совпадать с Cors:AllowedOrigins в appsettings.json бэкенда.
export default defineConfig({
  plugins: [react()],
  server: { port: 5173, strictPort: true },
});
