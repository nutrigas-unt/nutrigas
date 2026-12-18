import { Link, Outlet } from 'react-router-dom';
import { NutrigasLogo } from '../assets/NutrigasLogo';
import { useAuth } from '../context/AuthContext';

export default function PublicLayout() {
  const { isAuthenticated, user } = useAuth();
  const dashboardPath = user?.rol === 'colaborador' ? '/colaborador' : '/admin';

  return (
    <div className="min-h-screen bg-nutrigas-navy text-white flex flex-col">
      <header className="border-b border-nutrigas-sky/20 px-4 sm:px-6 py-4 sticky top-0 bg-nutrigas-navy/95 backdrop-blur z-10">
        <div className="max-w-5xl mx-auto flex flex-wrap items-center justify-between gap-3">
          <Link to="/" className="flex items-center gap-3">
            <NutrigasLogo className="h-9 sm:h-10" />
          </Link>

          <nav className="flex items-center gap-2 sm:gap-4 text-xs sm:text-sm">
            <Link to="/" className="text-white/80 hover:text-nutrigas-sky transition">
              Inicio
            </Link>
            <Link to="/simulador" className="text-white/80 hover:text-nutrigas-sky transition">
              Simulador
            </Link>

            {isAuthenticated ? (
              <Link
                to={dashboardPath}
                className="px-3.5 py-1.5 rounded-lg bg-nutrigas-lime text-nutrigas-navy font-semibold hover:brightness-105 transition"
              >
                Mi Panel
              </Link>
            ) : (
              <Link
                to="/login"
                className="px-3.5 py-1.5 rounded-lg bg-nutrigas-lime text-nutrigas-navy font-semibold hover:brightness-105 transition"
              >
                Ingresar
              </Link>
            )}
          </nav>
        </div>
      </header>

      <main className="flex-1">
        <Outlet />
      </main>

      <footer className="border-t border-nutrigas-sky/20 px-4 sm:px-6 py-4 text-center text-xs text-white/60">
        NUTRIGAS · Quinta Agronómica · Universidad Nacional de Tucumán
      </footer>
    </div>
  );
}