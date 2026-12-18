import { useState } from 'react';
import { useNavigate, useLocation, Link } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import { NutrigasLogo } from '../../assets/NutrigasLogo';

export default function LoginPage() {
  const [mode, setMode] = useState('colaborador');
  const [dni, setDni] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');

  const { loginWithDni, loginWithCredentials, loading, error, setError } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  function redirectByRole(rol) {
    const from = location.state?.from?.pathname;
    if (from && from !== '/login') {
      navigate(from, { replace: true });
      return;
    }
    navigate(rol === 'colaborador' ? '/colaborador' : '/admin', { replace: true });
  }

  async function handleSubmit(e) {
    e.preventDefault();
    setError('');
    try {
      const loggedUser =
        mode === 'colaborador'
          ? await loginWithDni(dni)
          : await loginWithCredentials(email, password);
      redirectByRole(loggedUser.rol);
    } catch {
      // El error se muestra desde AuthContext
    }
  }

  return (
    <div className="min-h-screen bg-nutrigas-navy text-white flex flex-col justify-center px-4 py-10">
      <div className="max-w-md w-full mx-auto rounded-2xl border border-nutrigas-sky/25 bg-white/5 p-6 sm:p-8 space-y-6">
        <div className="flex flex-col items-center gap-3 text-center">
          <Link to="/">
            <NutrigasLogo className="h-10" />
          </Link>
          <h1 className="font-display text-2xl font-bold text-white">Ingreso a la Plataforma</h1>
          <p className="text-xs text-white/75">
            Colaboradores habilitados con DNI · Administradores con cuenta oficial
          </p>
        </div>

        <div className="grid grid-cols-2 gap-2 p-1 rounded-xl bg-nutrigas-navy border border-nutrigas-sky/20">
          <button
            type="button"
            onClick={() => {
              setMode('colaborador');
              setError('');
            }}
            className={`py-2 text-xs sm:text-sm font-medium rounded-lg transition cursor-pointer ${
              mode === 'colaborador'
                ? 'bg-nutrigas-lime text-nutrigas-navy font-semibold'
                : 'text-white/75 hover:text-white'
            }`}
          >
            Colaborador (DNI)
          </button>
          <button
            type="button"
            onClick={() => {
              setMode('admin');
              setError('');
            }}
            className={`py-2 text-xs sm:text-sm font-medium rounded-lg transition cursor-pointer ${
              mode === 'admin'
                ? 'bg-nutrigas-yellow text-nutrigas-navy font-semibold'
                : 'text-white/75 hover:text-white'
            }`}
          >
            Administrador
          </button>
        </div>

        <form onSubmit={handleSubmit} className="space-y-4">
          {mode === 'colaborador' ? (
            <div>
              <label className="block text-xs font-medium text-nutrigas-sky mb-1.5">
                Número de DNI
              </label>
              <input
                type="text"
                inputMode="numeric"
                value={dni}
                onChange={(e) => setDni(e.target.value)}
                placeholder="Ej. 40123456"
                className="w-full rounded-lg bg-nutrigas-navy/80 border border-nutrigas-sky/30 px-3.5 py-2.5 text-sm text-white placeholder:text-white/40 focus:outline-none focus:border-nutrigas-lime"
              />
            </div>
          ) : (
            <>
              <div>
                <label className="block text-xs font-medium text-nutrigas-sky mb-1.5">
                  Correo electrónico
                </label>
                <input
                  type="email"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  placeholder="admin@nutrigas.org"
                  className="w-full rounded-lg bg-nutrigas-navy/80 border border-nutrigas-sky/30 px-3.5 py-2.5 text-sm text-white placeholder:text-white/40 focus:outline-none focus:border-nutrigas-yellow"
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-nutrigas-sky mb-1.5">
                  Contraseña
                </label>
                <input
                  type="password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  placeholder="••••••••"
                  className="w-full rounded-lg bg-nutrigas-navy/80 border border-nutrigas-sky/30 px-3.5 py-2.5 text-sm text-white placeholder:text-white/40 focus:outline-none focus:border-nutrigas-yellow"
                />
              </div>
            </>
          )}

          {error && (
            <div className="rounded-lg bg-red-500/15 border border-red-400/40 px-3 py-2 text-xs text-red-200">
              {error}
            </div>
          )}

          <button
            type="submit"
            disabled={loading}
            className="w-full py-2.5 px-4 rounded-lg bg-nutrigas-lime text-nutrigas-navy font-semibold text-sm hover:brightness-105 transition disabled:opacity-50 cursor-pointer"
          >
            {loading ? 'Verificando...' : 'Ingresar'}
          </button>
        </form>

        <div className="text-center">
          <Link to="/" className="text-xs text-nutrigas-sky hover:underline">
            ← Volver al inicio
          </Link>
        </div>
      </div>
    </div>
  );
}