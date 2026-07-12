import { useAuth } from '../hooks/useSupabaseAuth';

const LoginButton = () => {
  const { isAuthenticated, logout } = useAuth();

  if (isAuthenticated) {
    return (
      <button type="button"
        onClick={() => logout({ logoutParams: { returnTo: window.location.origin } })}
        className="btn btn-ghost btn-sm"
        style={{ width: '100%', justifyContent: 'flex-start' }}
      >
        Logout
      </button>
    );
  }

  return (
    <button type="button"
      onClick={() => window.location.href = '/login'}
      className="btn btn-primary btn-sm"
    >
      Login / Sign Up
    </button>
  );
};

export default LoginButton;