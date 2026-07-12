import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import path from 'path';

export default defineConfig({
  plugins: [
    react(),
    {
      name: 'supabase-config',
      configureServer(server) {
        server.middlewares.use('/api/auth-config', (_req: any, res: any) => {
          const { VITE_SUPABASE_URL, VITE_SUPABASE_ANON_KEY } = process.env;
          res.setHeader('Content-Type', 'application/json');
          res.end(JSON.stringify({
            supabaseUrl: VITE_SUPABASE_URL,
            supabaseAnonKey: VITE_SUPABASE_ANON_KEY,
          }));
        });
      },
    },
  ],
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src'),
    },
  },
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5020',
        changeOrigin: true,
      },
    },
  },
});