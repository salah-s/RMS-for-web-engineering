import { createContext, useContext, useEffect, useState } from 'react';
import authService from '../services/authService';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;

    const loadUser = async () => {
      try {
        const currentUser = await authService.me();
        if (active) {
          // authService.me() may return the user object directly or normalized user
          setUser(currentUser?.user ?? currentUser ?? null);
        }
      } catch {
        if (active) {
          setUser(null);
        }
      } finally {
        if (active) {
          setLoading(false);
        }
      }
    };

    loadUser();

    return () => {
      active = false;
    };
  }, []);

  const login = async (credentials) => {
    const result = await authService.login(credentials);
    const u = result?.user ?? result;
    setUser(u ?? null);
    return result;
  };

  const register = async (data) => {
    const result = await authService.register(data);
    const u = result?.user ?? result;
    if (u) setUser(u);
    return result;
  };

  const logout = async () => {
    try {
      await authService.logout();
    } finally {
      setUser(null);
    }
  };

  return (
    <AuthContext.Provider value={{ user, loading, login, register, logout, setUser }}>
      {children}
    </AuthContext.Provider>
  );
}

export { AuthContext };
