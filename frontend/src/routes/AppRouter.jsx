import { BrowserRouter, Routes, Route, Navigate, Link } from 'react-router-dom';
import { AuthProvider, useAuth } from '../context/AuthContext';
import { ProtectedRoute } from './ProtectedRoute';
import PublicLayout from '../layouts/PublicLayout';
import App from '../App';
import LoginPage from '../pages/auth/LoginPage';
import TurnosPage from '../pages/turnos/TurnosPage';
import PlanillaBiodigestorPage from '../pages/planilla/PlanillaBiodigestorPage';
import { NutrigasLogo } from '../assets/NutrigasLogo';

function SimulatorPlaceholder() {
  return (
    <div className="max-w-3xl mx-auto px-4 sm:px-6 py-12 space-y-4">
      <span className="text-xs font-semibold px-2.5 py-1 rounded-full bg-nutrigas-yellow/20 text-nutrigas-yellow border border-nutrigas-yellow/40">
        Pendiente de fórmulas oficiales
      </span>
      <h1 className="font-display text-2xl sm:text-3xl font-bold text-white">
        Simulador de Biodigestión
      </h1>
      <p className="text-sm text-white/75">
        Apartado visual público preparado para conectar los cálculos matemáticos cuando el equipo
        de NUTRIGAS entregue las fórmulas validadas.
      </p>
    </div>
  );
}

function PrivateDashboard({ title, subtitle, modules }) {
  const { user, logout } = useAuth();
  const isAdminInfo = user?.rol === 'admin-informatico';

  return (
    <div className="min-h-screen bg-nutrigas-navy text-white flex flex-col">
      <header className="border-b border-nutrigas-sky/20 px-4 sm:px-6 py-4">
        <div className="max-w-5xl mx-auto flex flex-wrap items-center justify-between gap-3">
          <div className="flex items-center gap-3">
            <Link to="/">
              <NutrigasLogo className="h-9" />
            </Link>
            <span className="text-xs font-semibold px-2.5 py-0.5 rounded-full bg-nutrigas-sky/20 text-nutrigas-sky">
              {user?.rol}
            </span>
          </div>

          <div className="flex items-center gap-3 text-xs sm:text-sm">
            <span className="text-white/80">{user?.nombre}</span>
            <button
              type="button"
              onClick={logout}
              className="px-3 py-1.5 rounded-lg border border-white/25 hover:bg-white/10 transition cursor-pointer"
            >
              Cerrar sesión
            </button>
          </div>
        </div>
      </header>

      <main className="flex-1 max-w-5xl w-full mx-auto px-4 sm:px-6 py-8 space-y-6">
        <div className="space-y-1">
          <h1 className="font-display text-2xl sm:text-3xl font-bold text-white">{title}</h1>
          <p className="text-sm text-white/75">{subtitle}</p>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          {modules.map((item) => {
            const cardContent = (
              <>
                <div className="flex items-center justify-between gap-2">
                  <h2 className="font-semibold text-nutrigas-lime text-base">{item.name}</h2>
                  {item.to && (
                    <span className="text-xs text-nutrigas-sky font-medium">Abrir →</span>
                  )}
                </div>
                <p className="text-xs text-white/75">{item.desc}</p>
              </>
            );

            return item.to ? (
              <Link
                key={item.name}
                to={item.to}
                className="rounded-xl border border-nutrigas-sky/35 bg-white/5 p-5 space-y-2 hover:border-nutrigas-lime/70 hover:bg-white/10 transition block"
              >
                {cardContent}
              </Link>
            ) : (
              <div
                key={item.name}
                className="rounded-xl border border-nutrigas-sky/25 bg-white/5 p-5 space-y-2 opacity-80"
              >
                {cardContent}
              </div>
            );
          })}

          {isAdminInfo && (
            <div className="rounded-xl border border-nutrigas-yellow/40 bg-nutrigas-yellow/10 p-5 space-y-2">
              <h2 className="font-semibold text-nutrigas-yellow text-base">
                Configuración Técnica (Admin Informático)
              </h2>
              <p className="text-xs text-white/80">
                Acceso exclusivo para parámetros del sistema, logs y mantenimiento técnico.
              </p>
            </div>
          )}
        </div>

        <div>
          <Link to="/" className="text-xs text-nutrigas-sky hover:underline">
            ← Volver al portal público
          </Link>
        </div>
      </main>
    </div>
  );
}

export function AppRouter() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <Routes>
          <Route element={<PublicLayout />}>
            <Route path="/" element={<App />} />
            <Route path="/simulador" element={<SimulatorPlaceholder />} />
          </Route>

          <Route path="/login" element={<LoginPage />} />

          <Route
            path="/colaborador"
            element={
              <ProtectedRoute allowedRoles={['colaborador']}>
                <PrivateDashboard
                  title="Panel del Colaborador"
                  subtitle="Gestión personal de turnos en la Quinta Agronómica y registro de campo."
                  modules={[
                    {
                      name: 'Calendario de Turnos',
                      desc: 'Reserva y baja de turnos de lunes a viernes (cupo 2 a 3, máximo 1 por semana).',
                      to: '/colaborador/turnos',
                    },
                    {
                      name: 'Planilla del Biodigestor',
                      desc: 'Carga mobile-first de kilos de residuos, litros de biol, pH, temperatura y asistencia.',
                      to: '/colaborador/planilla',
                    },
                    {
                      name: 'Mis Horas y Actividad',
                      desc: 'Historial de asistencias confirmadas y horas acumuladas para certificación.',
                    },
                  ]}
                />
              </ProtectedRoute>
            }
          />

          <Route
            path="/colaborador/turnos"
            element={
              <ProtectedRoute allowedRoles={['colaborador']}>
                <TurnosPage />
              </ProtectedRoute>
            }
          />

          <Route
            path="/colaborador/planilla"
            element={
              <ProtectedRoute allowedRoles={['colaborador']}>
                <PlanillaBiodigestorPage />
              </ProtectedRoute>
            }
          />

          <Route
            path="/admin"
            element={
              <ProtectedRoute allowedRoles={['admin-general', 'admin-informatico']}>
                <PrivateDashboard
                  title="Panel de Administración"
                  subtitle="Control operativo de turnos, colaboradores habilitados, paros y reportes."
                  modules={[
                    {
                      name: 'Turnos y Paros',
                      desc: 'Gestión de calendario, cupos y bloqueo de días por feriado o paro con aviso.',
                      to: '/admin/turnos',
                    },
                    {
                      name: 'Colaboradores (DNI)',
                      desc: 'Aprobación de postulantes y habilitación/baja de DNIs capacitados.',
                    },
                    {
                      name: 'Planillas y Reportes',
                      desc: 'Revisión/edición de registros del biodigestor y exportación CSV/Excel.',
                      to: '/admin/planillas',
                    },
                  ]}
                />
              </ProtectedRoute>
            }
          />

          <Route
            path="/admin/turnos"
            element={
              <ProtectedRoute allowedRoles={['admin-general', 'admin-informatico']}>
                <TurnosPage />
              </ProtectedRoute>
            }
          />

          <Route
            path="/admin/planillas"
            element={
              <ProtectedRoute allowedRoles={['admin-general', 'admin-informatico']}>
                <PlanillaBiodigestorPage />
              </ProtectedRoute>
            }
          />

          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </AuthProvider>
    </BrowserRouter>
  );
}