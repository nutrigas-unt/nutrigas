import { createContext, useContext, useState } from 'react';
import { apiRequest } from '../services/api';

const AuthContext = createContext(null);
const STORAGE_KEY = 'nutrigas_session';
const USE_MOCK = import.meta.env.VITE_USE_MOCK_AUTH === 'true';

function loadStoredSession() {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    return raw ? JSON.parse(raw) : { user: null, token: null };
  } catch {
    return { user: null, token: null };
  }
}

export function AuthProvider({ children }) {
  const [session, setSession] = useState(loadStoredSession);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  function saveSession(nextSession) {
    setSession(nextSession);
    if (nextSession.user) {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(nextSession));
    } else {
      localStorage.removeItem(STORAGE_KEY);
    }
  }

  async function loginWithDni(dni) {
    setLoading(true);
    setError('');
    try {
      const cleanDni = String(dni).trim();
      if (!cleanDni) {
        throw new Error('Ingresá tu DNI.');
      }

      if (USE_MOCK) {
        const mockSession = {
          token: 'mock-token-colaborador',
          user: {
            nombre: 'Colaborador Demo',
            dni: cleanDni,
            rol: 'colaborador',
          },
        };
        saveSession(mockSession);
        return mockSession.user;
      }

      const data = await apiRequest('/auth/login-dni', {
        method: 'POST',
        body: JSON.stringify({ dni: cleanDni }),
      });

      const nextSession = {
        token: data?.token ?? null,
        user: data?.user ?? data,
      };
      saveSession(nextSession);
      return nextSession.user;
    } catch (err) {
      setError(err.message || 'No se pudo iniciar sesión con DNI.');
      throw err;
    } finally {
      setLoading(false);
    }
  }

  async function loginWithCredentials(email, password) {
    setLoading(true);
    setError('');
    try {
      if (!email.trim() || !password) {
        throw new Error('Completá correo y contraseña.');
      }

      if (USE_MOCK) {
        const isTech = email.toLowerCase().includes('info');
        const mockSession = {
          token: 'mock-token-admin',
          user: {
            nombre: isTech ? 'Admin Informático Demo' : 'Admin General Demo',
            email: email.trim(),
            rol: isTech ? 'admin-informatico' : 'admin-general',
          },
        };
        saveSession(mockSession);
        return mockSession.user;
      }

      const data = await apiRequest('/auth/login-admin', {
        method: 'POST',
        body: JSON.stringify({ email: email.trim(), password }),
      });

      const nextSession = {
        token: data?.token ?? null,
        user: data?.user ?? data,
      };
      saveSession(nextSession);
      return nextSession.user;
    } catch (err) {
      setError(err.message || 'Credenciales inválidas.');
      throw err;
    } finally {
      setLoading(false);
    }
  }

  function logout() {
    setError('');
    saveSession({ user: null, token: null });
  }

  return (
    <AuthContext.Provider
      value={{
        user: session.user,
        token: session.token,
        isAuthenticated: Boolean(session.user),
        loading,
        error,
        setError,
        loginWithDni,
        loginWithCredentials,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) {
    throw new Error('useAuth debe usarse dentro de un AuthProvider');
  }
  return ctx;
}