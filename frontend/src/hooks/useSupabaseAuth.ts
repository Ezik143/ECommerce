import { useEffect, useState, useCallback } from 'react';
import { supabase, getAccessToken } from '../lib/supabase';
import { setAccessToken } from '../services/api';
import type { AuthError, Session, User } from '@supabase/supabase-js';

interface UseSupabaseAuthReturn {
  isAuthenticated: boolean;
  isLoading: boolean;
  user: User | null;
  session: Session | null;
  error: AuthError | null;
  loginWithRedirect: () => Promise<void>;
  signUp: (email: string, password: string) => Promise<{ error: AuthError | null }>;
  signIn: (email: string, password: string) => Promise<{ error: AuthError | null }>;
  signInWithGoogle: () => Promise<void>;
  logout: (options?: { logoutParams?: { returnTo?: string } }) => Promise<void>;
  getAccessTokenSilently: (options?: { authorizationParams?: { audience?: string } }) => Promise<string | null>;
  getAccessToken: () => Promise<string | null>;
}

export const useAuth = (): UseSupabaseAuthReturn => {
  const [user, setUser] = useState<User | null>(null);
  const [session, setSession] = useState<Session | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<AuthError | null>(null);

  useEffect(() => {
    // Get initial session
    supabase.auth.getSession().then(({ data: { session } }) => {
      setSession(session);
      setUser(session?.user ?? null);
      setIsLoading(false);
      if (session?.access_token) {
        setAccessToken(session.access_token);
      }
    });

    // Listen for auth state changes
    const { data: { subscription } } = supabase.auth.onAuthStateChange((_event, session) => {
      setSession(session);
      setUser(session?.user ?? null);
      setIsLoading(false);
      if (session?.access_token) {
        setAccessToken(session.access_token);
      } else {
        setAccessToken(null);
      }
    });

    return () => subscription.unsubscribe();
  }, []);

  const loginWithRedirect = useCallback(async () => {
    const { error } = await supabase.auth.signInWithOAuth({
      provider: 'google',
      options: {
        redirectTo: window.location.origin + '/'
      }
    });
    if (error) setError(error);
  }, []);

  const signUp = useCallback(async (email: string, password: string) => {
    const { error } = await supabase.auth.signUp({ email, password });
    return { error };
  }, []);

  const signIn = useCallback(async (email: string, password: string) => {
    const { error } = await supabase.auth.signInWithPassword({ email, password });
    return { error };
  }, []);

  const signInWithGoogle = useCallback(async () => {
    const { error } = await supabase.auth.signInWithOAuth({
      provider: 'google',
      options: {
        redirectTo: window.location.origin + '/'
      }
    });
    if (error) setError(error);
  }, []);

  const logout = useCallback(async (options?: { logoutParams?: { returnTo?: string } }) => {
    const returnTo = options?.logoutParams?.returnTo ?? window.location.origin;
    await supabase.auth.signOut();
    setAccessToken(null);
    window.location.href = returnTo;
  }, []);

  const getAccessTokenSilently = useCallback(async (): Promise<string | null> => {
    const token = await getAccessToken();
    return token;
  }, []);

  return {
    isAuthenticated: !!session?.user,
    isLoading,
    user,
    session,
    error,
    loginWithRedirect,
    signUp,
    signIn,
    signInWithGoogle,
    logout,
    getAccessTokenSilently,
    getAccessToken: getAccessTokenSilently,
  };
};