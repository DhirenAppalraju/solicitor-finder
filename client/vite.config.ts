import react from '@vitejs/plugin-react';
import { defineConfig } from 'vite';

export default defineConfig({
  plugins: [react()],
  // port must match the api cors origin
  server: { port: 5173, strictPort: true },
});
