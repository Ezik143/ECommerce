interface AuthConfig {
  supabaseUrl: string;
  supabaseAnonKey: string;
}

let cached: AuthConfig | null = null;

export async function getAuthConfig(): Promise<AuthConfig> {
  if (cached) return cached;

  let config: AuthConfig;

  if (import.meta.env.PROD) {
    const res = await fetch('/api/auth-config');
    if (!res.ok) throw new Error('Failed to load auth config');
    config = await res.json();
  } else {
    config = {
      supabaseUrl: import.meta.env.VITE_SUPABASE_URL,
      supabaseAnonKey: import.meta.env.VITE_SUPABASE_ANON_KEY,
    };
  }

  cached = config;
  return config;
}